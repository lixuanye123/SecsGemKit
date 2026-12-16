<div align="center">

**[简体中文] | [English](README_EN.md)**

# SecsGemKit 2.0

**面向半导体 / 光伏 / 面板 / 自动化设备上位机的 C# 设备端 SECS/GEM + GEM300 协议栈，原生支持 `.NET Framework 4.8` 老产线工控机与现代 `.NET 8 / .NET 10`。**

[![.NET](https://img.shields.io/badge/.NET-Framework%204.8%20~%20.NET%2010-512BD4?style=flat-square&logo=dotnet)](docs/评估-NetFramework48支持.md)
[![Zero 3rd-Party SECS DLL](https://img.shields.io/badge/SECS%20Engine-Zero%203rd--Party%20SECS%20DLL-0EA5E9?style=flat-square)](DEPENDENCIES.md)
[![Tests](https://img.shields.io/badge/Tests-207%2F207%20Passed%20(net48%20%2B%20net10)-16A34A?style=flat-square)](docs/SF覆盖矩阵.md)
[![secsgem Interop](https://img.shields.io/badge/secsgem%20v0.3.0%20Interop-Bidirectional%20Verified-16A34A?style=flat-square)](assets/interop-secsgem-15of15.png)
[![Trial Release](https://img.shields.io/badge/Free%20Trial-v2.0.0--trial-F59E0B?style=flat-square)](https://github.com/lixuanye123/SecsGemKit/releases)

[3 分钟免费实测](#-3-分钟免费实测无需工厂-eap) · [对比选型](#-为什么选择-secsgemkit-20) · [10 行接入示例](#-10-行极简-c-接入代码) · [实测数据](#-实测数据与压测表现) · [商业版本与报价](#-商业版本与技术服务) · [产品主页](https://lixuanye123.github.io/secsgemkit/)

</div>

---

> **关于本仓库**：本公开仓库为 **SecsGemKit 2.0 展示仓与免费评估入口**，提供完整中文/英文技术文档、能力矩阵、实拍图、最小接入示例工程与 [GitHub Releases 免费 Trial 评估包](https://github.com/lixuanye123/SecsGemKit/releases)。**核心商业源码（`src/`）不在此公开仓库中**；您可以先零成本下载免费 Trial 评估包完成本机双端 **20/28 步全量 GEM + GEM300 协议预检**、Python `secsgem` 双向互通实测以及 `.NET Framework 4.8` 实跑验证，确认满足需求后再决定是否升级正式商业授权。

![SecsGemKit 2.0 双端联调与 8 步验收实拍](assets/overview-dual-demo.png)

---

## 🎯 核心痛点与定位

大量正在运行的半导体、光伏、面板与锂电产线工控机仍运行在 **Windows 7 / 10 + `.NET Framework 4.8`（WinForms / WPF）** 上，而主流开源 C# SECS 库（如 `Secs4Net 3.x`）仅支持 `.NET 8+`，传统国外商业库则动辄每台机台数千元人民币、绑定加密狗且无法查看底层代码。

**SecsGemKit 2.0** 提供 **100% 自研、零第三方 SECS 依赖、零反射** 的 SEMI E5（SECS-II）+ SEMI E37（HSMS-SS）传输引擎，配合完整的 **SEMI E30（GEM 五态模型）**、**SEMI E41（异常管理）** 与表驱动 **全量 GEM300（E39 / E87 / E40 / E94 / E90）** 协议层：

- **全框架原生多目标**：5 大核心库统一支持 **`netstandard2.0` / `net48` / `net8.0` / `net10.0`**，老产线 `.NET 4.8` 上位机与新世代 `.NET 10` 上位机使用同一套 API；
- **三态独立回读 + 严格状态门控**：HSMS 链路态、GEM 通信态（`WaitCra / WaitDelay / Communicating`）、GEM 控制态（E30 五态：`EquipmentOffline / HostOffline / AttemptOnline / OnlineLocal / OnlineRemote`）严格解耦，Offline/Local 自动拦截业务远程命令并返回 `HCACK=2`；
- **一次买断无加密狗**：正式商业版无按台授权费、无联网激活、不限自有设备装机台数。

---

## ⚖️ 为什么选择 SecsGemKit 2.0

| 对比维度 | 传统国外商业库（加密狗 / 按台授权） | 低价残缺源码 / 开源裸库（如裸用 Secs4Net） | **SecsGemKit 2.0（本产品）** |
| --- | --- | --- | --- |
| **授权成本与方式** | 按机台收费（单台 ¥3,000–¥10,000+），依赖加密狗或 License Server | 免费或百元级，但往往缺状态机、无测试、踩坑成本极高 | **一次买断源码或无限制 SDK，无加密狗、不限自有设备装机台数** |
| **`.NET Framework 4.8` 支持** | 部分支持，多为老旧 COM / ActiveX / 闭源 DLL | 主流 `Secs4Net 3.x` 仅支持 `.NET 8+`，老产线工控机无法直接接入 | **原生支持 `net48 / netstandard2.0 / net8.0 / net10.0`**（专业版纯自研零第三方 SECS DLL） |
| **SEMI E30 / E41 / GEM300** | 完整，但黑盒难以定位厂内 EAP 细节 | 裸库仅到 HSMS/SECS-II 编解码，GEM 状态机、Spool、Recipe、GEM300 需从零手写数月 | **开箱即用**：E30 五态 + 远程命令门控 + E41 异常 + 内存/文件 Spool + 程式管理 + **全量表驱动 GEM300（E39 对象服务 / E87 / E40 / E94 / E90 基板追踪）** |
| **可验证性与测试背书** | 购买前通常难以跑全量自动化验证 | 缺少端到端测试与第三方主机互通验证 | **免费 Trial 直接下载跑**：自带 **20/28 步协议级预检与规格提取工具（自动适配第三方机台 + 真机安全只读护栏 + 严格三态 `PASS/FAIL/N/A` + 机型映射与厂方 Spec 核对 + 8 表原生 Excel `.xlsx` 吐档）** + Python `secsgem` 双向互通 + 207 次双运行时单测 |
| **PLC 对接示范** | 无或单独高价插件 | 无 | **附西门子 S7（DB100/101）+ 倍福 TwinCAT ADS 三通道解耦模板与模拟开关** |
| **源码可控性** | 闭源黑盒，遇产线特殊 EAP 方言响应慢 | 碎片化代码难以维护 | **专业/标准/双引擎源码版全量 C# 源码 + 全量中文 XML 注释 + CI 零警告** |

---

## 🚀 3 分钟免费实测（无需工厂 EAP）

您可以直接下载免费评估包在本机完整跑通，**先实测再决定**：

1. **下载免费评估包**：前往 [GitHub Releases](https://github.com/lixuanye123/SecsGemKit/releases) 下载 **`SecsGemKit-Trial-2.0.0-win-x64.zip`**（**推荐，内置完整运行时，免装任何环境双击即跑**；已装 `.NET 10 Desktop Runtime` 也可下载轻量包 `SecsGemKit-Trial-2.0.0.zip`）并解压。
2. **双击 `start-demo.bat` 跑通 20/28 步协议级出厂预检并一键导出 HTML + 8 表原生 Excel (`.xlsx`) 规格档案与 Spec 比对**：
   - 自动并排启动左侧 **设备模拟端（`EquipmentDemo`）** 与右侧 **主机测试端（`HostSimulator`）**（自适应 100%~175% 高分屏缩放）；
   - 在右侧点击 **`▶ 20 步标准 FAT`**（或勾选 `含 GEM300 全量 (8 项)` 执行 **28 步全量 GEM+GEM300 预检**；亦保留 **`▶ 快速 8 步闭环`** 与 CLI `--headless-fat` 无人值守模式）：
     - **第三方机台自动适配 + 严格三态判定（`PASS / FAIL / N/A`）**：连机后自动通过 `S1F11/F21/F23/S2F29/S5F5/S7F19` 发现对端字典（兼容 ASCII / 数值 `1~5` / Binary `0x01~0x05` 控制态、`U4` 回退、`S5F5 L[0]` 与 `SxF0` 拒绝），任何跳过或对端未实现的条目均如实标为 **`N/A`** 并计算真实**实测覆盖率%**，绝不虚报通过；
     - **真机安全只读护栏 + 机型映射/厂方 Spec 比对**：直连非本机 IP 时自动开启 **`真机安全只读`**（跳过远程动作、EC/Recipe 写入、Stream 9 异常帧与 GEM300 状态修改，取消勾选需分级授权确认）；支持通过 **`机型映射/Spec ▾`** 导入 `tool-profile.json` 覆写非标 ID，或导入厂方 `.csv/.json` 规格表做缺口核对；
     - 15 秒内覆盖单会话 `SelectStatus=3` → E30 五态门控与 `HCACK=1/2/3` → **`S1F3 EqpCheck` 预检与未知 VID `L[0]` 混合边界** → EC 按类型改写与越界(`EAC=3`)/未知(`EAC=1`) 拒写 → **`S2F33/F35/F37` 动态绑定（含 `DRACK=4`/`LRACK=4`/`LRACK=5` 负向与无损还原）** + Trace → 报警/对时/终端/回环 → Recipe 越权拦截与逐字节比对 → `S9F1/F3/F5/F7` → **断网 Spool 补发** → **全量 GEM300 8 步闭环（E39 `S14F5/F7/F27/F3/F11`、E87 端口组/载具 ContentMap、E40 `S16F21` 队列余量/多 PJ、E94 `CJHOQ`/取消、E90 基板建账与 `AtSource→AtDestination/Processed` 追踪）**（默认双端 **20/20 或 28/28 全绿通过**）；
     - 一键导出分章节 **HTML** 与 **8 工作表原生 Excel (`.xlsx`)**（`验收总览` / `FAT明细清单` / `VID变量表[SVID·DVID·ECID]` / `CEID事件表` / `ALID报警表` / `CMD命令与格式` / `事件与报警抽样` / **`厂方Spec比对`**）。
3. **本机亲自复现第三方 Python `secsgem` 双向互通 & `.NET 4.8` 实跑**：
   ```powershell
   # 正向互通：独立第三方开源主机 secsgem v0.3.0 -> EquipmentDemo（15/15 PASS + HTML 报告）
   .\tools\interop\run-interop.bat

   # 反向互通：C# HostSimulator --headless-fat -> 独立 Python secsgem 异构设备（自动发现 + 严格三态 + 8 表 Excel）
   powershell -ExecutionPolicy Bypass -File .\tools\interop\run-host-vs-thirdparty.ps1

   # 在真实 .NET Framework 4.8 上编译运行零依赖示例（验证 S1F13/S1F3/S6F11/S2F41）
   dotnet run --project examples/Net48QuickStart/Net48QuickStart.csproj -c Release
   ```

> **Trial 评估版说明**：免费评估包内置编译期 **30 分钟单调时钟**限制（进程首次 `CommEnable` 或 `Selected` 后计时，窗口标题与状态栏实时倒计时），满 30 分钟后自动触发有序断链并拒绝同进程重连；重启进程可继续评估。到期前全部 GEM / 全量 GEM300 / PLC 模拟 / 20+8 步协议级预检与 8 表 Excel 吐档功能 **100% 开放**。评估包仅限内部测试、联调演示与 FAT 预评估，禁止用于生产机台部署（详见 [LICENSE-TRIAL.zh-CN.txt](LICENSE-TRIAL.zh-CN.txt)）。

---

## 💻 10 行极简 C# 接入代码

架构严格按 **传输会话层（`Secs.Hsms` / `SecsSession`）→ 协议状态机层（`Secs.Equipment`）→ 机型业务层（CSV 字典 + 回调）** 三层解耦。老产线 `.NET Framework 4.8` 或新项目 `.NET 10` 上位机接入仅需约 10 行核心代码：

```csharp
await using var eqp = new SecsEquipment();
eqp.Configure(new SecsGemOptions { IpAddress = "0.0.0.0", Port = 5000, DeviceId = 0, MdlN = "MODEL_A" });
eqp.LoadCsv("config/ModelA");                                    // CSV 字典（支持通信中热重载且保留主机报告链接）
eqp.SetControlMode(ControlState.OnlineRemote);
eqp.RemoteCommandReceived += (_, cmd) =>                         // Offline / Local 已由 SDK 自动门控拒绝 (HCACK=2)
{
    cmd.Hcack = cmd.CommandName == "START" ? Hcack.Ok : Hcack.InvalidCommand;
};
await eqp.CommEnableAsync();                                     // 自动监听 HSMS + 发起 S1F13/F14 + LinkTest
await eqp.EventPostAsync(ceid: 11);                              // 一行上报 S6F11（断线时自动入 Spool，恢复后顺序补发）
```

完整三层接入示例（含 `Microsoft.Extensions.Hosting` 依赖注入与 `.NET Framework 4.8` 示例）见 [`examples/`](examples/README.md) 与 [docs/INTEGRATION.md](docs/INTEGRATION.md)。

---

## 🖼️ 界面与功能实拍

<table>
  <tr>
    <td width="50%">
      <strong>主机测试端：一键 8 步验收全部通过（8/8）</strong><br/>
      <img src="assets/host-8step-acceptance.png" alt="HostSimulator 8-step acceptance passed" />
    </td>
    <td width="50%">
      <strong>设备模拟端：HSMS / GEM 通信 / 控制态三层独立回读</strong><br/>
      <img src="assets/equipment-overview.png" alt="EquipmentDemo three-layer independent status" />
    </td>
  </tr>
  <tr>
    <td width="50%">
      <strong>SEMI E30 状态门控：Offline / Local 自动拒令（HCACK=2）</strong><br/>
      <img src="assets/state-gating-commands.png" alt="Offline and OnlineLocal command gating" />
    </td>
    <td width="50%">
      <strong>产线 PLC 桥接：西门子 S7（DB100/101）+ 倍福 TwinCAT ADS</strong><br/>
      <img src="assets/plc-bridge-s7-ads.png" alt="Siemens S7 and Beckhoff TwinCAT ADS PLC bridge" />
    </td>
  </tr>
</table>

### 独立第三方协议栈（Python `secsgem v0.3.0`）15/15 互通实测

![Python secsgem v0.3.0 15/15 Interop Passed](assets/interop-secsgem-15of15.png)

---

## 📊 实测数据与压测表现

所有数据均由仓库内置自动化测试、第三方 `secsgem` 互通脚本及 `SoakRunner` 压测工具实测得出（可由评估包或源码包复现）：

| 验证项目 | 运行环境 / 目标框架 | 实测结果 | 参考文档 |
| --- | --- | --- | --- |
| **双运行时全量单元测试** | `.NET Framework 4.8` + `.NET 10 LTS` | **207 / 207 全部通过**（`net48` 96 项 + `net10` 111 项，含全量 GEM300 E90/E39/E40、异构第三方机台自动适配、真机安全只读、8 表 Excel 与 28/28 全覆盖单测；CI 开启 `TreatWarningsAsErrors` **0 警告 0 错误**） | [SF 覆盖矩阵](docs/SF覆盖矩阵.md) |
| **第三方开源协议栈双向互通** | Python `secsgem v0.3.0`（独立协议栈） | **正向 15/15 全通过**（`Native` 与 `Secs4Net` 双引擎）；**反向实测通过**（C# `HostSimulator --headless-fat` 探测独立 Python `secsgem` 异构设备，自动发现 `9 SV / 3 EC / 1 ALID`，11 项核心 GEM 通过、8 项未实现能力诚实标 `N/A`、精准捕获 Stream 9 缺陷并输出 `100%` Spec 覆盖 8 表 Excel） | [演示与验收手册](docs/演示与验收手册.md) |
| **5 分钟复合负载浸泡压测**（`SoakRunner`） | 自研 `Secs.Hsms`（Native）引擎，本机回环 | WorkingSet 增幅 **`+1.31%`**（`41.7 → 42.2 MB`）、**`0` 未处理异常**、事件送达 **`100.00%`**（`3,158/3,158`，含强制断线 Spool 补发）、往返时延 **`P50 = 0.31 ms` / `P99 = 1.57 ms`** | [GEM 能力声明](docs/GEM能力声明.md) |
| **`.NET Framework 4.8` 实机回环** | Windows `.NET Framework 4.8.9363.0` | `Secs4Net available on net48: False`，零第三方 SECS DLL 直接跑通 `S1F13/S1F3/S6F11/S2F41` | [.NET 4.8 评估报告](docs/评估-NetFramework48支持.md) |

---

## 📋 协议能力范围与透明边界

- **明确包含**：
  - **HSMS-SS（SEMI E37）**：主动/被动、单会话 `SelectStatus=3` 保护、LinkTest、T3–T8 超时、Deselect/Separate/Reject；
  - **SECS-II（SEMI E5）**：全 15 种数据格式编解码、1/2/3 字节长度头、大端序、畸形帧/嵌套深度防护、Stream 9 全系（`S9F1/F3/F5/F7/F9/F11/F13`）；
  - **GEM（SEMI E30 & E41）**：`S1`/`S2`/`S5`/`S6`/`S7`/`S10` 核心报文（详见 [SF 覆盖矩阵](docs/SF覆盖矩阵.md)）、E30 五态控制模型、远程命令门控、CSV 热重载、内存与落盘文件 Spool（`FileSpoolStore`）、单文件/扩展名/文件夹 ZIP 程式及 `S7F27` 校验、E41 异常完整闭环；
  - **全量 GEM300（E39 / E87 / E40 / E94 / E90）**：表驱动载具/装片口（`S3F17/F21/F23/F25/F27`）、Process Job 与队列容量（`S16F5/F11/F15/F17/F19/F21`）、Control Job（`S14F9`、`S16F27`）、完整 E39 对象服务（`S14F1/F3/F5/F7/F9/F11/F27`）与 **SEMI E90 基板追踪状态机（`SubstrateTransportState` / `SubstrateProcessingState` / `SubstrateLocationState` 及 `S14F1(Substrate / SubstrateLocation)` 实时查询）**；真实机械手搬运与工艺由设备方挂载 `MoveWafer` / `ProcessWafer` 委托；
  - **协议级出厂预检与规格提取工具（`HostSimulator`）**：20/28 步自动化预检、严格三态 `PASS/FAIL/N/A` 实测覆盖率、非回环 IP 自动开启真机安全只读护栏、`tool-profile.json` 机型映射、厂方 `.csv/.json` Spec 核对、8 表原生 Excel (`.xlsx`) 与 `--headless-fat` 命令行导出。
- **明确不包含（绝不夸大）**：
  - ❌ SECS-I 串口协议、HSMS-GS 多会话协议；
  - ❌ C/C++、LabVIEW 原生封装（本产品面向 C# / .NET 生态）；
  - ❌ 某一家晶圆厂/面板厂私有 EAP 方言或私有二进制 Recipe 解析（内置 20/28 步自检定位为**协议级 Pre-FAT 自检与规格提取工具**，不替代厂方现场私有业务与物理机台验收）；
  - ❌ SEMI 官方符合性认证背书（本仓库提供的为工程实测与双向第三方开源协议栈互通证据）；
  - ❌ 现场真机 PLC / 运动轴硬件调试（源码版仅附西门子 S7 与倍福 ADS 桥接代码模板及模拟开关）。

详细逐项对照表请查阅 [docs/GEM能力声明.md](docs/GEM能力声明.md) 与 [docs/SF覆盖矩阵.md](docs/SF覆盖矩阵.md)。

---

## 💼 商业版本与技术服务

> **采购友好承诺**：**支持先测后买**（先用免费 Trial 实测验收） · **一次买断不限自有设备装机台数（无加密狗）** · **支持配合企业对公/报销开票** · **支持后续补差价跨档升级**。

| 版本 / 服务形态 | 核心特性与适用场景 | 交付内容 | 目标框架 |
| --- | --- | --- | --- |
| **免费评估版（Trial）** | 零成本验证协议能力、20/28 步全量 GEM300 预检与 `secsgem` 双向互通 | 预编译双端 Demo + Trial DLL/NuGet（30 分钟限时）+ 双向互通脚本 + 最小示例 | `net48 / net8.0 / net10.0` |
| **标准源码版（`Secs4Net`）** | 面向仅需现代 `.NET 8 / .NET 10` 的新设备上位机（底层采用开源 `Secs4Net 3.1.0`） | 完整 GEM / 全量 GEM300 业务源码 + 双端 Demo + PLC 桥接模板 + 单测 | `net8.0 / net10.0` |
| **专业源码版（`Native` 纯自研零依赖）★ 主推** | 面向 `.NET Framework 4.8` 老产线工控机及严格要求 **0 第三方 SECS DLL / 零反射** 的设备商 | **100% 自研 `Secs.Hsms` 全源码** + GEM / 全量 GEM300 源码 + `Net48QuickStart` + PLC 桥接模板 + 双运行时单测 + `SoakRunner` | **`netstandard2.0 / net48 / net8.0 / net10.0`** |
| **双引擎旗舰源码版（`Dual`）** | 同时兼顾老产线 `.NET 4.8` 与存量 `Secs4Net` 团队，运行期一键切换双引擎 | 自研 `Secs.Hsms` + 可选 `Secs4Net` 全套双引擎源码 + 207 项全量双运行时单测 + 全套工具 | **`netstandard2.0 / net48 / net8.0 / net10.0`** |
| **无限制商业二进制 SDK 版** | 只需无时间限制的编译后 DLL / NuGet 集成，预算敏感团队 | 无 30 分钟限制的正式 DLL + XML 注释 + 本地 NuGet 包（不含 `src/` 源码） | 按所选版本（`net48`~`net10.0`） |
| **远程 FAT 联调陪跑服务** | 按次 / 按天远程协助对接厂方 EAP、分析 SML 抓包、排查 Host 建链与状态机细节 | 远程屏幕共享 / 报文诊断 / CSV 字典与超时调优 | 适用所有商业版客户 |
| **单机型定制接入服务** | 针对单款机型定制 CSV 点表、PLC 点位映射（S7/ADS/MC/Modbus）与特定 EAP 流程适配 | 按需求书评估工期与报价，交付可验收源码与文档 | 按项目约定 |

### 升级政策
- **`2.0.x` 缺陷修复**：已购客户**永久免费**获取；
- **`2.x` 同版本功能增强**：购买后 **6 个月内免费**获取；
- **跨版本形态升级**（如标准版升级至纯自研 `.NET 4.8` 专业版）：支持**补差价升级**。

---

## 📬 联系方式与购买渠道

- 🌐 **产品官网 / 详情落地页**：[https://lixuanye123.github.io/secsgemkit/](https://lixuanye123.github.io/secsgemkit/)
- 📦 **免费 Trial 下载（GitHub Releases）**：[https://github.com/lixuanye123/SecsGemKit/releases](https://github.com/lixuanye123/SecsGemKit/releases)
- 💬 **技术评估提问（GitHub Issues）**：[https://github.com/lixuanye123/SecsGemKit/issues](https://github.com/lixuanye123/SecsGemKit/issues)
- 🛒 **闲鱼官方担保交易**：[闲鱼商品直达（SecsGemKit 2.0）](https://www.goofish.com/item?id=1101725495853)
- 📱 **商务 / 技术咨询微信**：`ouoKami_Sama`（请备注“SecsGemKit + 机型/框架”）
- 📧 **商务与企业开票邮箱**：`1224846840@qq.com` / `lixuanye777@gmail.com`

---

## 📚 配套公开文档导航

- [开发手册（三层解耦架构与业务接入指南）](docs/开发手册.md)
- [演示与协议级预检手册（20/28 步全量 GEM300 + 真机安全护栏 + 8 表 Excel）](docs/演示与验收手册.md)
- [快速 API 集成速查（INTEGRATION.md）](docs/INTEGRATION.md)
- [GEM / GEM300 能力声明表](docs/GEM能力声明.md)
- [Stream / Function 覆盖矩阵](docs/SF覆盖矩阵.md)
- [.NET Framework 4.8 零依赖方案架构说明](docs/评估-NetFramework48支持.md)
- [运行环境与第三方开源依赖清单（DEPENDENCIES.md）](DEPENDENCIES.md)
- [版本变更记录（CHANGELOG.md）](CHANGELOG.md)
- [评估版使用许可协议（中文 / English）](LICENSE-TRIAL.zh-CN.txt)
