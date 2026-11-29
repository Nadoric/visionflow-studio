using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HalconVisionStudio.Shared.Communication
{
    /// <summary>
    /// 通讯驱动中心：集中管理通讯驱动配置与运行实例。
    /// <para>
    /// - 配置从 %APPDATA%\HalconVisionStudio\communication_drivers.json 加载；
    /// - 驱动实例按配置名缓存（长连接复用），配置修订（Revision 变化）时自动重建；
    /// - 通讯算子（CommSend/CommReceive 等）通过 <see cref="GetDriver"/> 按名引用，
    ///   与具体协议解耦——同一流程换 TCP 为串口只改驱动配置，不改流程。
    /// </para>
    /// </summary>
    public static class CommunicationCenter
    {
        private static readonly string SettingsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "HalconVisionStudio");

        private static readonly string SettingsFile = Path.Combine(SettingsDir, "communication_drivers.json");

        private static readonly object gate = new();
        private static ObservableCollection<CommDriverConfig> configs;
        private static readonly Dictionary<string, (int Revision, ICommunicationDriver Driver)> driverCache = new();

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        private static readonly HashSet<string> SupportedDriverTypes = typeof(CommDriverConfig)
            .GetCustomAttributes<JsonDerivedTypeAttribute>()
            .Select(attribute => attribute.TypeDiscriminator)
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);

        /// <summary>全部驱动配置（首次访问时从磁盘加载，供通讯算子使用）。</summary>
        public static ObservableCollection<CommDriverConfig> Configs
        {
            get
            {
                lock (gate)
                {
                    configs ??= Load();
                    return configs;
                }
            }
        }

        /// <summary>
        /// 流量/报文事件（驱动名、方向、字节数、可选原始数据）。
        /// 接收触发流程及其他订阅方应自行调度到目标线程。
        /// </summary>
        public static event Action<string, bool, int, byte[]> TrafficReported;

        /// <summary>驱动调用：上报收/发流量与错误信息。</summary>
        public static void ReportTraffic(string driverName, int bytes, bool isRx, bool isError = false)
        {
            try
            {
                TrafficReported?.Invoke(driverName, isRx, bytes, isError ? null : Array.Empty<byte>());
            }
            catch { }
            WriteAudit(isError
                ? $"{DateTime.Now:HH:mm:ss.fff} [错误] {driverName}"
                : null);
        }

        /// <summary>驱动收发报文时上报方向及数据。</summary>
        public static void ReportMessage(string driverName, bool isRx, byte[] data)
        {
            try
            {
                TrafficReported?.Invoke(driverName, isRx, data?.Length ?? 0, data);
            }
            catch { }
        }

        /// <summary>启动时自动连接全部标记 AutoConnect 的驱动。</summary>
        public static void AutoConnectAll()
        {
            foreach (var config in Configs.Where(c => c.AutoConnect))
            {
                try
                {
                    GetDriver(config.Name)?.Connect();
                }
                catch (Exception ex)
                {
                    WriteAudit($"{DateTime.Now:HH:mm:ss.fff} [自动连接失败] {config.Name}: {ex.Message}");
                }
            }
        }

        private static readonly object auditLock = new();

        /// <summary>轻量审计日志：%APPDATA% 下 communication_audit.log（滚动截断到 512KB）。</summary>
        public static void WriteAudit(string line)
        {
            if (line == null) return;
            try
            {
                lock (auditLock)
                {
                    var path = Path.Combine(Diagnostics.ExecutionLogService.LogDirectory, "communication_audit.log");
                    var info = new FileInfo(path);
                    if (info.Exists && info.Length > 512 * 1024)
                    {
                        // 简单滚动：超限重命名 .old 覆盖
                        File.Delete(path + ".old");
                        File.Move(path, path + ".old");
                    }
                    File.AppendAllText(path, line + Environment.NewLine);
                }
            }
            catch { }
        }

        /// <summary>按名称查找驱动配置（忽略大小写）。</summary>
        public static CommDriverConfig FindConfig(string name) =>
            Configs.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));

        /// <summary>通讯算子入口：按配置名获取（或重建）驱动实例；配置不存在返回 null。</summary>
        public static ICommunicationDriver GetDriver(string name)
        {
            lock (gate)
            {
                var config = FindConfig(name);
                if (config == null) return null;

                if (driverCache.TryGetValue(config.Id, out var cached) &&
                    cached.Revision == config.Revision)
                {
                    return cached.Driver;
                }

                // 配置修订过：释放旧实例，按新配置重建。
                cached.Driver?.Dispose();
                var driver = CreateDriver(config);
                driverCache[config.Id] = (config.Revision, driver);
                return driver;
            }
        }

        /// <summary>创建指定配置类型的驱动实例。</summary>
        public static ICommunicationDriver CreateDriver(CommDriverConfig config) => config switch
        {
            TcpClientDriverConfig tcp => new TcpClientDriver(tcp),
            TcpServerDriverConfig server => new TcpServerDriver(server),
            UdpDriverConfig udp => new UdpDriver(udp),
            SerialDriverConfig serial => new SerialDriver(serial),
            LoopbackDriverConfig loop => new LoopbackDriver(loop),
            ModbusTcpDriverConfig mtcp => new ModbusTcpDriver(mtcp),
            ModbusRtuDriverConfig mrtu => new ModbusRtuDriver(mrtu),
            MqttDriverConfig mqtt => new MqttDriver(mqtt),
            WebSocketDriverConfig ws => new WebSocketDriver(ws),
            _ => throw new NotSupportedException($"未知驱动类型: {config?.GetType().Name}")
        };

        /// <summary>断开并释放全部驱动实例（应用退出时调用）。</summary>
        public static void ShutdownAll()
        {
            lock (gate)
            {
                foreach (var entry in driverCache.Values)
                {
                    try { entry.Driver.Dispose(); } catch { }
                }
                driverCache.Clear();
            }
        }

        private static ObservableCollection<CommDriverConfig> Load()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    using var document = JsonDocument.Parse(File.ReadAllText(SettingsFile));
                    var entries = document.RootElement.EnumerateArray()
                        .Where(entry => !entry.TryGetProperty("$type", out var type) ||
                            type.ValueKind != JsonValueKind.String ||
                            SupportedDriverTypes.Contains(type.GetString()))
                        .ToArray();
                    if (entries.Length != document.RootElement.GetArrayLength())
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"[CommCenter] Ignored {document.RootElement.GetArrayLength() - entries.Length} unsupported driver configuration(s).");
                    }

                    var filteredJson = "[" + string.Join(",", entries.Select(entry => entry.GetRawText())) + "]";
                    var list = JsonSerializer.Deserialize<List<CommDriverConfig>>(filteredJson, JsonOptions);
                    return new ObservableCollection<CommDriverConfig>(list ?? new List<CommDriverConfig>());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CommCenter] 加载驱动配置失败: {ex.Message}");
            }
            return new ObservableCollection<CommDriverConfig>();
        }
    }
}
