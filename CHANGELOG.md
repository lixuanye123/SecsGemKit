# Changelog

All notable changes to **SecsGemKit** will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0] - 2026-12-15

### Added
- **Universal Third-Party GEM Equipment Auto-Adaptation & Native Excel (`.xlsx`) FAT Reporting (`samples/HostSimulator`)**:
  - Upgraded `HostSimulator` to a **20-step Standard Fab GEM FAT (+ optional 4-step GEM300 E87/E40/E94 = 24 steps)** plus standalone **`S1F3 EqpCheck`** readiness & boundary pre-check.
  - Added automatic equipment dictionary introspection (`EquipmentProfile` via `S1F11`/`S1F21`/`S1F23`/`S2F29`/`S5F5`/`S7F19`) right after `S1F13`/`S1F1`, dynamically adapting `ControlState` (ASCII and SEMI E30 numeric `1~5`), `ProcessState`, `Recipe`, typed `EC` (`U1/U2/U4/I4/F4`), `CEID`, `ALID`, and collision-free missing probe IDs to any third-party SEMI E30 tool.
  - Added comprehensive positive + negative test assertions across `S2F33`/`S2F35`/`S2F37` (unknown VID `DRACK=4`, unknown CEID `LRACK=4`, unknown RPTID `LRACK=5`, dynamic bind + `S6F15`/`S6F19`/`S6F11` verification + lossless original-link restoration), `S2F15` (`EAC=1` unknown ECID + `EAC=3` out-of-range), `S2F23` (`TIAACK=2` unknown SVID), `S1F3` (`L[0]` unknown VID + `S9F7`), and `S9F1/F3/F5/F7`.
  - Added zero-dependency native OpenXML **7-worksheet Excel (`.xlsx`) spec & FAT report exporter** (`ExcelReportExporter`: `验收总览`, `FAT明细清单`, `VID变量表 [SVID/DVID/ECID]`, `CEID事件表`, `ALID报警表`, `CMD命令与格式`, `事件与报警抽样`, with dynamic auto row height & zero clipping) alongside chapter-grouped standalone HTML export.
  - Added `ThirdPartyFatAutoAdaptTests` verifying end-to-end discovery, positive/negative checks, lossless restore, and OpenXML `.xlsx` generation against a zero-overlap alien third-party machine (`201/201` total dual-runtime unit tests).
- **Self-Built Zero-Third-Party-SECS-Dependency Engine (`src/Secs.Hsms`)**:
  - Implemented complete SEMI E5 (SECS-II) binary encoder/decoder (`Secs2Codec`, `Item`, `SecsMessage`, `SecsFormat`, `SecsException`) covering all 15 data formats, 1/2/3-byte length headers, Big-Endian wire layout, and strict malformed-frame / nesting-depth validation.
  - Implemented complete SEMI E37 (HSMS-SS) native TCP transport engine (`HsmsEngine`) with Passive/Active loops, native single-session protection (`SelectStatus=3` without reflection), `Select`/`Deselect`/`Linktest`/`Separate`/`Reject` control transactions, `T3`/`T5`/`T6`/`T7`/`T8` timeouts, `S9F1` DeviceId mismatch checking on all primary messages (`S!=9`), `SxF0` / `S9Fx` transaction aborting, and immediate socket release on `StopAsync`.
- **Full `.NET Framework 4.8` & `.NET Standard 2.0` Multi-Targeting**:
  - All 5 core libraries (`Secs.Hsms`, `Secs.Gem`, `Secs.Gem300`, `Secs.Equipment`, `Secs.Equipment.Hosting`) now multi-target **`netstandard2.0;net48;net8.0;net10.0`** with full Chinese XML IntelliSense docs and 0 warnings under `ContinuousIntegrationBuild=true`.
  - Added runnable `.NET Framework 4.8` sample `samples/Net48QuickStart` (verified live on Windows `.NET Framework 4.8.9363.0`).
