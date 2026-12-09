# Secs.Equipment 2.0.0 快速集成速查

把本库嵌进设备控制程序，用来和主机做 HSMS 上的 GEM/GEM300 通信。2.0.0 起内置自研零第三方 SECS 依赖的 `Secs.Hsms` 引擎（完整支持 **`.NET Framework 4.8` / `.NET Standard 2.0` / `.NET 8` / `.NET 10`**），在双引擎版本的 `.NET 8/10` 下同时保留 `Secs4Net [3.1.0]` 作为可选第二引擎（见 `DEPENDENCIES.md`）。设备程序负责工艺、运动和安全；本库负责会话、状态机、报文协议和 CSV 数据字典。

完整章节开发手册见 [开发手册.md](开发手册.md)，本机双端演示与验收步骤见 [演示与验收手册.md](演示与验收手册.md)。

---

## 1. 三层交付架构

| 层级 / 项目 | 作用 |
| --- | --- |
| `src/Secs.Hsms` | 第 1 层（自研零第三方 SECS 依赖）：SEMI E5（SECS-II 全 15 种数据格式编解码）+ SEMI E37（HSMS-SS 主被动建链、单会话保护、控制帧与 T3–T8 超时，四目标 `netstandard2.0;net48;net8.0;net10.0`） |
| `src/Secs.Gem` | 第 1/2 层：双引擎 `SecsSession`（默认自研 `HsmsTransport.Native`，双引擎 `.NET 8/10` 可选 `HsmsTransport.Secs4Net` + `Secs4NetInternals`）、GEM E30/E41 状态机、Stream 9（含 S9F9/S9F13）、`ILogger` 与可插拔 Spool（四目标 `netstandard2.0;net48;net8.0;net10.0`） |
| `src/Secs.Gem300` | 第 2 层：表驱动 E87（载具与装片口）/ E40（Process Job）/ E94（Control Job）状态机与 S3/S14/S16 协议处理（四目标 `netstandard2.0;net48;net8.0;net10.0`） |
| `src/Secs.Equipment` | 第 2 层统一门面：设备业务程序只需要直接引用这一层（`SecsEquipment`，全量中文 XML 注释与 `*Async` 异步 API，四目标 `netstandard2.0;net48;net8.0;net10.0`） |
| `src/Secs.Equipment.Hosting` | 可选 DI 托管扩展：`services.AddSecsEquipment(...)` + `SecsEquipmentHostedService`（四目标 `netstandard2.0;net48;net8.0;net10.0`） |
| `examples/Net48QuickStart` | `.NET Framework 4.8` 零第三方 SECS 依赖快速接入示范（直接运行回环验证或 `--listen 5000` 监听） |
| `samples/PlcBridge` | 西门子 S7（DB100/101）与倍福 TwinCAT ADS（`Pack=1` 结构体）三通道解耦桥接模板与内存模拟内核 |
| `examples/QuickStart` | 第 3 层最小接入示范：`SampleMachineAdapter` + `config/ModelA/`，支持普通模式与 `--host` 托管模式 |
| `samples/EquipmentDemo` | WinForms 设备模拟与联调面板（含传输引擎下拉切换、GEM300 状态页与模拟 PLC 桥接开关） |
| `samples/HostSimulator` | WinForms 主机测试端（主动建链、三态指示灯、一键 8 步验收闭环、GEM300 快捷控制） |
| `config/`（仓库内 `templates/csv`） | 通用脱敏起始 CSV 字典（不含任何工厂私有 ID） |

设备项目支持 **`.NET Framework 4.8`**、**`.NET Standard 2.0`**、**`.NET 8`** 与 **`.NET 10 LTS`**（新项目推荐 `net10.0` / `net10.0-windows`；存量工控机老 WinForms/WPF 项目可直接引用 `net48` 目标，无需安装 `.NET 8/10` 运行时）。源码方式直接引用 `src/Secs.Equipment/Secs.Equipment.csproj`；二进制包方式安装 `Secs.Equipment` 本地 NuGet 包（`.NET Framework 4.8` 类库/插件宿主请在 `.csproj` 中启用 `<AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>`）。

---

## 2. 最小三层接法

完整可运行代码见 `examples/QuickStart/Program.cs` 与 `examples/QuickStart/SampleMachineAdapter.cs`。

