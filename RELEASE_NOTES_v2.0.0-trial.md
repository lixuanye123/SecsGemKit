# SecsGemKit v2.0.0-trial — 免费评估版发布说明 / Free Trial Release Notes

> **更新日期 / Updated Date**: `2026-12-16`  
> **评估形态 / Edition**: `Native`（纯自研零第三方 SECS 依赖，**0 个 `Secs4Net.dll`**，原生支持 `.NET Framework 4.8 ~ .NET 10`）  
> **重要提示 / Notice**: 本版本为免费评估版，内置编译期 **30 分钟单调时钟**限时保护（满 30 分钟自动有序断链，重启进程可重新评估），严禁用于生产机台部署。

---

## 🇨🇳 中文发布说明

### 本版本亮点
- **100% 自研零第三方 SECS 依赖引擎（`Secs.Hsms`）**：完整实现 SEMI E5（全 15 种 SECS-II 数据格式）与 SEMI E37（HSMS-SS 主被动、无反射单会话 `SelectStatus=3` 保护、T3–T8、LinkTest、Deselect/Separate/Reject、全主消息 `S9F1`）。
- **全量表驱动 GEM300（E39 / E87 / E40 / E94 / E90）**：新增完整 **SEMI E90 基板追踪状态机**（`SubstrateTransportState` / `SubstrateProcessingState` / `SubstrateLocationState` 及 `S14F1(Substrate / SubstrateLocation)` 实时查询）、补齐 **SEMI E39 对象服务**（`S14F1/F3/F5/F7/F9/F11/F27`）与 **SEMI E40 `S16F21/F22` (`PRGetSpace`)**，`EquipmentDemo` 实时展示 E90 基板状态。
- **全框架原生多目标**：直接提供 `lib/net48`、`lib/net8.0`、`lib/net10.0` Trial DLL（附完整中文 XML 注释）以及 5 个 `-trial` 本地 NuGet 包（`2.0.0-trial`），老产线 `.NET Framework 4.8` 工控机无需升级运行时即可直接集成测试。
- **全新 20/28 步协议级出厂预检（Pre-FAT）+ 真机安全只读护栏 + 严格三态判定 + 8 表原生 Excel (`.xlsx`)**：
  - 解压双击 `start-demo.bat` 自适应高分屏（100%~175% DPI）左右并排拉起 `EquipmentDemo` + `HostSimulator`（**推荐下载 `SecsGemKit-Trial-2.0.0-win-x64.zip` 免安装版，零依赖双击即跑**）。
  - 支持 **20 步标准 GEM 预检 + 可选 8 步全量 GEM300 = 28 步**、**8 步快速闭环** 及 **`--headless-fat` 命令行无人值守模式**。
  - **严格三态判定（`PASS / FAIL / N/A`）**：任何跳过或对端未实现的步骤均如实标为 `N/A` 并单独输出**实测覆盖率%**，绝不虚报 `PASS`；连机自动适配 ASCII / 数值 `1~5` / Binary `<B 0x01..0x05>` 控制态、`U4` 回退、`S5F5 L[0]` 与 `SxF0` 拒绝。
  - **真机安全只读护栏**：直连非本机回环 IP 时自动启用，跳过远程启停、EC/Recipe 写入、Stream 9 畸形帧与 GEM300 状态改写（取消勾选需通过分级确认对话框逐项放开）。
  - **机型映射 + 厂方 Spec 比对 + 8 工作表原生 Excel (`.xlsx`)**：内置 `tool-profile.sample.json` 与 `fab-spec.sample.csv`，一键导出单文件 HTML 与 **8 工作表零依赖 Excel**（`验收总览` / `FAT明细清单` / `VID变量表[SVID·DVID·ECID]` / `CEID事件表` / `ALID报警表` / `CMD命令与格式` / `事件与报警抽样` / **`厂方Spec比对`**，经 `openpyxl -W error` 零告警验证）。
  - *定位说明*：本工具为通用协议级出厂预检与规格提取工具，不替代具体晶圆厂/面板厂现场私有 EAP 业务与物理机台签核。
