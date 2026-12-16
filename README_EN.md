<div align="center">

**[简体中文](README.md) | [English]**

# SecsGemKit 2.0

**Equipment-side C# SECS/GEM & GEM300 protocol stack for Semiconductor, PV, FPD, and Factory Automation tools — natively supporting legacy `.NET Framework 4.8` IPCs through modern `.NET 8 / .NET 10`.**

[![.NET](https://img.shields.io/badge/.NET-Framework%204.8%20~%20.NET%2010-512BD4?style=flat-square&logo=dotnet)](docs/评估-NetFramework48支持.md)
[![Zero 3rd-Party SECS DLL](https://img.shields.io/badge/SECS%20Engine-Zero%203rd--Party%20SECS%20DLL-0EA5E9?style=flat-square)](DEPENDENCIES.md)
[![Tests](https://img.shields.io/badge/Tests-207%2F207%20Passed%20(net48%20%2B%20net10)-16A34A?style=flat-square)](docs/SF覆盖矩阵.md)
[![secsgem Interop](https://img.shields.io/badge/secsgem%20v0.3.0%20Interop-Bidirectional%20Verified-16A34A?style=flat-square)](assets/interop-secsgem-15of15.png)
[![Trial Release](https://img.shields.io/badge/Free%20Trial-v2.0.0--trial-F59E0B?style=flat-square)](https://github.com/lixuanye123/SecsGemKit/releases)

[3-Min Free Evaluation](#-3-minute-free-evaluation-no-fab-eap-required) · [Why SecsGemKit](#-why-secsgemkit-20) · [10-Line C# Quickstart](#-10-line-c-equipment-integration) · [Verified Benchmarks](#-verified-test--soak-benchmarks) · [Commercial Licensing](#-commercial-editions--services) · [Product Page](https://lixuanye123.github.io/secsgemkit/)

</div>

---

> **About This Repository**: This public repository is the showcase, documentation hub, and free Trial evaluation portal for **SecsGemKit 2.0**. **Commercial core source code (`src/`) is intentionally excluded from this repository.** Download the free Trial package from [GitHub Releases](https://github.com/lixuanye123/SecsGemKit/releases) to run the local **20/28-step GEM + Full GEM300 protocol pre-FAT suite**, reproduce bidirectional Python `secsgem` interoperability, and verify `.NET Framework 4.8` execution before purchasing a commercial license.

![SecsGemKit 2.0 EquipmentDemo & HostSimulator 8-Step Acceptance](assets/overview-dual-demo.png)

---

## 🎯 Built for Real Factory Equipment IPCs

Countless semiconductor, solar/PV, flat-panel display, and automated assembly tools still run WinForms/WPF controllers on **Windows 7 / 10 with `.NET Framework 4.8`**. Popular open-source C# SECS libraries (such as `Secs4Net 3.x`) only target `.NET 8+`, while legacy proprietary toolkits charge per-machine runtime royalties with hardware dongles and opaque black-box binaries.

**SecsGemKit 2.0** ships a **100% original, zero-third-party-SECS-dependency, zero-reflection** SEMI E5 (SECS-II) + SEMI E37 (HSMS-SS) engine (`Secs.Hsms`), layered cleanly beneath SEMI E30 (GEM 5-state control model), SEMI E41 (Exception Management), and table-driven **Full GEM300 (E39 / E87 / E40 / E94 / E90)**:

- **True 4-TFM Native Multi-Targeting**: All 5 core libraries target **`netstandard2.0`**, **`net48`**, **`net8.0`**, and **`net10.0`** with a single unified API.
- **Three Independent Readable State Layers**: HSMS link state, GEM communication state (`WaitCra / WaitDelay / Communicating`), and SEMI E30 5-state control model (`EquipmentOffline / HostOffline / AttemptOnline / OnlineLocal / OnlineRemote`) — with automatic remote-command gating (`HCACK=2` in Offline/Local).
- **One-Time Buyout, Zero Dongles**: Commercial licenses impose no per-tool royalties, no online activation, and unlimited deployments across your company's own equipment models.

---

## ⚖️ Why SecsGemKit 2.0

| Criteria | Proprietary Legacy Commercial Libraries | Bare Open-Source Transport / Incomplete Kits | **SecsGemKit 2.0** |
| --- | --- | --- | --- |
| **Licensing & Cost** | Per-tool royalties (USD 500–2,000+ / tool), USB dongles or license servers | Free transport only, or unmaintained snippets with months of hidden engineering cost | **One-time buyout (source or unrestricted SDK), zero dongles, unlimited internal tool deployments** |
| **`.NET Framework 4.8` Support** | Often legacy COM/ActiveX wrappers | `Secs4Net 3.x` requires `.NET 8+`, blocking `.NET 4.8` production IPCs | **Native `net48 / netstandard2.0 / net8.0 / net10.0`** (Pro `Native` edition has **0** third-party SECS DLLs) |
| **GEM E30 / E41 / GEM300** | Complete, but closed-source when debugging fab-specific EAP quirks | Transport only — you must build E30 state models, Spooling, Recipes, S9Fx, and GEM300 from scratch | **Turnkey stack**: E30 5-state + gating, E41 Exceptions, Memory/File Spooling, Recipe transfer + `S7F27`, **Full table-driven GEM300 (E39 Object Services / E87 / E40 / E94 / E90 Substrate Tracking)** |
| **Pre-Purchase Verification** | Usually gated behind sales calls | No end-to-end validation suite | **Free downloadable Trial**: **20/28-step Protocol Pre-FAT & Spec Extractor (auto-adapts to 3rd-party GEM tools + Real-Tool Safe Read-Only mode + strict `PASS/FAIL/N/A` verdicts + tool mapping & Fab Spec gap analysis + 8-sheet Excel `.xlsx` export)** + bidirectional Python `secsgem` interop + 207 dual-runtime unit tests |
| **PLC Bridge Templates** | Separate expensive add-ons or none | None | **Includes decoupled Siemens S7 (DB100/101) & Beckhoff TwinCAT ADS templates + in-memory simulator** |
| **Maintainability** | Black-box binary | Ad-hoc glue code | **Clean C# source editions, full XML docs, deterministic CI builds with 0 warnings (`TreatWarningsAsErrors`)** |

---

## 🚀 3-Minute Free Evaluation (No Fab EAP Required)

Try before you buy on your own Windows workstation:

1. **Download the Trial Package**: Grab **`SecsGemKit-Trial-2.0.0-win-x64.zip`** (**recommended zero-install self-contained package**, or the lightweight `SecsGemKit-Trial-2.0.0.zip`) from [GitHub Releases](https://github.com/lixuanye123/SecsGemKit/releases) and extract it.
2. **Run the 20/28-Step Protocol Pre-FAT Suite & Export HTML + Native 8-Sheet SECS/GEM Spec & Gap-Analysis Excel (`.xlsx`)**: Double-click `start-demo.bat`:
   - Launches **EquipmentDemo** (Passive `127.0.0.1:5000`) and **HostSimulator** (Active) side by side (High-DPI responsive 100%–175%).
   - Click **`▶ 20 步标准 FAT`** (or check `含 GEM300 全量 (8 项)` for **28-step Full GEM+GEM300 Pre-FAT**, or **`▶ 快速 8 步闭环`**, or run CLI `--headless-fat`). After `S1F13`/`S1F1`, it **automatically discovers the peer tool's live dictionary (`S1F11/F21/F23/S2F29/S5F5/S7F19`)** — supporting ASCII, numeric `1–5`, and binary `<B 0x01..0x05>` ControlState, `U4` fallbacks, `S5F5 L[0]`, and `SxF0` aborts — enforces **strict 3-state verdicts (`PASS / FAIL / N/A`)** with honest Actual Verified Coverage %, auto-enables **Real-Tool Safe Read-Only mode** on non-loopback IPs (with granular unlock confirmation), and supports **`tool-profile.json`** overrides plus **Fab GEM Spec `.csv/.json` gap checking** exported into an **8-sheet zero-dependency Excel (`.xlsx`)** workbook (`Overview`, `FAT Details`, `VID [SVID/DVID/ECID]`, `CEID Events`, `ALID Alarms`, `Supported CMD & SML Formats`, `Events & Alarms`, and **`Fab Spec Comparison`**).
   - *Honest scope note*: Designed as a protocol-layer pre-FAT self-check & spec-extraction tool; skipped or unsupported steps are honestly marked `N/A` and never reported as `PASS`.
3. **Reproduce Bidirectional Independent Python `secsgem` Interop & `.NET 4.8` Execution**:
   ```powershell
   # Forward interop: Independent Python secsgem v0.3.0 Host -> EquipmentDemo (15/15 PASS + HTML report)
   .\tools\interop\run-interop.bat

   # Reverse interop: C# HostSimulator --headless-fat -> Independent Python secsgem passive equipment (8-sheet Excel + Spec audit)
   powershell -ExecutionPolicy Bypass -File .\tools\interop\run-host-vs-thirdparty.ps1

   # Compile & run zero-dependency .NET Framework 4.8 loopback sample against lib/net48/
   dotnet run --project examples/Net48QuickStart/Net48QuickStart.csproj -c Release
   ```

> **Trial Evaluation Limit**: The free Trial binaries enforce a compile-time **30-minute monotonic runtime limit** per process (timer starts on first `CommEnable` or HSMS `Selected`, with a live `[TRIAL]` countdown in the demo title and status bar). At 30 minutes, active HSMS connections disconnect cleanly and subsequent reconnects/sends in the same process are rejected; restarting the process starts a fresh 30-minute evaluation window. All protocol features work without restriction during evaluation. Trial packages are strictly for internal evaluation, lab testing, and FAT pre-validation — production deployment is prohibited (see [LICENSE-TRIAL.txt](LICENSE-TRIAL.txt)).

---

## 💻 10-Line C# Equipment Integration

SecsGemKit separates **Transport (`Secs.Hsms` / `SecsSession`) → Protocol & State Machine (`Secs.Equipment`) → Tool Business Adapter + CSV Dictionary**. Integrating a new equipment model on `.NET Framework 4.8` or `.NET 10` takes ~10 lines of core setup:

```csharp
await using var eqp = new SecsEquipment();
eqp.Configure(new SecsGemOptions { IpAddress = "0.0.0.0", Port = 5000, DeviceId = 0, MdlN = "MODEL_A" });
eqp.LoadCsv("config/ModelA");                                    // Hot-reloadable CSV dictionary preserving host report links
eqp.SetControlMode(ControlState.OnlineRemote);
eqp.RemoteCommandReceived += (_, cmd) =>                         // Offline & OnlineLocal are automatically gated (HCACK=2)
{
    cmd.Hcack = cmd.CommandName == "START" ? Hcack.Ok : Hcack.InvalidCommand;
};
await eqp.CommEnableAsync();                                     // Starts HSMS Passive listener + S1F13/F14 + LinkTest
await eqp.EventPostAsync(ceid: 11);                              // Posts S6F11 (auto-spools offline & replays in order)
```

See [`examples/`](examples/README.md) (including `Microsoft.Extensions.Hosting` DI and `.NET Framework 4.8`) and [docs/INTEGRATION.md](docs/INTEGRATION.md).

---

## 🖼️ Live Application & Interop Captures

<table>
  <tr>
    <td width="50%">
      <strong>HostSimulator: Automated 8-Step Acceptance Loop (8/8 PASS)</strong><br/>
      <img src="assets/host-8step-acceptance.png" alt="HostSimulator 8-step acceptance passed" />
    </td>
    <td width="50%">
      <strong>EquipmentDemo: Independent HSMS / GEM Comm / Control State</strong><br/>
      <img src="assets/equipment-overview.png" alt="EquipmentDemo three-layer independent status" />
    </td>
  </tr>
  <tr>
    <td width="50%">
      <strong>SEMI E30 Command Gating: Automatic HCACK=2 in Offline & Local</strong><br/>
      <img src="assets/state-gating-commands.png" alt="Offline and OnlineLocal command gating" />
    </td>
    <td width="50%">
      <strong>Decoupled PLC Bridge: Siemens S7 (DB100/101) & Beckhoff TwinCAT ADS</strong><br/>
      <img src="assets/plc-bridge-s7-ads.png" alt="Siemens S7 and Beckhoff TwinCAT ADS PLC bridge" />
    </td>
  </tr>
</table>

### Independent Third-Party Host Interoperability (`secsgem v0.3.0` — 15/15 PASS)

![Python secsgem v0.3.0 15/15 Interop Passed](assets/interop-secsgem-15of15.png)

---

## 📊 Verified Test & Soak Benchmarks

| Verification Suite | Runtime / Stack | Observed Result | Reference |
| --- | --- | --- | --- |
| **Dual-Runtime Automated Unit Tests** | `.NET Framework 4.8` + `.NET 10 LTS` | **207 / 207 PASSED** (`net48`: 96 + `net10`: 111, incl. Full GEM300 E90/E39/E40, alien 3rd-party auto-adapt, Safe Read-Only mode, 8-sheet OpenXML `.xlsx` & 28/28 suite tests; **0 warnings, 0 errors** under `TreatWarningsAsErrors`) | [S/F Coverage Matrix](docs/SF覆盖矩阵.md) |
| **Bidirectional 3rd-Party Interoperability** | Open-source Python `secsgem v0.3.0` | **Forward 15/15 PASSED** (`Native` & `Secs4Net`); **Reverse Verified** (C# `HostSimulator --headless-fat` vs independent Python `secsgem` equipment: discovered `9 SV / 3 EC / 1 ALID`, 11 core GEM steps PASS, 8 unsupported features honestly `N/A`, caught `secsgem` Stream 9 defect, 8-sheet Excel `openpyxl -W error` clean with `100%` Spec coverage) | [Demo & Pre-FAT Guide](docs/演示与验收手册.md) |
| **5-Minute Compound Load Soak Test** (`SoakRunner`) | Self-built `Secs.Hsms` (`Native`), loopback | WorkingSet delta **`+1.31%`** (`41.7 → 42.2 MB`), **`0` faults**, **`100.00%`** event delivery (`3,158/3,158`, incl. disconnect Spool replay), RTT **`P50 = 0.31 ms` / `P99 = 1.57 ms`** | [GEM Capability Statement](docs/GEM能力声明.md) |
| **Real `.NET Framework 4.8` Loopback** | Windows `.NET Framework 4.8.9363.0` | `Secs4Net available on net48: False`; `S1F13/S1F3/S6F11/S2F41` all passed with 0 third-party SECS DLLs | [.NET 4.8 Assessment](docs/评估-NetFramework48支持.md) |

---

## 📋 Transparent Scope & Exclusions

- **Included**: HSMS-SS Active/Passive, single-session `SelectStatus=3`, LinkTest, T3–T8, all 15 SECS-II data formats, Stream 9 (`S9F1/F3/F5/F7/F9/F11/F13`), SEMI E30 5-state control & command gating, SEMI E41 exception lifecycle (`S5F9/F11/F13/F15/F17`), Memory & File Spooling (`S2F43/S6F23`), Recipe transfer (single file, extension, folder ZIP, formatted `S7F23/F25`, verification `S7F27`), **Full table-driven GEM300 (E39 `S14F1/F3/F5/F7/F9/F11/F27`, E87, E40 incl. `S16F21`, E94, and E90 Substrate & SubstrateLocation tracking)** with `MoveWafer` / `ProcessWafer` hooks, plus the 20/28-step protocol pre-FAT & spec-extraction tool (`HostSimulator` GUI & `--headless-fat` CLI).
- **Explicitly Excluded**: SECS-I serial, multi-session HSMS-GS, native C/C++/LabVIEW wrappers, fab-proprietary EAP dialects or proprietary binary recipe parsers (the built-in 20/28-step suite is a protocol-layer pre-FAT self-check & spec extractor, not a substitute for fab-specific acceptance sign-off), formal SEMI compliance certification endorsement, and on-site PLC/hardware commissioning.

---

## 💼 Commercial Editions & Services

> **Buyer-Friendly Terms**: **Try Before You Buy** (full-featured free Trial) · **One-Time Buyout with Unlimited Equipment Deployments (No Dongles)** · **Corporate Invoicing / Purchase Order Support** · **Upgrade by Paying the Price Difference**.

| Edition / Service | Best For | Deliverables | Target Frameworks |
| --- | --- | --- | --- |
| **Free Trial** | Risk-free technical validation & lab testing | Prebuilt Demos + 30-min Trial DLLs/NuGet + `secsgem` interop + examples | `net48 / net8.0 / net10.0` |
| **Standard Source (`Secs4Net`)** | Modern `.NET 8 / .NET 10` tools comfortable with MIT `Secs4Net 3.1.0` transport | Full GEM / Full GEM300 source + Demos + PLC templates + unit tests | `net8.0 / net10.0` |
| **Pro Source (`Native` Zero-Dependency) ★ Recommended** | Legacy **`.NET Framework 4.8`** IPCs & strict **0 third-party SECS DLL / zero-reflection** audits | **100% original `Secs.Hsms` source** + full GEM / Full GEM300 source + `Net48QuickStart` + PLC templates + dual-runtime tests + `SoakRunner` | **`netstandard2.0 / net48 / net8.0 / net10.0`** |
| **Dual-Engine Flagship Source (`Dual`)** | Teams spanning both `.NET 4.8` legacy tools and existing `Secs4Net` deployments | Both engines runtime-switchable + full source + all 207 dual-runtime tests + full tooling | **`netstandard2.0 / net48 / net8.0 / net10.0`** |
| **Unrestricted Binary SDK** | Teams needing production DLLs / NuGet without source code | Unrestricted release DLLs + XML docs + NuGet packages (no `src/`) | Per selected edition |
| **Remote FAT Commissioning Support** | Fab EAP hookup troubleshooting, SML trace analysis, timer/dictionary tuning | Remote engineering sessions (per session / per day) | All commercial buyers |
| **Single-Tool Custom Integration** | Turnkey CSV dictionary, PLC tag mapping (S7/ADS/MC/Modbus), and custom EAP flow | Scoped quote, custom adapter source code, and acceptance verification | Fixed-scope SOW |

### Maintenance & Upgrade Policy
- **`2.0.x` bug fixes**: **Free forever** for licensed buyers.
- **`2.x` minor enhancements**: **Free for 6 months** from purchase date within the same edition.
- **Edition upgrades** (e.g., Standard → Pro `Native` `.NET 4.8`): Pay only the price difference.

---

## 📬 Contact & Licensing Channels

- 🌐 **Product Homepage**: [https://lixuanye123.github.io/secsgemkit/](https://lixuanye123.github.io/secsgemkit/)
- 📦 **Free Trial Downloads (GitHub Releases)**: [https://github.com/lixuanye123/SecsGemKit/releases](https://github.com/lixuanye123/SecsGemKit/releases)
- 💬 **Technical Questions & Evaluation Feedback**: [https://github.com/lixuanye123/SecsGemKit/issues](https://github.com/lixuanye123/SecsGemKit/issues)
- 🛒 **Xianyu Store (China Escrow)**: [Xianyu Product Listing](https://www.goofish.com/item?id=1101725495853)
- 📱 **WeChat**: `ouoKami_Sama` (note: "SecsGemKit + framework/tool")
- 📧 **Business & Invoicing Email**: `lixuanye777@gmail.com` / `1224846840@qq.com`