- **Dual-Engine Coexistence & Separate Commercial Packaging (`Dual` / `Native` / `Secs4Net`)**:
  - Added `HsmsTransport` enum (`Native` = built-in `Secs.Hsms` on all 4 TFMs; `Secs4Net` = optional `Secs4Net [3.1.0]` + `Secs4NetInternals` on `net8.0;net10.0`) selectable via `SecsGemOptions.Transport`, `EquipmentDemo` UI dropdown, `--transport` CLI flag, and MSBuild flags (`SecsGemIncludeSecs4Net` / `SecsGemDefaultTransport`).
  - Upgraded `pack-release.ps1` and `pack-sdk.ps1` with `-Edition Dual|Native|Secs4Net` so pure zero-`Secs4Net` (`Native`, 0 `Secs4Net.dll`) and dual-engine (`Dual` / `Secs4Net`) editions can be packaged cleanly as separate commercial deliverables.
- **Expanded `.NET 4.8` + `.NET 10` Automated Test Matrix**:
  - Added `tests/Secs.Hsms.Tests` (`net48;net10.0`, 7 tests) and multi-targeted `Secs.Gem.Tests` (`net48;net10.0`) and `Secs.Gem300.Tests` (`net48;net10.0`), plus `Native` ↔ `Secs4Net` cross-engine interoperability tests (94/94 PASS on real `.NET Framework 4.8` + 106/106 PASS on `.NET 10` = 200/200 total test runs).
  - Verified Python `secsgem v0.3.0` third-party host interop **15/15 PASS** on both `Native` and `Secs4Net` engines.

## [1.1.0] - 2026-12-04

### Added
- **GEM300 Table-Driven State Machines (`src/Secs.Gem300`)**:
  - **SEMI E87 (CMS)**: modeled `CarrierIdStatus`, `SlotMapStatus`, `CarrierAccessingStatus`, `LoadPortTransferState`, and `LoadPortAccessMode` with strict table-driven transitions (illegal transitions return defined ACK/error codes without throwing), automatic CEID 41–45 reporting, `S3F21/F22` (Port Group Definition), `S3F23/F24` (Port Group Action), `S3F25/F26` (Port Action), `S3F27/F28` (Change Access), and `S14F1` Carrier & LoadPort attribute queries.
  - **SEMI E40 (PJM)**: modeled `SettingUp`, `WaitingForStart`, `Paused`, `Stopping`, `Aborting`, `Stopped`, `Aborted` along with `S16F5/F6` (`PRJobCommand`), `S16F17/F18` (`PRJobDequeue`), and `S16F19/F20` (`PRGetAllJobs`).
  - **SEMI E94 (CJM)**: modeled `Selected`, `WaitingForStart`, `Paused`, `Stopped`, `Aborted`, `SelectControlJobAsync`, and `S16F27/F28` (`CJStart`, `CJPause`, `CJResume`, `CJStop`, `CJAbort`, `CJCancel`, `CJDeselect`, `CJHOQ`) with real pause/resume/cancel execution gating and automatic Carrier Accessing progression.
  - Added live **GEM300 状态** page to `EquipmentDemo` and quick GEM300 command buttons (`S3F25/F27`, `S16F5/F19/F27`) to `HostSimulator`, plus 5 new state-machine unit tests in `Secs.Gem300.Tests` (13 total).
- **SEMI E41 Full Exception Management (`src/Secs.Gem`)**:
  - Maintained exception instance registry (`Posted` / `Recovering` / `Cleared`), added `ExceptionClearAsync` (`S5F11/F12`), `ExceptionRecoverCompleteAsync` (`S5F15/F16`), `ExceptionRecoveryAbortRequested` (`S5F17/F18`), `GetException`/`GetExceptions`, and unknown `EXID` rejection; upgraded `GEM能力声明.md` Exception Management to **实现**.
