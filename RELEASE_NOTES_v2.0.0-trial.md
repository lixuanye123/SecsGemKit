# SecsGemKit v2.0.0-trial — 免费评估版发布说明 / Free Trial Release Notes

> **发布日期 / Release Date**: `2026-12-08`  
> **评估形态 / Edition**: `Native`（纯自研零第三方 SECS 依赖，**0 个 `Secs4Net.dll`**，原生支持 `.NET Framework 4.8 ~ .NET 10`）  
> **重要提示 / Notice**: 本版本为免费评估版，内置编译期 **30 分钟单调时钟**限时保护（满 30 分钟自动有序断链，重启进程可重新评估），严禁用于生产机台部署。

---

## 🇨🇳 中文发布说明

### 本版本亮点
- **100% 自研零第三方 SECS 依赖引擎（`Secs.Hsms`）**：完整实现 SEMI E5（全 15 种 SECS-II 数据格式）与 SEMI E37（HSMS-SS 主被动、无反射单会话 `SelectStatus=3` 保护、T3–T8、LinkTest、Deselect/Separate/Reject、全主消息 `S9F1`）。
- **全框架原生多目标**：直接提供 `lib/net48`、`lib/net8.0`、`lib/net10.0` Trial DLL（附完整中文 XML 注释）以及 5 个 `-trial` 本地 NuGet 包（`2.0.0-trial`），老产线 `.NET Framework 4.8` 工控机无需升级运行时即可直接集成测试。
- **开箱 30 秒双端 8 步验收**：解压双击 `start-demo.bat` 即可拉起预编译 `EquipmentDemo` + `HostSimulator`，一键跑通 8 步闭环（含 E30 Offline/Local 拒令回读、Remote 接令、`S6F11` 事件上报与断线重连恢复），窗口标题与状态栏实时展示 `[TRIAL 评估版 · 剩余 mm:ss]`。
- **独立第三方主机互通脚本**：内置 `tools/interop/`，可在本机直接用开源 Python `secsgem v0.3.0` 复现 **15/15 项互通通过**。

### 压缩包目录结构（`SecsGemKit-Trial-2.0.0.zip`）
```text
SecsGemKit-Trial-2.0.0/
  README-TRIAL.md             3 步极速上手指南与限制说明
  start-demo.bat              一键启动双端 WinForms 演示闭环
  LICENSE-TRIAL.zh-CN.txt     评估版许可协议（中文）
  LICENSE-TRIAL.txt           评估版许可协议（英文）
  DEPENDENCIES.md             运行环境与第三方依赖清单
  CHANGELOG.md                版本变更记录
  demo/
    EquipmentDemo/            预编译设备模拟端（含 --headless 与 PLC 模拟开关）
    HostSimulator/            预编译主机测试端（含一键 8 步验收闭环）
    config/                   通用示例 CSV 数据字典模板
    start-demo.bat            双端启动脚本
  lib/
    net48/                    .NET Framework 4.8 Trial DLL + 中文 XML 文档
    net8.0/                   .NET 8 Trial DLL + 中文 XML 文档
    net10.0/                  .NET 10 Trial DLL + 中文 XML 文档
  nuget/                      5 个 2.0.0-trial 本地 NuGet 包
  examples/
    Net48QuickStart/          .NET Framework 4.8 最小接入示例（直接引用 lib/net48）
    QuickStart/               .NET 10 三层解耦与 Generic Host 示例（直接引用 lib/net10.0）
  tools/interop/              Python secsgem 15/15 独立第三方主机互通验证脚本
  docs/                       演示与验收手册、INTEGRATION、GEM 能力声明、SF 覆盖矩阵、.NET 4.8 评估说明
```

### 快速验证命令
```powershell
# 1. 双击根目录 start-demo.bat，在右侧 HostSimulator 点击「一键执行 8 步验收闭环」
# 2. 复现 .NET Framework 4.8 原生零依赖示例
dotnet run --project examples/Net48QuickStart/Net48QuickStart.csproj -c Release
# 3. 复现 Python secsgem 第三方主机 15/15 互通
pip install -r tools/interop/requirements.txt
.\tools\interop\run-interop.ps1
```

---

## 🇺🇸 English Release Notes

### Highlights
- **100% Original Zero-Third-Party-SECS Engine (`Secs.Hsms`)**: Full SEMI E5 (all 15 SECS-II formats) and SEMI E37 (HSMS-SS Active/Passive, zero-reflection single-session `SelectStatus=3`, T3–T8 timers, LinkTest, Deselect/Separate/Reject, and primary-message `S9F1`).
- **True Multi-Targeting (`.NET Framework 4.8` ~ `.NET 10`)**: Includes Trial DLLs + XML IntelliSense docs under `lib/net48`, `lib/net8.0`, and `lib/net10.0`, plus 5 local `2.0.0-trial` NuGet packages under `nuget/`.
- **30-Second Automated 8-Step Acceptance Loop**: Double-click `start-demo.bat` to launch `EquipmentDemo` + `HostSimulator` side by side with a live `[TRIAL]` 30-minute monotonic countdown in the title and status bar.
- **Independent Python `secsgem` 15/15 Interop**: Run `.\tools\interop\run-interop.ps1` to independently verify 15/15 interoperability against `secsgem v0.3.0`.

### Evaluation Limit & License
- Compile-time **30-minute monotonic runtime limit** per process (armed on first `CommEnable` or HSMS `Selected`). Active connections disconnect cleanly upon expiry; restart the process to begin another evaluation session.
- Strictly for internal functional verification, lab testing, and FAT pre-evaluation. Production deployment is prohibited (see `LICENSE-TRIAL.txt` / `LICENSE-TRIAL.zh-CN.txt`).

---

## 🔐 校验信息 / SHA256 Checksums

> 如使用 `./pack-trial.ps1 -SelfContained` 重新打包自包含版本，请将下方 SHA256 替换为 `.zip.sha256` 中的实际值。

```text
# Framework-dependent Trial package (requires .NET 10 Desktop Runtime x64 for WinForms demos; core libs run on .NET 4.8 ~ .NET 10)
bc2244dc9ee4b5536dd3220fe1a9db744b5f82f182e615a53c9ef60d5be553fa  SecsGemKit-Trial-2.0.0.zip

# Self-contained Trial package (optional, if uploaded)
<REPLACE_WITH_SELF_CONTAINED_ZIP_SHA256>                          SecsGemKit-Trial-2.0.0-win-x64.zip
```

Windows PowerShell 核对命令 / Verification command:
```powershell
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
