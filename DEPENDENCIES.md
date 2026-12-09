> **评估包说明**：文中提及的 src/、	ests/ 目录对应正式商业源码版的内部模块划分；当前 Trial 评估包已将其编译为 lib/ 与 
uget/ 下的多目标程序集供直接引用测试。

# 运行环境与第三方依赖清单（DEPENDENCIES）

`SecsGemKit 2.0.0` 采用**双引擎共存架构**，同时提供三种商业打包形态：

| 发行形态（`-Edition`） | 内置传输引擎 | 支持目标框架（核心 5 库） | 是否包含 `Secs4Net.dll` | 适用场景 |
| --- | --- | --- | --- | --- |
| **`Native`（纯自研零第三方 SECS 依赖版）** | 仅自研 `Secs.Hsms`（SEMI E5 + E37） | `netstandard2.0;net48;net8.0;net10.0` | **否（0 个 `Secs4Net` 文件）** | `.NET Framework 4.8` 老产线、严格零第三方协议栈合规审计、100% 自主知识产权交付 |
| **`Dual`（默认，双引擎旗舰版）** | 自研 `Secs.Hsms`（默认）+ 可选 `Secs4Net [3.1.0]` | `netstandard2.0;net48;net8.0;net10.0`（`Secs4Net` 仅 `net8.0;net10.0`） | 仅 `net8.0`/`net10.0` 携带 | 同时覆盖 `.NET Framework 4.8` 与 `.NET 8/10`，运行期可通过 `SecsGemOptions.Transport` 自由切换双引擎 |
| **`Secs4Net`（传统默认 `Secs4Net` 版）** | 双引擎共存（.NET 8/10 默认 `Secs4Net [3.1.0]`，`net48` 使用自研引擎） | `netstandard2.0;net48;net8.0;net10.0` | 仅 `net8.0`/`net10.0` 携带 | 已有 `Secs4Net` 使用习惯且希望平滑过渡的存量 `.NET 8/10` 团队 |

> **零第三方 SECS 依赖声明（`Native` 版及所有 `net48` / `netstandard2.0` 目标）**：SEMI E5（SECS-II 全 15 种数据格式编解码）与 SEMI E37（HSMS-SS 主被动建链、单会话保护、控制帧与 T3–T8 超时）均由 `src/Secs.Hsms` 100% 原创实现，**不依赖任何第三方 SECS/HSMS 库，零反射**。在 `Dual` / `Secs4Net` 版本的 `net8.0` / `net10.0` 下，可选引用开源 NuGet 包 `Secs4Net [3.1.0]`（MIT）作为第二引擎。

---

## 1. 运行与开发环境要求

| 场景 | 必需环境 | 说明 |
| --- | --- | --- |
| **直接接入 `.NET Framework 4.8` 老设备上位机** | **Windows 7 SP1 / 10 / 11 + .NET Framework 4.8** | 直接引用核心库 `net48`（或 `netstandard2.0`）目标，零 `.NET 8/10` 运行时依赖；见 `examples/Net48QuickStart` |
| 直接运行本机双端 WinForms 演示闭环（`start-demo.bat`） | **Windows 10/11 + .NET 10 Desktop Runtime (x64)** | 运行 `demo/EquipmentDemo` 与 `demo/HostSimulator`（`net10.0-windows`） |
| 编译全量源码、运行 `net48` + `net10.0` 单元测试、二次开发 | **.NET 10 SDK** | 5 个核心库同时输出 `netstandard2.0;net48;net8.0;net10.0`；Visual Studio 2022/2026、Rider、VS Code 或 `dotnet` CLI 均可 |
| Linux 部署核心库 | **.NET 10 Runtime**（存量项目兼容 .NET 8 Runtime） | 5 个核心库与 `QuickStart` 均支持 Linux；`net48` 目标在 Linux 下可通过 `Microsoft.NETFramework.ReferenceAssemblies.net48` 交叉编译 |
| 可选：运行第三方主机互通脚本（`tools/interop/`） | **Python 3.10+ 与开源包 `secsgem`** | 仅用于独立验证与第三方主机互通（`pip install -r tools/interop/requirements.txt`），不进入任何 C# 生产程序 |

> **生命周期提醒**：**.NET 8 已于 2026-11-10 结束官方支持（EOL）**。演示程序与现代测试运行在 **.NET 10 LTS**；核心库同时提供 **`net48`（.NET Framework 4.8）**、**`netstandard2.0`**、**`net8.0`** 与 **`net10.0`** 四目标，既支持存量 `.NET 4.8` / `.NET 8` 工控机无缝接入，也面向 `.NET 10 LTS` 新项目长期演进。不支持 C/C++ 或 LabVIEW 原生封装。

---

## 2. 第三方开源依赖清单

### 2.1 运行时依赖（按目标框架与发行版区分）

