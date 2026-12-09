> **评估包说明**：文中提及的 src/、	ests/ 目录对应正式商业源码版的内部模块划分；当前 Trial 评估包已将其编译为 lib/ 与 
uget/ 下的多目标程序集供直接引用测试。

# `.NET Framework 4.8` 支持技术评估报告

> **实施状态更新（2026-12-07，`SecsGemKit 2.0.0` 已落地）**：本文评估的 **方案 A（自研零第三方 SECS 依赖 HSMS-SS + SECS-II 引擎）已在 `SecsGemKit 2.0.0` 正式实施完成，并进一步升级为“双引擎共存架构”**：
> - 新增 `src/Secs.Hsms` 原生实现 SEMI E5（全 15 种 SECS-II 数据格式）+ SEMI E37（HSMS-SS 主被动建链、单会话保护、控制帧与 T3–T8 超时、零反射）；
> - 全部 5 个核心库（`Secs.Hsms`、`Secs.Gem`、`Secs.Gem300`、`Secs.Equipment`、`Secs.Equipment.Hosting`）已多目标输出 **`netstandard2.0;net48;net8.0;net10.0`**，在 `ContinuousIntegrationBuild=true` 下 **0 警告 0 错误**；
> - 保留 `Secs4Net [3.1.0]` 作为 `.NET 8/10` 可选第二引擎（`SecsGemOptions.Transport = HsmsTransport.Native | HsmsTransport.Secs4Net`）（`Native` 版 0 个 `Secs4Net.dll`）；
> - 实测通过：**`net48` 真实运行时 94/94 项单元测试通过** + `net10.0` 106/106 项通过 + `examples/Net48QuickStart` 在 `.NET Framework 4.8` 实机跑通 + Python `secsgem v0.3.0` 双引擎均 **15/15 互通通过**。
>
> 以下保留 `v1.1.0` 立项前的原始评估分析正文作为架构决策记录。

> **原始评估结论（v1.1.0 阶段）**：**现阶段不建议直接在 `v1.x` 主线中强行增加 `net48` 目标框架**。由于底层依赖 `Secs4Net 3.1.0` 仅发布 `net8.0` 与 `net10.0` 程序集，增加 `net48` 不是修改 `TargetFrameworks` 即可完成的编译适配，而是涉及替换整个 HSMS 传输与 SECS-II 编解码层的架构级变更。若未来市场咨询中 `.NET Framework 4.8` 需求占比超过 30%，推荐采用**短期方案 C（进程外桥接代理，3–5 人日）快速交付**、**长期方案 A（`2.0` 版本自研 `netstandard2.0` HSMS/SECS-II 引擎，18–25 人日）**的演进路线。

---

## 一、`src/` 对 `Secs4Net 3.1.0` 的全部依赖点盘点

对 `src/Secs.Gem`、`src/Secs.Gem300`、`src/Secs.Equipment`、`src/Secs.Equipment.Hosting` 源码静态扫描结果如下（均不含 `bin/`/`obj/` 生成代码）：

### 1.1 公开类型与方法依赖

| Secs4Net 类型 / 成员 | 命中次数 / 文件数 | 典型使用文件与职责 | 替换难度 |
| --- | --- | --- | --- |
| `Item`（静态构造 `Item.L/A/B/U1..U8/I1..I8/F4/F8/Boolean`、`Format`、`Count`、`Items`、`GetString()`、`FirstValue<T>()`、`GetMemory<T>()`） | **352 处 / 11 个文件** | `ItemCodec.cs`、`GemProtocol.cs`、`Gem200Service.cs`、`RecipeService.cs`、`Gem300Host.cs`、`Gem300StateMachines.cs`、`SmlFormatter.cs` | **高**（全库 SECS-II 数据模型直接暴露 `Secs4Net.Item`） |
| `SecsFormat` 枚举 | **223 处 / 9 个文件** | `ItemCodec.cs`、`VariableDefinition`、`FormatPp`、报文解码校验 | **中**（可同名枚举替换，但属破坏性二进制签名变更） |
| `SecsMessage`（`S`、`F`、`ReplyExpected`、`SecsItem`、`Dispose()`） | **70 处 / 9 个文件** | `SecsSession.cs`、各业务 Service | **中** |
| `ConnectionState`（`Secs4Net.ConnectionState`） | **58 处 / 5 个文件** | 已由 `Secs.Gem.SecsConnectionState` 屏蔽于外部 API 之外，仅 `SecsSession` 内部映射 | **低** |
| `HsmsConnection` + `SecsGem`（`Start`、`SendAsync`、`GetPrimaryMessageAsync`、`ConnectionChanged`、`DisposeAsync`） | **23 处 / 2 个文件** | 集中在 `SecsSession.cs` 与 `Secs4NetInternals.cs` | **高**（需完整实现 HSMS-SS TCP 分帧、Select/Deselect/LinkTest/Separate 与 T3/T5/T6/T7/T8 状态机） |
| `SecsException` | **16 处 / 4 个文件** | `SecsSession.cs`（含 T3 超时识别与 S9F9 上报）、`GemController.cs` | **低** |
| `ISecsGemLogger`（`MessageIn`、`MessageOut`、`Info`、`Warning`、`Error`） | **6 处 / 3 个文件** | `SecsSession.cs`（`OutboundTrackingLogger` 捕获 SystemBytes）、`TraceLogger.cs`、`SilentLogger.cs` | **低** |
| `PrimaryMessageWrapper`（`PrimaryMessage`、`TryReplyAsync`） | **3 处 / 2 个文件** | `PrimaryMessageContext.cs`、`SecsSession.cs` | **低** |

