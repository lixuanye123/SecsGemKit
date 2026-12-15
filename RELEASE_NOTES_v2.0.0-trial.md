# SecsGemKit v2.0.0-trial — 免费评估版发布说明 / Free Trial Release Notes

> **更新日期 / Updated Date**: `2026-12-15`  
> **评估形态 / Edition**: `Native`（纯自研零第三方 SECS 依赖，**0 个 `Secs4Net.dll`**，原生支持 `.NET Framework 4.8 ~ .NET 10`）  
> **重要提示 / Notice**: 本版本为免费评估版，内置编译期 **30 分钟单调时钟**限时保护（满 30 分钟自动有序断链，重启进程可重新评估），严禁用于生产机台部署。

---

## 🇨🇳 中文发布说明

### 本版本亮点
- **100% 自研零第三方 SECS 依赖引擎（`Secs.Hsms`）**：完整实现 SEMI E5（全 15 种 SECS-II 数据格式）与 SEMI E37（HSMS-SS 主被动、无反射单会话 `SelectStatus=3` 保护、T3–T8、LinkTest、Deselect/Separate/Reject、全主消息 `S9F1`）。
- **全框架原生多目标**：直接提供 `lib/net48`、`lib/net8.0`、`lib/net10.0` Trial DLL（附完整中文 XML 注释）以及 5 个 `-trial` 本地 NuGet 包（`2.0.0-trial`），老产线 `.NET Framework 4.8` 工控机无需升级运行时即可直接集成测试。
- **全新第三方机台自动适配 20/24 步标准 FAT + `S1F3 EqpCheck` + 零依赖 7 表原生 Excel (`.xlsx`) 规格档案与 HTML 双导出**：解压双击 `start-demo.bat` 即可自适应高分屏（100%~175% DPI）左右并排拉起预编译 `EquipmentDemo` + `HostSimulator`（**推荐下载 `SecsGemKit-Trial-2.0.0-win-x64.zip` 免安装版，内置完整运行时零依赖即跑**）。连机后**自动通过 `S1F11/F21/F23/S2F29/S5F5/S7F19` 发现目标机台真实字典（可直连任意第三方 GEM 机台自动适配 VID/CEID/EC/ALID 与 ASCII/数值控制态）**，一键连跑 **20 步标准 GEM FAT**（覆盖单会话 `SelectStatus=3` 抢占保护、E30 五态门控与 `HCACK=1/2/3` 拒码、**`S1F3 EqpCheck` 机台就绪预检与动态未知 VID `L[0]` 混合边界**、按真实类型改写 EC + 越界(`EAC=3`)/未知(`EAC=1`) 拒写、**动态 `S2F33/F35/F37` 绑定 + 未知 VID `DRACK=4` / 未知 CEID `LRACK=4` / 未知 RPTID `LRACK=5` 负向用例与无损还原**、Trace 含未知 SVID 拒码、报警双上报、Recipe 越权拦截与逐字节比对、`S9F1/F3/F5/F7` 负向防护、**断网期间 Spool 缓存与重连 `S6F23` 100% 补发**）+ **可选 4 步 GEM300（E87/E40/E94）全量 24 步 FAT** + **8 步快速闭环**，一键双格式导出单文件 **HTML** 与 **7 工作表原生 Excel (`.xlsx`，分表规范输出 `验收总览` / `FAT明细清单` / `VID变量表[SVID·DVID·ECID]` / `CEID事件表` / `ALID报警表` / `CMD命令与格式` / `事件与报警抽样`，自适应行高不拥挤)** 至 `reports/`。
- **独立第三方主机一键互通脚本**：内置 `tools/interop/run-interop.bat`，双击自动创建虚拟环境（PyPI 超时自动切换国内镜像）、以 Python `secsgem v0.3.0` 复现 **15/15 项互通通过**，并输出 `logs/interop/interop-report.html`。

### 压缩包目录结构（`SecsGemKit-Trial-2.0.0[-win-x64].zip`）
```text
SecsGemKit-Trial-2.0.0/
  README-TRIAL.md             3 步极速上手指南、30 分钟自检表与限制说明
  start-demo.bat              一键启动双端 WinForms 演示闭环（含 5000 端口冲突自检）
  nuget.config                本地 Trial NuGet 包离线源配置
  LICENSE-TRIAL.zh-CN.txt     评估版许可协议（中文）
  LICENSE-TRIAL.txt           评估版许可协议（英文）
  DEPENDENCIES.md             运行环境与第三方依赖清单
  CHANGELOG.md                版本变更记录
  demo/
    EquipmentDemo/            预编译设备模拟端（含 --headless、高分屏自适应与 PLC 模拟开关）
    HostSimulator/            预编译主机测试端（含第三方机台自动适配 20/24 步标准 FAT、S1F3 EqpCheck 预检、8 步快速闭环与 HTML / 7 表 Excel .xlsx 规格档案导出）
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
  tools/interop/              run-interop.bat 一键 Python secsgem 15/15 互通验证与 HTML 报告
  docs/                       开发手册、演示与验收手册、INTEGRATION、GEM 能力声明、SF 覆盖矩阵、.NET 4.8 评估说明
```