```csharp
await using var equipment = new SecsEquipment();
equipment.Configure(new SecsGemOptions
{
    Transport = HsmsTransport.Native,  // 默认自研引擎（支持 net48~net10）；双引擎 net8/10 可选 HsmsTransport.Secs4Net
    IpAddress = "127.0.0.1",           // 局域网联调改为 "0.0.0.0"
    Port = 5000,
    IsActive = false,                  // 设备端通常为被动监听
    DeviceId = 0,
    MdlN = "MODEL_A",
    SoftRev = "1.0.0",
    LinkTestEnabled = true,            // 可配置开关与周期
    LinkTestInterval = 10000,
    RejectRemoteCommandsInLocal = true,// Local 态自动拒令并触发 RemoteCommandRejected
    LogDirectory = Path.Combine(AppContext.BaseDirectory, "logs"),
});

equipment.LoadCsv(Path.Combine(AppContext.BaseDirectory, "config", "ModelA"));
equipment.SetRecipeDirectory(recipeDirectory, extension: ".rcp");
equipment.PpAllowHostDownload = true;

// 订阅三层独立状态
equipment.ConnectionStateChanged += (_, e) => Log($"HSMS: {e.Previous} -> {e.Current}");
equipment.CommunicationStateChanged += (_, e) => Log($"GEM通信: {e.Previous} -> {e.Current}");
equipment.ControlStateChanged += (_, e) =>
{
    Log($"GEM控制态: {e.Previous} -> {e.Current}");
    equipment.VariableSet(103, e.Current.ToString());
};

// 订阅状态门控拒绝事件（同时拿到拒绝码与当前态）
equipment.RemoteCommandRejected += (_, e) =>
    Log($"命令被拒 {e.CommandName}: HCACK={e.Hcack}, ControlState={e.ControlState}, Reason={e.Reason}");

// 订阅在线远程状态下的业务远程命令
equipment.RemoteCommandReceived += (_, command) =>
{
    command.Hcack = command.CommandName is "START" or "STOP" ? Hcack.Ok : Hcack.InvalidCommand;
};

equipment.Faulted += (_, fault) =>
    Console.Error.WriteLine($"{fault.Operation}: {fault.Exception.Message}");

equipment.SetControlMode(ControlState.OnlineRemote);
equipment.CommEnable();
```

注意事项：
- `DeviceId` 必须和主机报文头里的设备号一致。不一致时：默认自研 `Secs.Hsms` 引擎对所有 `S≠9` 主消息（含 `F=1`）均回 `S9F1`；若在双引擎 `.NET 8/10` 下切换为 `HsmsTransport.Secs4Net`，除 `F=1` 主消息外由 `Secs4Net` 回 `S9F1`。
- `Configure` 只能调用一次，且必须在 `CommEnable` 之前。程序退出时调用 `DisposeAsync`。
- 被动监听时，Select 完成后库会主动发 `S1F13`；主机先发 `S1F13` 也可正常建链。

---

## 3. 设备程序要接上的事件与调用

| 设备上发生的事 | 调用 / 订阅 |
| --- | --- |
| 三层状态监控 | 订阅 `ConnectionStateChanged`、`CommunicationStateChanged`、`CommunicationSubStateChanged`、`ControlStateChanged`，或直接读对应属性；设备侧主动上线调用 `RequestOnlineAsync()` |
| 状态变量变化 | `VariableSet(id, value)` |
| 要上报的采集事件 | `EventPostAsync(ceid)` / `EventPostAnnotatedAsync(ceid)`（需主机 `S2F37` 启用且处于在线通信态） |
| 报警置位或清除 | `AlarmSetAsync(alid)` / `AlarmClearAsync(alid)` |
| 业务远程命令 | 订阅 `RemoteCommandReceived`，接受时设置 `command.Hcack = Hcack.Ok` |
| 状态不允许被拒令 | 订阅 `RemoteCommandRejected`，记录 `Hcack`、`ControlState`、`Reason` |
| 主机实时读回调变量 | 订阅 `VariableRequested`，填写 `e.Value` |
| 终端显示与广播 | 订阅 `TerminalMessageReceived`（`e.IsBroadcast` 区分 `S10F9` 广播）；设备主动发终端调用 `TerminalRequestAsync` |
| 主机对时 | 订阅 `ClockSetRequested`；默认只维护内部时钟偏移，`SetSystemClock = true` 时同步改系统时钟（需管理员） |
| 程式存取与校验 | `SetRecipeDirectory(...)` 或实现 `IRecipeStore` 并调用 `SetRecipeStore(...)`；主动作业调用 `RecipeTransferAsync` / `SendRecipeVerificationAsync(ppid, errors)`（`S7F27/F28`） |
| 断线缓存（Spool） | 默认内存队列 `MemorySpoolStore`；需要进程重启恢复时在 `SecsGemOptions.SpoolStore` 中注入 `new FileSpoolStore(filePath)`（JSON Lines + `fsync`，按 `SpoolCapacity` 截断） |
| 异常管理（SEMI E41） | `ExceptionPostAsync`（`S5F9/F10`）、`ExceptionClearAsync`（`S5F11/F12`）、`ExceptionRecoverCompleteAsync`（`S5F15/F16`）；订阅 `ExceptionRecoverRequested`（`S5F13/F14`）与 `ExceptionRecoveryAbortRequested`（`S5F17/F18`） |
| 日志与 Generic Host | `SecsGemOptions.Logger` 接入标准 `ILogger`；引用 `Secs.Equipment.Hosting` 调用 `services.AddSecsEquipment(...)` 自动托管启停 |