- **Long-Run Stability Soak Tool (`tools/soak/SoakRunner`)**:
  - Added `net10.0` loopback soak runner (default 24 h, CI 5 min) driving concurrent 100 ms `S6F11`, 1 s 50-SV `S1F3`, 10 s `S2F41`, periodic HSMS disconnect/Spool/reconnect replay, and 512 KB `S7F3` downloads; outputs `soak-metrics.csv` and `soak-report.md` with Mermaid `xychart-beta` memory & RTT charts.
- **`.NET Framework 4.8` Technical Assessment**:
  - Added [docs/评估-NetFramework48支持.md](docs/评估-NetFramework48支持.md) auditing all `Secs4Net` usages, comparing 3 architectural options, and listing `net48` API replacements.

## [1.0.1] - 2026-12-04

### Added
- **Decoupled PLC Bridge Library & Tests (`samples/PlcBridge`, `tests/PlcBridge.Tests`)**:
  - Extracted `PlcGemBridge`, `SiemensS7PlcClient` (DB100/101), `BeckhoffAdsPlcClient` (`Pack=1` struct), and `SimulatedMachineCore` into standalone `samples/PlcBridge`; decoupled `PollLoopAsync`, `ReportLoopAsync` (bounded `GemActionQueue` that never drops handshake actions), and `WriteLoopAsync` so slow host responses never block PLC SV polling; added PLC disconnect recovery (`[PLC 恢复]` + `RequestOnlineAsync`); added 9 unit tests in `PlcBridge.Tests`.
- **Complete Chinese XML Documentation**:
  - Documented all `public` / `protected` APIs across `Secs.Gem`, `Secs.Gem300`, `Secs.Equipment`, and `Secs.Equipment.Hosting`, removed `CS1591` suppression, and shipped `.xml` IntelliSense docs in NuGet packages.
- **Unified Engineering Config & CI Hardening**:
  - Added root `Directory.Build.props` (`Deterministic=true`, `TreatWarningsAsErrors` when `ContinuousIntegrationBuild=true`) and `.editorconfig` (Reliability & Performance analyzers fixed with 0 warnings); upgraded `.github/workflows/ci.yml` with Release build, coverage summary, Windows Python `secsgem` interop, 5-minute soak smoke test, and release pack hygiene audit.
- **Standard `*Async` APIs, `ILogger`, and Generic Host (`src/Secs.Equipment.Hosting`)**:
  - Added `*Async(..., CancellationToken = default)` overloads to all `Task`-returning methods on `SecsEquipment` while preserving legacy signatures (`[EditorBrowsable(EditorBrowsableState.Never)]`) for zero breaking changes.
  - Added `SecsGemOptions.Logger` (`Microsoft.Extensions.Logging.ILogger?` via `[LoggerMessage]`) and `services.AddSecsEquipment(...)` (`SecsEquipmentHostedService`), demonstrated in `samples/QuickStart --host`.
- **SEMI E5 Stream 9 Completion (`S9F9` & `S9F13`)**:
  - Added `S9F9` on T3 timeout with 10-byte `SHEAD` (`SendS9F9OnT3Timeout`, default `true`) and `S9F13` on `S7F1→S7F3` / `S2F39→S2F33` / `S6F5→S6F11` conversation timeout (`ConversationTimeout`, default 45 s) with automatic grant release; upgraded `GEM能力声明.md` Error Messages to **实现**.
- **PLC Handbook Chapter & Visuals**:
  - Added section 8.17 ("对接现场 PLC：西门子 S7 / 倍福 TwinCAT ADS") to `docs/开发手册.md` and rendered the 6th Xianyu showcase image `06-PLC桥接-西门子S7与倍福ADS.png`.

## [1.0.0] - 2026-11-28