- **双向独立第三方 Python `secsgem v0.3.0` 互通验证**：
  - 正向：`tools\interop\run-interop.bat`（Python `secsgem` 主机 → `EquipmentDemo`，**15/15 项通过**）；
  - 反向：`tools\interop\run-host-vs-thirdparty.ps1`（C# `HostSimulator --headless-fat` → 独立 Python `secsgem` 异构设备，实测自动发现字典、严格三态判定并导出 8 表 Excel + `100%` Spec 比对）。

### 压缩包目录结构（`SecsGemKit-Trial-2.0.0[-win-x64].zip`）
```text
SecsGemKit-Trial-2.0.0/
  README-TRIAL.md             3 步极速上手指南、30 分钟自检表与限制说明
  start-demo.bat              一键启动双端 WinForms 演示闭环（含 5000 端口冲突自检）
  LICENSE-TRIAL.zh-CN.txt     评估版许可协议（中文）
  LICENSE-TRIAL.txt           评估版许可协议（英文）
  DEPENDENCIES.md             运行环境与第三方依赖清单
  CHANGELOG.md                版本变更记录
  demo/
    EquipmentDemo/            预编译设备模拟端（含全量 GEM300 E90 展示、--headless、高分屏自适应与 PLC 模拟开关）
    HostSimulator/            预编译主机测试端（含 20/28 步全量 GEM300 预检、真机安全只读护栏、tool-profile.sample.json、fab-spec.sample.csv、--headless-fat 与 HTML / 8 表 Excel 导出）
    config/                   通用示例 CSV 数据字典模板
    start-demo.bat            双端启动脚本
  lib/
    net48/                    .NET Framework 4.8 Trial DLL + 中文 XML 文档
    net8.0/                   .NET 8 Trial DLL + 中文 XML 文档
    net10.0/                  .NET 10 Trial DLL + 中文 XML 文档
  nuget/                      5 个 2.0.0-trial 本地 NuGet 包（含图标与包元数据）
  examples/
    Net48QuickStart/          .NET Framework 4.8 最小接入示例（直接引用 lib/net48）
    QuickStart/               .NET 10 三层解耦与 Generic Host 示例（直接引用 lib/net10.0）
    nuget.config.sample       本地 nuget/ 包源配置示例
  tools/
    interop/                  正向 run-interop.bat（15/15）+ 反向 run-host-vs-thirdparty.ps1（对接 Python secsgem 设备）
    ui-check/                 高分屏布局与 20/28/8 步 UIA 自动化自检脚本
  docs/                       开发手册、演示与验收手册、INTEGRATION、GEM 能力声明、SF 覆盖矩阵、.NET 4.8 评估说明
```

### 快速验证命令
```powershell
# 1. 双击根目录 start-demo.bat，在右侧 HostSimulator 点击「▶ 20 步标准 FAT」（或勾选 GEM300 全量跑 28 步）
# 2. 复现 .NET Framework 4.8 原生零依赖示例
dotnet run --project examples/Net48QuickStart/Net48QuickStart.csproj -c Release
# 3. 复现 Python secsgem 正向 15/15 互通 & 反向 HostSimulator 对接 Python 异构设备
.\tools\interop\run-interop.bat
powershell -ExecutionPolicy Bypass -File .\tools\interop\run-host-vs-thirdparty.ps1
```

---

## 🇺🇸 English Release Notes