### 1.2 受控反射依赖（`src/Secs.Gem/Secs4NetInternals.cs`）

`Secs4NetInternals` 仅集中访问 2 类内部成员，均有反射守卫测试保护：
1. `HsmsConnection._socket`（非公开 `Socket` 字段）：用于主动/被动建立连接后准确读取 `PeerAddress` 及断线时立即释放底层 Socket。
2. `HsmsConnection` 闭包委托字段中捕获的监听 `Socket`：用于 `CommDisable()` 时及时关闭被动监听端口，避免快速重启出现端口占用（`AddressAlreadyInUse`）。

> 若替换为自研 HSMS 层（方案 A），上述 2 处反射依赖可**彻底消除**，直接持有原生 `Socket` 引用。

---

## 二、三种可行方案深度对比

| 对比维度 | 方案 A：自研 HSMS-SS + SECS-II 引擎（`netstandard2.0`） | 方案 B：引入支持 `net48` 的商用友好开源库 | 方案 C：核心保持 `net8`/`net10`，提供 `net48` 进程外桥接（NamedPipe / gRPC） |
| --- | --- | --- | --- |
| **架构形态** | 在 `src/Secs.Hsms` 中实现 SECS-II 编解码（`Item`/`SecsMessage`）与 HSMS-SS（SEMI E37）状态机，多目标输出 `netstandard2.0;net8.0;net10.0` | 评估历史开源分支（如老版本 `Secs4Net 2.x` MIT 或其他社区库），替换 `Secs4Net 3.1.0` | 设备端 `net48` 老程序引用轻量 `Secs.Equipment.Net48Client`（`netstandard2.0`），通过本机命名管道（NamedPipe）或 gRPC 与 `net10` Sidecar 守护进程通信 |
| **估算工作量（人日）** | **18–25 人日**（HSMS-SS 协议与超时 7d + SECS-II 编解码与内存池 5d + `Secs.Gem`/`Gem300` 适配 4d + net48 API 降级与回归验证 6d） | **10–15 人日**（旧库源码审计与 Bug 修复 5d + 适配 352 处 `Item` API 差异 4d + 全量测试与互通回归 4d） | **3–5 人日**（定义 IPC 协议与 Sidecar 宿主机 2d + `net48` 同步/异步客户端封装 1.5d + 进程保活与回归测试 1d） |
| **技术与质量风险** | **中高**：TCP 粘包/拆包、T3/T5/T6/T7/T8 竞态、S9F1 设备号校验、大报文（≥1 MiB）分片与背压均需从零经受现场长时间压力验证 | **高**：`Secs4Net 2.x` 已停止维护多年，存在已知断线重连泄漏与 `SocketAsyncEventArgs` 竞态问题；主流商业库（如 Insphere/Hume）闭源收费，无法随源码交付 | **低**：复用当前已通过全量单测、Python `secsgem` 互通与浸泡测试的 `net8`/`net10` 核心库，协议行为 100% 一致；唯一额外成本是多一个 Sidecar 子进程管理 |
| **对现有全部单测与 `secsgem` 互通的影响** | **全量重验**：`Secs.Gem.Tests`、`Secs.Gem300.Tests`、`PlcBridge.Tests` 全部测试（需同步新增 `net48` 矩阵）及 `tools/interop` 互通与 24h 浸泡测试必须完整重跑 | **全量重验**：核心消息模型与异常类型变化会导致 `SecsSession`、Stream 9 `S9F9`、`Secs4NetInternals` 反射守卫全部重写并重测 | **零破坏**：现有核心库与全部测试完全不动，只需额外新增 10 项左右 `net48` IPC 桥接集成测试 |
| **许可证合规性** | **最优**（100% 自有知识产权，零第三方 SECS 依赖，商业源码转授权无任何传染性风险） | **需谨慎审查**（`Secs4Net 2.x` 为 MIT 可商用，但一旦修改并内嵌需保留原作者版权声明；须严禁引入 GPL/LGPL 类库） | **最优**（沿用现有 MIT 依赖清单：`Secs4Net 3.1.0` + `Microsoft.Extensions.*`，无新增高风险协议） |
| **典型延迟开销** | 本机回环 < 1 ms（进程内） | 本机回环 < 1 ms（进程内） | NamedPipe 本机 IPC 约增加 **0.2–0.8 ms**，远低于 HSMS 毫秒级网络交互与 T3（45 s） |