### Added
- **Multi-Target Core Libraries (`net8.0;net10.0`)**:
  - `Secs.Gem`: HSMS-SS session wrapper (`SecsSession`) built on `Secs4Net [3.1.0]`, single-session protection, configurable LinkTest & T3–T8 timeouts, centralized reflection guard (`Secs4NetInternals`) with automatic public-API fallback and `TraceLogger` warning.
  - `Secs.Gem` SEMI E30 state models: 5-state `ControlState` (`EquipmentOffline`, `OnlineLocal`, `OnlineRemote`, `HostOffline`, `AttemptOnline` + `RequestOnlineAsync`), `CommunicationSubState` (`Disabled`, `WaitCra`, `WaitDelay`, `Communicating` + `EstablishCommunicationsDelay`), optional automatic `S6F11` control-state transition events (`ControlStateOfflineCeid/LocalCeid/RemoteCeid`), and strict Offline/Local remote command gating (`RemoteCommandRejected`).
  - `Secs.Gem` protocol coverage: `S1F1/F3/F11/F13/F15/F17/F21/F23`, `S2F13/F15/F17/F21/F23/F25/F29/F31/F33/F35/F37/F39/F41/F43/F45/F47/F49`, `S5F1/F3/F5/F7/F9/F13`, `S6F1/F3/F5/F11/F13/F15/F17/F19/F21/F23`, `S7F1/F3/F5/F17/F19/F23/F25/F27`, `S9F1/F3/F5/F7/F11`, `S10F1/F3/F5/F9`.
  - Pluggable spool storage (`ISpoolStore`): default `MemorySpoolStore` plus persistent `FileSpoolStore` (JSON Lines append + `fsync`, restart recovery, automatic truncation by `SpoolCapacity`) injectable via `SecsGemOptions.SpoolStore`.
  - `Secs.Gem300`: protocol handlers and job execution hooks for `S3F17`, `S16F11/F15`, `S14F1/F9/F27`, plus `MoveWafer`/`ProcessWafer` delegates and disconnect cleanup.
  - `Secs.Equipment`: unified equipment-side facade (`SecsEquipment`), CSV + code hybrid dictionary with hot-reload preserving host report links, rolling daily SML file logging (`SecsFileLog`), and custom `IRecipeStore` (file, extension, folder ZIP, custom storage).
- **Samples & Local Verification Tools (`.NET 10`)**:
  - `samples/EquipmentDemo`: WinForms equipment simulator split cleanly by module (`MainForm.Connection.cs`, `MainForm.Variables.cs`, `MainForm.Events.cs`, `MainForm.Recipe.cs`, `MainForm.RemoteCommand.cs`, `MainForm.Gem300.cs`, `MainForm.Shell.cs`), plus `PlcGemBridge.cs` (Siemens S7 DB100/DB101 & Beckhoff TwinCAT ADS struct bridge templates with optional in-memory simulation toggle) and `--headless` / `--minimized` startup options.
  - `samples/HostSimulator`: WinForms active host tester with independent HSMS / GEM Comm / Control State lamps, one-click 8-step acceptance loop, and manual `S2F25` / `S2F21` / `S2F41` controls.
  - `samples/QuickStart`: minimal three-layer machine integration template (`SampleMachineAdapter` + `config/ModelA/`).
  - `tools/interop/`: independent third-party Python `secsgem` host interoperability verifier (`host_interop.py` + `run-interop.ps1`), verified 14/14 PASS against `secsgem 0.3.0`.
- **Automated Tests & Documentation**:
  - 76 automated loopback unit tests (`Secs.Gem.Tests` 68 + `Secs.Gem300.Tests` 8), including automated doc-consistency checks (`Readme_sf_table_is_fully_covered`, `Gem_capability_statement_implemented_items_are_backed_by_sf_matrix`), `Secs4Net_internals_are_resolvable`, E30 state model & auto `S6F11` transition tests, and `FileSpoolStore` restart-persistence test.
  - Complete Chinese documentation suite (`README.md`, `DEPENDENCIES.md`, `docs/开发手册.md`, `docs/演示与验收手册.md`, `docs/INTEGRATION.md`, `docs/SF覆盖矩阵.md`, `docs/GEM能力声明.md`).
  - Traceable commercial licensing (`LICENSE.zh-CN.txt`, `LICENSE.txt`, per-buyer `LicenseId` injection via `pack-release.ps1`, SHA256 checksums, and release ledger).