| 包名 | 版本 | 许可协议 | 生效范围 | 用途 |
| --- | --- | --- | --- | --- |
| `Microsoft.Extensions.Logging.Abstractions` | `8.0.2` | MIT | 全部 4 个 TFM（`Secs.Gem`） | `SecsGemOptions.Logger` 标准日志接入与 `[LoggerMessage]` 零分配源生成 |
| `Microsoft.Extensions.Hosting.Abstractions` | `8.0.1` | MIT | 全部 4 个 TFM（`Secs.Equipment.Hosting`） | `services.AddSecsEquipment(...)` 与 `IHostedService` 生命周期托管扩展 |
| `System.Memory` | `4.5.5` | MIT | 仅 `netstandard2.0` / `net48` | 提供 `Span<T>` / `Memory<T>` / `BinaryPrimitives` 高性能缓冲支持 |
| `Microsoft.Bcl.AsyncInterfaces` | `8.0.0` | MIT | 仅 `netstandard2.0` / `net48` | 提供 `IAsyncDisposable` / `ValueTask` 支持 |
| `System.Text.Json` | `8.0.5` | MIT | 仅 `netstandard2.0` / `net48` | `FileSpoolStore` JSON Lines 持久化读写 |
| `Microsoft.NETFramework.ReferenceAssemblies.net48` | `1.0.3` | MIT | 仅 `net48`（`PrivateAssets="all"`，仅编译期） | 跨平台 / 无 VS Targeting Pack 环境下编译 `net48` 目标，不进入运行输出 |
| `Secs4Net` | **`[3.1.0]`（精确锁定）** | MIT | **仅 `Dual` / `Secs4Net` 版本的 `net8.0` / `net10.0`**（`Native` 版完全移除） | 可选传统 HSMS-SS / SECS-II 第二传输引擎（及其传递依赖 `CommunityToolkit.HighPerformance`、`Microsoft.Extensions.Options`、`System.IO.Pipelines`） |

### 2.2 测试与可选互通工具依赖（不进入生产程序）

| 包名 | 版本 | 许可协议 | 用途 |
| --- | --- | --- | --- |
| `Microsoft.NET.Test.Sdk` | `17.8.0` | MIT | .NET / .NET Framework 4.8 测试宿主 |
| `xunit` / `xunit.runner.visualstudio` | `2.5.3` | Apache-2.0 | 单元测试框架与发现适配器 |
| `coverlet.collector` | `6.0.0` | MIT | 测试覆盖率采集器 |
| `System.Threading.Channels` | `8.0.0` | MIT | 仅测试项目 `net48` 目标的模拟主机消息队列 |
| `secsgem`（Python，可选） | `0.3.0`（实测） | LGPL-2.1-or-later | 仅用于 `tools/interop/host_interop.py` 第三方主机独立互通验证脚本 |

---

## 3. 双引擎切换与 `Secs4Net [3.1.0]` 反射守卫说明

- **默认自研引擎（`HsmsTransport.Native`）**：直接驱动 `src/Secs.Hsms/HsmsEngine.cs`，**零反射**、直接持有原生 `Socket` 句柄，支持单会话 `SelectStatus=3` 拒绝、立即释放监听端口、对所有主消息（含 `F=1`）执行 `S9F1` DeviceId 校验，在 `.NET Framework 4.8` / `.NET Standard 2.0` / `.NET 8` / `.NET 10` 上行为完全一致。
- **可选 `Secs4Net` 引擎（`HsmsTransport.Secs4Net`，仅 `Dual` / `Secs4Net` 版 `.NET 8/10`）**：集中封装在 `src/Secs.Gem/Secs4NetTransport.cs` 与 `src/Secs.Gem/Secs4NetInternals.cs`（使用 `SECSGEM_INCLUDE_SECS4NET` 条件编译开关隔离）。保留精确版本锁定 `[3.1.0]`、反射降级防护与 `SessionTests.Secs4Net_internals_are_resolvable` 升级预警测试；在 `.NET Framework 4.8` 或 `Native` 版中尝试选用 `HsmsTransport.Secs4Net` 将明确抛出 `PlatformNotSupportedException`。
- **`.NET Framework 4.8` 宿主注意事项**：如果将本库嵌入 `.NET Framework 4.8` 类库/插件或单元测试工程（非 Exe），请在宿主 `.csproj` 中开启 `<AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>` 与 `<GenerateBindingRedirectsOutputType>true</GenerateBindingRedirectsOutputType>`（Exe 工程 MSBuild 默认已自动生成，如 `examples/Net48QuickStart`）。

---

## 4. 权属隔离说明

本交付包内的以下内容全部为独立编写的源码或通用示例模板，不包含任何工厂私有字典、真实机台型号、客户 Recipe 或未声明的闭源 DLL：

- `src/Secs.Hsms/`（2.0 全新自研零第三方 SECS 依赖引擎）
- `src/Secs.Gem/`、`src/Secs.Gem300/`、`src/Secs.Equipment/`、`src/Secs.Equipment.Hosting/`
- `examples/Net48QuickStart/`、`samples/EquipmentDemo/`、`samples/HostSimulator/`、`examples/QuickStart/`、`samples/PlcBridge/`
- `tests/Secs.Hsms.Tests/`、`tests/Secs.Gem.Tests/`、`tests/Secs.Gem300.Tests/`、`tests/PlcBridge.Tests/`
- `tools/interop/`、`tools/soak/`
- `templates/csv/`（及发行包内 `config/`）
- `docs/`、`README.md`、`CHANGELOG.md`、`LICENSE.txt`、`LICENSE.zh-CN.txt`、`Directory.Build.props`、`.editorconfig`、`start-demo.bat`、`pack-release.ps1`、`pack-sdk.ps1`
