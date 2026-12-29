# Delivery — Desert Control Room (14848), R4

## Contents
- `Original.md`: task and acceptance requirements.
- `Starter/ControlRoom`: editable starter Unity project.
- `Reference/ControlRoom`: complete editable reference project. Unity 2022.3.62f3, Windows x64, Mono/D3D11.
- The original Windows player was built and verified from the reference project. The public source package excludes the prebuilt binary because compiler metadata contains a machine-local source path; rebuild via Unity menu **Relay > Build Windows**. The original checked binary is preserved privately, and `Native/PlayerFiles.json` records its hashes.
- `Verify/run.ps1` and `Verify/Check.cs`: compile and exercise the starter/reference and independent rule checks. Supply `-Data` pointing to your installed Unity Editor/Data directory if needed.
- `Native/20261230-051314-play/`: six unmodified 1280×720 native player screenshots and structured replay receipt.
- `Native/20261230-051249-build/report.json` and `Native/20261230-051322-starter/report.json`: actual build and starter import, respectively.
- `Native/buffer-checks.log`: 37-check regression result. `Native/Review.json`, `Audit.json`, `PlayerFiles.json` provide machine results and file hashes.
- `Rights.md`: provenance and rights boundaries. The Unity runtime and standard libraries remain subject to their respective licenses; no claim of ownership over them.

## Play and verify
Open Reference/ControlRoom in Unity 2022.3.62f3, open the Relay scene, and press Play or use Relay > Build Windows to create and launch the Windows player. Enter starts; A/D moves; S ducks high attacks; W jumps low attacks; J strikes; K dashes; P pauses; R resets. Clear three guards before pressure reaches 100% or the 90-second timer expires.

Run `powershell -ExecutionPolicy Bypass -File Verify/run.ps1 -Data "<Unity Editor Data directory>"` after installing an appropriately licensed Unity editor and .NET SDK. No network service or paid asset is required by the project. Use original starter project for alternate implementations. The runner writes generated local evidence; the checked native evidence is preserved separately under Native.

## Actual verification
On Windows Unity 2022.3.62f3, build 24.37s, player replay 7.39s, starter import 11.76s, all exit 0. The native automated replay completed three guards, 755 logical steps, 21 hits, health 100, pressure 0. Pause, replay reset, pressure failure and timeout failure were exercised. All six screenshots are distinct and unmodified. 37 regression checks passed. Physical input latency and buyer acceptance are not asserted by these automated receipts.

## Visual evidence
![menu](Native/20261230-051314-play/menu.png)

![pause](Native/20261230-051314-play/pause.png)

![guard-1](Native/20261230-051314-play/guard-1.png)

![guard-2](Native/20261230-051314-play/guard-2.png)

![guard-3](Native/20261230-051314-play/guard-3.png)

![results](Native/20261230-051314-play/results.png)