### Highlights
- **100% Original Zero-Third-Party-SECS Engine (`Secs.Hsms`)**: Full SEMI E5 (all 15 SECS-II formats) and SEMI E37 (HSMS-SS Active/Passive, zero-reflection single-session `SelectStatus=3`, T3–T8 timers, LinkTest, Deselect/Separate/Reject, and primary-message `S9F1`).
- **Full Table-Driven GEM300 Stack (E39 / E87 / E40 / E94 / E90)**: Added full **SEMI E90 Substrate Tracking** (`SubstrateTransportState` / `SubstrateProcessingState` / `SubstrateLocationState` + live `S14F1(Substrate / SubstrateLocation)` queries), completed **SEMI E39 Object Services** (`S14F1/F3/F5/F7/F9/F11/F27`), and added **SEMI E40 `S16F21/F22` (`PRGetSpace`)**, with live E90 visualization in `EquipmentDemo`.
- **True Multi-Targeting (`.NET Framework 4.8` ~ `.NET 10`)**: Includes Trial DLLs + XML IntelliSense docs under `lib/net48`, `lib/net8.0`, and `lib/net10.0`, plus 5 local `2.0.0-trial` NuGet packages under `nuget/` (**207/207 dual-runtime unit tests PASS**, 0 warnings).
- **20/28-Step Protocol Pre-FAT + Real-Tool Safe Mode + Strict 3-State Verdict + Native 8-Sheet Excel (`.xlsx`)**:
  - Double-click `start-demo.bat` (or run CLI `--headless-fat`) to execute **20-step Standard GEM + optional 8-step Full GEM300 = 28 steps**.
  - Enforces strict **`PASS / FAIL / N/A`** verdicts and honest **Actual Verified Coverage %** (never falsely reporting skipped/unsupported steps as `PASS`); auto-adapts to ASCII, numeric `1–5`, and binary `<B 0x01..0x05>` ControlState, `U4` fallbacks, `S5F5 L[0]`, and `SxF0` aborts.
  - Auto-enables **Real-Tool Safe Read-Only Mode** for non-loopback IPs (with granular unlock dialog), supports **`tool-profile.json`** overrides and **Fab GEM Spec `.csv/.json` gap checking**, and exports both standalone HTML and an **8-sheet zero-dependency Excel (`.xlsx`)** workbook (`Overview`, `FAT Details`, `VID [SVID/DVID/ECID]`, `CEID Events`, `ALID Alarms`, `Supported CMD & SML Formats`, `Events & Alarms`, and **`Fab Spec Comparison`**, verified zero-warning via `openpyxl -W error`).
- **Bidirectional Independent Python `secsgem v0.3.0` Interop**:
  - Forward: `tools\interop\run-interop.bat` (Python `secsgem` Host → `EquipmentDemo`, **15/15 PASS**);
  - Reverse: `tools\interop\run-host-vs-thirdparty.ps1` (C# `HostSimulator --headless-fat` → independent Python `secsgem` equipment, verified live with 8-sheet Excel & 100% Spec coverage).

### Evaluation Limit & License
- Compile-time **30-minute monotonic runtime limit** per process (armed on first `CommEnable` or HSMS `Selected`). Active connections disconnect cleanly upon expiry; restart the process to begin another evaluation session.
- Strictly for internal functional verification, lab testing, and protocol-layer pre-FAT evaluation. Production deployment is prohibited (see `LICENSE-TRIAL.txt` / `LICENSE-TRIAL.zh-CN.txt`).

---

## 🔐 校验信息 / SHA256 Checksums

```text
# ★ Recommended: Self-contained zero-install Trial package (95.77 MB, bundles Windows x64 runtime, double-click start-demo.bat out of the box)
364c76b70f5740ba9e42f38545d41c2cdf395a6f657a66ae139b326b597eedd9  SecsGemKit-Trial-2.0.0-win-x64.zip

# Lightweight framework-dependent Trial package (4.19 MB, requires .NET 10 Desktop Runtime x64 for WinForms demos; core libs run on .NET 4.8 ~ .NET 10)
0f289c666746875e9836779766e7ec223d912aa971ff3fe412dc512f36c8615e  SecsGemKit-Trial-2.0.0.zip
```

Windows PowerShell 核对命令 / Verification command:
```powershell
Get-FileHash .\SecsGemKit-Trial-2.0.0-win-x64.zip -Algorithm SHA256
Get-FileHash .\SecsGemKit-Trial-2.0.0.zip -Algorithm SHA256
```

---

## 💼 商业授权 / Commercial Licensing
需要无时间限制的正式商业源码版（标准版 / `.NET 4.8` 纯自研专业版 / 双引擎旗舰版）或无限制商业二进制 SDK，支持先测后买与企业开票，请访问：
- 产品主页 / Homepage: https://lixuanye123.github.io/secsgemkit/
- GitHub Issues: https://github.com/lixuanye123/SecsGemKit/issues
- 闲鱼 / Xianyu: https://www.goofish.com/item?id=1101725495853
- 微信 / WeChat: `ouoKami_Sama`
- 邮箱 / Email: `1224846840@qq.com` / `lixuanye777@gmail.com`