保存 CSV 并再次 `LoadCsv` 时，主机已用 `S2F33` / `S2F35` 建好的报告链接会保留（前提是相关 VID 仍在新的数据字典中）。

---

## 4. 不用 CSV 定义数据

`Configure` 之后可直接调用 `DefineVariable`、`DefineEquipmentConstant`、`DefineCollectionEvent`、`DefineAlarm`、`DefineReport`、`LinkEventReports`（可与 `LoadCsv` 混用）。同一个 ID 再次定义即替换；名称不能含中文。

---

## 5. CSV 字典与日志

- **CSV**：从 `config/`（或仓库 `templates/csv/`）复制一份给每个机型独立维护，编码 UTF-8，名称列不含中文，描述列可用中文。
- **日志**：`SecsGemOptions.LogDirectory` 不为空时，收发 SML 报文、三层状态变化和故障按天写入 `secs-yyyyMMdd.log`，默认保留 30 天。

---

## 6. GEM300（E87 / E40 / E94 表驱动状态机 + 硬件回调桩）

`Secs.Gem300` 内置 E87（Carrier ID / SlotMap / Accessing + Load Port Transfer / AccessMode）、E40（Process Job 完整态）与 E94（Control Job 完整态）表驱动状态机，非法迁移一律返回对应 ACK/错误码而不抛异常：

- **E87 装片口与载具**：`ConfigureLoadPort(port)`、`RegisterCarrier(carrierId, port)`、`SetCarrierIdStatusAsync` / `SetSlotMapStatusAsync` / `SetCarrierAccessingStatusAsync` / `SetLoadPortTransferStateAsync` / `SetLoadPortAccessModeAsync`；主机报文支持 `S3F17`（`CarrierActionReceived` + `ReplyCarrierAction`）、`S3F21/F23/F25/F27`、`S14F1`（Carrier 与 LoadPort 属性）及 `S14F27`；
- **E40 Process Job**：`S16F11` / `S16F15` 创建（`ProcessJobsCreating` + `ReplyProcessJobs`）、`S16F5` 命令（`START/PAUSE/RESUME/STOP/ABORT`）、`S16F17` 排队出队、`S16F19` 查询全部作业；
- **E94 Control Job**：`S14F9` 创建（`ControlJobCreating` + `ReplyControlJob`）、`SelectControlJobAsync`、`S16F27` 命令（`CJStart/CJPause/CJResume/CJStop/CJAbort/CJCancel/CJDeselect/CJHOQ`）；执行中真实支持暂停/恢复/中止并自动推进载具 Accessing 状态；
- **硬件搬运与工艺**：真实搬运与工艺耗时请接入 `MoveWafer` 与 `ProcessWafer` 委托；未设置时仅作为演示桩立即完成。

同一类 GEM300 请求未应答完成时，新请求立即回“当前不能执行”，不覆盖正在等待的请求；若中途 HSMS 断线，等待中的挂起槽位会立即取消释放，重连后不粘连旧事务。

---

## 7. 明确不包含

- 真实工艺执行、运动轴控制、硬件互锁与现场 I/O（`samples/PlcBridge/PlcGemBridge.cs` 仅提供西门子 S7 / 倍福 ADS 桥接模板与内存模拟开关）
- 某家工厂的专属 EAP 方言、私有字典或私有 Recipe 二进制格式
- SECS-I 串口协议、HSMS-GS 多会话协议、`.NET Framework 4.x` 原生目标（评估报告见 [评估-NetFramework48支持.md](评估-NetFramework48支持.md)）
- SEMI E90 独立 Substrate 状态表 / `S14F1` Substrate 对象查询
- 把 `EquipmentDemo` 或 `HostSimulator` 当作量产设备 HMI 出货
- 对特定主机或 SEMI 标准的官方认证背书
