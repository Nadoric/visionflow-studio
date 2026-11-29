<div align="center">

<img src="HalconVisionStudio/Assets/VisionFlow.png" width="120" alt="VisionFlow"/>

# VisionFlow

**开源机器视觉低代码平台 —— 可视化搭建视觉检测流程**

WPF + Halcon 可视化流程编排 · 多协议设备通讯 · 一键导出 HDevelop / C# 源码<br/>
支持 TCP / UDP / 串口 / Modbus / MQTT / WebSocket 等通讯协议

**机器视觉** · **视觉检测** · **缺陷检测** · **低代码** · **Halcon** · **WPF** · **工业自动化**

</div>

<!-- 建议补充界面截图：流程编辑器、通讯算子、执行日志和主题切换。
     截图放 docs/images/ 下，然后取消下面的注释：

## 界面预览

| 流程编辑器 | 执行日志 |
|---|---|
| ![workflow](docs/images/workflow.png) | ![logs](docs/images/logs.png) |
-->

## 项目概述

VisionFlow 是一个面向工业现场的机器视觉工作流平台，采用 WPF + .NET 10 + Prism 插件化架构，提供可视化流程编辑、参数调试、图像处理及多协议通讯算子。

## 核心能力

### 1. 可视化流程编辑

- **拖拽式编排**：从工具箱拖拽 110+ 视觉算子，连线即成流程
- **现代化画布**：点阵背景、贝塞尔流线（带流动动画）、节点状态角标、框选/缩放/平移
- **自动布局**：一键按拓扑整理——主链自上而下、多分支横向并排、前驱重心排序减少交叉
- **单步/全流程/连续运行**：节点级超时看门狗、执行历史记录、耗时分析
- **撤销/重做**：全编辑操作可回退
- **交互式参数对话框**：画 ROI、实时预览执行结果、参数越界校验

### 2. 通讯协议与算子

支持 TCP 客户端/服务端、UDP、WebSocket、串口、Modbus TCP/RTU、MQTT 及虚拟回环驱动。驱动配置从 `%APPDATA%\HalconVisionStudio\communication_drivers.json` 加载，通讯算子按配置中的驱动名称复用连接；当前不提供独立的驱动管理界面。

- **事件驱动执行**：驱动收到数据后可触发指定流程
- **帧提取**：定长 / 结束符 / 帧头帧尾 / 长度字段等组帧模式
- **通讯算子**：发送/接收（`$Key$` 上游插值）、HTTP 请求、Modbus 读写



### 3. 执行日志与诊断