### 快速验证命令
```powershell
# 1. 双击根目录 start-demo.bat，在右侧 HostSimulator 点击「▶ 20 步标准 FAT」（或勾选 GEM300 跑 24 步全量 FAT）
# 2. 复现 .NET Framework 4.8 原生零依赖示例
dotnet run --project examples/Net48QuickStart/Net48QuickStart.csproj -c Release
# 3. 复现 Python secsgem 第三方主机 15/15 互通（直接双击批处理，自动配置虚拟环境与镜像源）
.\tools\interop\run-interop.bat
```

---

## 🇺🇸 English Release Notes

### Highlights
- **100% Original Zero-Third-Party-SECS Engine (`Secs.Hsms`)**: Full SEMI E5 (all 15 SECS-II formats) and SEMI E37 (HSMS-SS Active/Passive, zero-reflection single-session `SelectStatus=3`, T3–T8 timers, LinkTest, Deselect/Separate/Reject, and primary-message `S9F1`).
- **True Multi-Targeting (`.NET Framework 4.8` ~ `.NET 10`)**: Includes Trial DLLs + XML IntelliSense docs under `lib/net48`, `lib/net8.0`, and `lib/net10.0`, plus 5 local `2.0.0-trial` NuGet packages under `nuget/`.
- **Auto-Adapting 20/24-Step Fab FAT + `S1F3 EqpCheck` + Native 7-Sheet SECS/GEM Spec Excel (`.xlsx`) & HTML Reports**: Double-click `start-demo.bat` to launch `EquipmentDemo` + `HostSimulator` side by side with a live `[TRIAL]` 30-minute monotonic countdown. Upon connecting, `HostSimulator` automatically discovers the peer equipment dictionary (`S1F11/F21/F23/S2F29/S5F5/S7F19`) so the **20-step Standard GEM FAT (+ optional 4-step GEM300)** adapts seamlessly to any third-party SEMI E30 tool — covering positive & negative cases (`DRACK=4`, `LRACK=4`, `LRACK=5` with lossless link restoration, `EAC=1/3`, `TIAACK=2`, `S1F3 EqpCheck` unknown-VID `L[0]` & `S9F7`, `S9F1/3/5/7`, offline Spool `S6F23` replay) — and exports both standalone HTML and a zero-dependency **7-sheet Excel (`.xlsx`)** spec workbook (`Overview`, `FAT Details`, `VID [SVID/DVID/ECID]`, `CEID Events`, `ALID Alarms`, `Supported CMD & SML Formats`, `Events & Alarms`, with dynamic auto row heights).
- **Independent Python `secsgem` 15/15 Interop**: Double-click `tools\interop\run-interop.bat` (auto-provisions `.venv` and generates `logs/interop/interop-report.html`) to independently verify 15/15 interoperability against `secsgem v0.3.0`.

### Evaluation Limit & License
- Compile-time **30-minute monotonic runtime limit** per process (armed on first `CommEnable` or HSMS `Selected`). Active connections disconnect cleanly upon expiry; restart the process to begin another evaluation session.
- Strictly for internal functional verification, lab testing, and FAT pre-evaluation. Production deployment is prohibited (see `LICENSE-TRIAL.txt` / `LICENSE-TRIAL.zh-CN.txt`).

---

## 🔐 校验信息 / SHA256 Checksums

```text
# ★ Recommended: Self-contained zero-install Trial package (bundles Windows x64 runtime, double-click start-demo.bat out of the box)
d3245bdb08cf2a7159b8475f61a659e2d1c9853f37113ee2d66943eacaef369f  SecsGemKit-Trial-2.0.0-win-x64.zip

# Lightweight framework-dependent Trial package (requires .NET 10 Desktop Runtime x64 for WinForms demos; core libs run on .NET 4.8 ~ .NET 10)
6faa841809f722b64ed8138cd81e9c70426bb5cfc5cf7df3d4d9be64344029a5  SecsGemKit-Trial-2.0.0.zip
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