---

## 三、`net48` / `netstandard2.0` 下需替换的现代 .NET API 清单

若后续立项方案 A 或方案 B，除替换 `Secs4Net` 外，还需对 `src/` 中以下 `.NET 6+` 专有 API 做条件编译（`#if NETSTANDARD2_0`）或 Polyfill 替换：

| API / 语言特性 | 当前在 `src/` 中的使用情况 | `net48` / `netstandard2.0` 替代策略 |
| --- | --- | --- |
| `ArgumentNullException.ThrowIfNull` / `ArgumentException.ThrowIfNullOrWhiteSpace` | **11 处 / 7 个文件** | 抽取 `internal static class ThrowHelper` 或引入编译期 Polyfill |
| `Task.WaitAsync(TimeSpan / CancellationToken)` | **12 处 / 4 个文件**（`GemController`、`Gem300Host`、`Gem300StateMachines` 等） | 使用 `TaskCompletionSource` + `CancellationToken.Register` + `Task.WhenAny` 编写兼容扩展方法 |
| `System.Buffers.Binary.BinaryPrimitives` | **7 处 / 2 个文件**（`SecsSession` SHEAD 组装等） | 引用 NuGet `System.Memory`（MIT，支持 `netstandard2.0`）即可保留，或手写大端位移 |
| `Memory<T>` / `ReadOnlySpan<T>` / `Span<T>` | **33 处 / 6 个文件** | 引用 NuGet `System.Memory 4.5.5`（MIT） |
| `IAsyncDisposable` / `ValueTask` | **6 处 / 3 个文件** | 引用 NuGet `Microsoft.Bcl.AsyncInterfaces`（MIT） |
| `[LoggerMessage]` 源生成器（`GemLogMessages.cs`） | **9 处 / 1 个文件** | `Microsoft.Extensions.Logging.Abstractions 8.0.2` 支持 `netstandard2.0`，但 `net48` 旧 MSBuild 环境下需验证源生成器版本或回退至 `LoggerMessage.Define` |
| `OperatingSystem.IsWindows()` | **2 处 / 2 个文件**（`ClockService` 等） | 替换为 `RuntimeInformation.IsOSPlatform(OSPlatform.Windows)` |
| `System.Threading.Channels.Channel<T>` & `PeriodicTimer` | `src/` 核心库当前 **0 处**（仅用于 `samples/PlcBridge` 与 `tools/soak/SoakRunner`） | 如需在 `net48` 示例中复用 `PlcBridge`，`Channel` 可引用 `System.Threading.Channels`（支持 `netstandard2.0`），`PeriodicTimer` 替换为 `Task.Delay(..., ct)` 循环 |
| `System.IO.Compression.ZipFile` / `File.Move(..., overwrite: true)` | `RecipeStore.cs`（原子替换配方文件） | `net48` 下 `File.Move` 无 `overwrite` 重载，需改用 `File.Replace` 或 `Delete + Move` |

---

## 四、推荐路线与产品定价建议

1. **当前版本（`v1.1.x`）**：**维持 `net8.0;net10.0` 双目标**，不在主干强行降级，避免为了少数旧项目拖累核心库性能与稳定性，同时在商品页明确标明运行环境为 `.NET 8 / .NET 10`。
2. **需求验证阈值**：在咨询记录中统计“必须要求 `.NET Framework 4.8`（且无法用进程外桥接）”的客户占比。
3. **短期交付方案（咨询占比 15%–30% 时立项）**：优先落地 **方案 C（`Secs.Equipment.Net48Bridge` NamedPipe Sidecar，约 4 人日）**——老 WinForms/WPF `.NET 4.8` 设备程序零改造引入轻量客户端 DLL，背后以单文件自包含 `.NET 10` Sidecar 跑完整 `SecsGemKit 1.1` 内核，**风险最低、开发最快、不破坏现有全量测试与互通证据**。
4. **长期 2.0 演进（咨询占比 > 30% 且客单价支持时立项）**：立项 **方案 A（`SecsGemKit 2.0` 自研无依赖 `netstandard2.0` HSMS/SECS-II 引擎，约 20 人日）**，彻底摆脱对 `Secs4Net` 版本的绑定与反射守卫，原生覆盖 `net48 / net8.0 / net10.0`，并作为独立 `2.0` 旗舰版另行定价。