- **统一执行日志**：流程运行与算子执行均记录耗时和输出摘要，失败时包含异常堆栈
- **日志查看器**：类别/级别/关键字实时筛选、错误高亮、详情面板、导出、一键打开日志目录
- **落盘策略**：日志在**应用程序根目录 `logs\`**（现场运维直接可取），按天分文件、10MB 轮转、保留 14 天
- **全局异常兜底**：UI 未处理异常先写日志再提示

### 4. 文件图像输入

- 从本地文件读取图像，支持单张、批量循环与随机抽取。

### 5. 方案与界面

- 方案持久化（多流程、参数、连线完整序列化）、方案库浏览加载
- 亮/暗主题 + 9 色强调色，**切换实时生效**（含已打开窗口）、随配置持久化

## 项目优势

### 对比传统视觉开发（写 C#/HDevelop 脚本）

| 维度 | 传统开发 | Halcon Vision Studio |
|---|---|---|
| 方案搭建 | 数百行代码/脚本 | 拖拽算子并连线 |
| 参数调优 | 改代码重跑反复试 | 交互式参数编辑与单步执行 |
| 换设备/换协议 | 改代码重新联调 | 通讯算子与配置驱动解耦 |
| 故障排查 | 靠猜加日志 | 执行日志与报文记录 |
| 交付迁移 | 整环境拷贝 | 方案文件与插件化算子 |
| 上手门槛 | 需会 Halcon + C# | 可视化搭建与参数配置 |

### 架构优势

- **插件化算子体系**：新增算子只需实现 `IHandle` + 参数类 + `[Handle]` 特性标注，零侵入注册，热插拔分类展示
- **零拷贝执行引擎**：节点间共享参数引用 + 写时复制语义，长流程无重复图像拷贝；算子后台线程执行不冻结 UI
- **执行可观测**：流程与算子运行记录日志、耗时和异常堆栈

## 适用人群

| 人群 | 价值 |
|---|---|
| **视觉工程师** | 通过可视化流程、参数编辑与单步执行构建和调试检测方案，并可导出 HDevelop/C# 源码 |
| **自动化 / 设备工程师** | 使用 TCP、UDP、串口、Modbus、MQTT 等通讯算子连接设备并触发流程 |
| **中小设备商与集成商** | 通过方案文件和插件化算子复用、扩展视觉工作流 |
| **高校 / 科研 / 学生** | 使用 110+ 算子学习图像处理、测量与检测流程 |
| **工厂产线维护人员** | 查看执行日志与通讯结果，定位流程运行问题 |

## 竞品对比

| 维度 | Halcon HDevelop | 海康 VisionMaster | Cognex VisionPro/Designer | 云端视觉平台 | **本项目** |
|---|---|---|---|---|---|
| 形态 | 脚本 IDE | 低代码 + 加密狗 | 低代码 + 授权 | SaaS/私有云 | **可视化低代码（开源）** |
| 授权成本 | 数万~数十万/年 | 数万/席位 | 数十万级 | 按量/按年订阅 | **免费（Halcon 运行时需自备授权）** |
| 使用方式 | 写 HDevelop 脚本 | 拖拽模块 | 拖拽/电子表格 | 上传标注训练 | **拖拽算子与连线** |
| 设备通讯 | 需自写 socket | 常规协议 | 常规协议 | 依赖网关 | **TCP/UDP/串口/Modbus/MQTT 等** |
| 视觉算法底座 | Halcon 全量 | 自研 | 自研 | 深度学习为主 | **Halcon 全量经典算法** |
| 二次开发 | C#/.NET | 受限 SDK | 受限 SDK | 无 | **C# 插件零侵入注册 + 完整源码** |
| 交付物 | 脚本/EXE | 专有运行时 | 专有运行时 | 云端服务 | **方案文件 + 可导出 HDevelop/C# 源码** |

> 说明：商业产品在长期产线打磨、官方认证支持、特定行业算法包上有深厚积累；本项目适合预算敏感、需要深度定制的场景。

## 功能特点

- **可视化流程**：拖拽算子、连接节点，支持单步、单次与连续运行
- **多协议通讯**：保留 TCP、UDP、串口、Modbus、MQTT、WebSocket 等设备通讯能力
- **可扩展**：支持通过 C# 插件添加自定义算子
- **便于交付**：保存工作流方案并导出 HDevelop/C# 源码

## 为什么选择本项目

- **成本**：平台本身开源，只需准备 HALCON 运行时及有效许可
- **效率**：可视化流程、参数编辑与执行日志帮助快速调试
- **开放**：全源码与插件体系支持按需扩展

## 项目结构

```
visionflow-studio/
│
├── HalconVisionStudio.Core/           # 算子注册中心 / 运行时模型
├── HalconVisionStudio.Shared/         # 共享库（通讯协议、日志、参数与主题）
├── HalconVisionStudio.UI/             # 工作流编辑器、对话框、主题令牌
├── HalconVisionStudio/                # 主程序（主界面与日志查看器）
│
├── Plugins/                           # 算子插件（按功能分类）
│   ├── ImageInput/                    #   读取本地图像文件
│   ├── Preprocessing/                 #   滤波/边缘/增强等 12+
│   ├── Segmentation/                  #   阈值/边缘/线条等 10+
│   ├── RegionProcessing/              #   连通/形态学/筛选等
│   ├── ShapeMatching/                 #   形状模板创建/查找/缩放匹配
│   ├── Measurement/                   #   缺陷/距离/角度/几何测量
│   ├── GrayFeature/ ShapeFeature/     #   灰度与形状特征
│   ├── ContourProcessing/             #   轮廓处理
│   ├── ResultOutput/                  #   结果输出
│   └── DeviceCommunication/           #   通讯算子（发送/接收/HTTP/Modbus）
│
├── libs/HalconRuntime/                # HALCON 26.05 x64 本地运行库
└── HalconVS.slnx                      # 解决方案
```

## 技术栈

- **.NET 10** / **WPF** / **C# 13**
- **Prism 9**（MVVM + 模块化 + Unity DI）
- **Halcon**（halcondotnet，全部视觉算法）
- **MahApps.Metro**（UI 基础）+ 自建设计令牌主题系统
- **MQTTnet**（MQTT 驱动）、**System.IO.Ports**（串口）
- TCP / UDP / WebSocket 与 Modbus 协议由应用通讯层提供

## 快速开始

### 使用发布包

在 GitHub 的 Releases 下载 Windows x64 ZIP，并解压整个目录。程序使用 .NET 10 Windows Desktop Runtime。将有效的 HALCON 26.05 Progress 许可放入解压后的 `HalconRuntime/license` 目录，再打开 `HalconVisionStudio.exe`。

### 源码编译环境

- Windows 10/11
- .NET 10 SDK
- 将 GitHub 发布包中的 `HalconRuntime` 目录复制到 `libs/HalconRuntime`，并将有效的 HALCON 许可放入 `libs/HalconRuntime/license`。构建会将该目录复制到程序旁。

### 编译运行

```bash
git clone https://github.com/Nadoric/visionflow-studio.git
cd visionflow-studio
dotnet build HalconVS.slnx
```

或用 Visual Studio 打开 `HalconVS.slnx`，还原 NuGet 后按 F5。复制可执行程序时请一并保留输出目录中的 `HalconRuntime` 和其他依赖。

### 使用流程

1. **搭流程**：从工具箱拖入算子并连线，双击节点编辑参数
2. **配设备**：将驱动配置写入 `%APPDATA%\HalconVisionStudio\communication_drivers.json`，再从通讯算子参数中选择驱动
3. **运行流程**：单步、单次或连续运行；执行日志可查看运行状态与错误详情
4. **交付方案**：保存方案文件，并按需导出 HDevelop/C# 源码

## 扩展开发：编写自定义算子

```csharp
public class MyParameter : IHandleParameter
{
    [DisplayName("半径")]
    public double Radius { get; set; } = 10;
    public IHandleParameter Clone() => (MyParameter)MemberwiseClone();
    public void Reset() => Radius = 10;
}

[Handle("我的算子", "MyOperator", "说明：做什么用", "自定义分类")]
public class MyHandle : ParameterHandleBase<MyParameter>, IHandleDataSlots
{
    public MyHandle(IDialogService dialogService) : base(dialogService) { }

    public override void Handle()
    {
        // RunParameter 里取上游图像/区域，SetOutput 输出结果
    }
}
```

参数属性还支持 `[Range]`（滑条+越界校验）、`[FileDialog]`（文件选择）、`[DriverOptions(...)]`（从应用通讯配置中筛选驱动类型）等编辑器特性——**算子 DLL 丢进插件目录即完成注册**。

## 许可证

本项目基于 [MIT License](LICENSE) 开源。HALCON 运行许可由 MVTec 提供。发布到其他机器时，请使用适用于该机器的许可。第三方依赖遵循各自协议。

## 贡献与联系

欢迎提交 Issue / Pull Request。部分高级算子（专用分割、部分轮廓测量）仍在完善中，欢迎共建。
