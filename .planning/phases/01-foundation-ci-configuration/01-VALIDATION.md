---
phase: "01"
slug: "foundation-ci-configuration"
status: draft
nyquist_compliant: false
wave_0_complete: false
created: "2026-12-23"
---

# Phase 01 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.
> Reflecting `ENVIRONMENT.md`: **ZERO** local `dotnet` commands are allowed in this Android Termux/`proot` environment. All local automated checks use `python3` / `git` / shell assertions (<5s). Full C# compilation & `.tmod` packaging run via GitHub Actions CI (`.github/workflows/build.yml` on `windows-latest`, `.NET 8.0`).

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Local Static Verification** | `python3` 3.13.5 stdlib (`scripts/check_localization.py` + shell/grep assertions) |
| **CI Build Verification** | GitHub Actions `.github/workflows/build.yml` (`windows-latest`, `.NET 8.0`, `tModLoader.dll -build`) |
| **Config file** | `scripts/check_localization.py` (created in Phase 1) |
| **Quick run command** | `python3 scripts/check_localization.py` |
| **Full local gate** | `python3 scripts/check_localization.py && test ! -e SignatureEquipmentDeluxe.csproj && test ! -e tmodproject.json && test ! -d docs` |
| **Estimated runtime** | ~1 second (local static gate) |

---

## Sampling Rate

- **After every task commit:** Relevant static grep / `python3 scripts/check_localization.py` (<1s)
- **After every plan wave:** Full local gate (<5s)
- **Before `/gsd-verify-work`:** Full local gate green + CI workflow validated statically (actual `.tmod` build verified on GitHub Actions after push)
- **Max feedback latency:** 5 seconds (local)

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 01-01-01 | 01 | 1 | FND-01 | — | Single clean project; legacy `Common/`, `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `.disabled`, `docs/` retired; `build.txt` at `0.2.0` + `sortAfter = TerrariaOverhaul` | static | `test -f Progression.cs && test -f Progression.csproj && test ! -f SignatureEquipmentDeluxe.csproj && test ! -f tmodproject.json && test ! -d docs && grep -q '^version = 0.2.0$' build.txt && grep -q '^sortAfter = TerrariaOverhaul$' build.txt` | ❌ W0 | ⬜ pending |
| 01-02-01 | 02 | 1 | FND-02 | T-01-03 | Least-privilege CI (`permissions: contents: read`), HJSON parity gate before tModLoader download, headless `.NET 8.0` `.tmod` build & upload | static + CI | `python3 -c "import pathlib; s=pathlib.Path('.github/workflows/build.yml').read_text(); assert all(k in s for k in ['push:', 'pull_request:', 'workflow_dispatch:', 'windows-latest', '8.0.x', 'check_localization.py', 'tModLoader.dll', 'upload-artifact@v4'])"` | ❌ W0 | ⬜ pending |
| 01-03-01 | 03 | 2 | FND-03 | T-01-01 | `ServerConfig` uses `ConfigScope.ServerSide`, `ref NetworkText message`, bounds-checked `DoesPlayerSlotCountAsAHost`, zero V2 fields | static + CI | `grep -q 'ConfigScope.ServerSide' Common/Configs/ServerConfig.cs && grep -q 'ref NetworkText' Common/Configs/ServerConfig.cs && grep -q 'DoesPlayerSlotCountAsAHost' Common/Configs/ServerConfig.cs` | ❌ W0 | ⬜ pending |
| 01-03-02 | 03 | 2 | FND-04 | — | `DifficultyPreset` enum (`Balanced`, `Casual`, `Hardcore`, `Custom`); `OnLoaded`/`OnChanged` snapshot guard prevents recursion and load overwrite | static + CI | `grep -q 'Custom' Common/Configs/DifficultyPreset.cs && grep -q '_applyingPreset' Common/Configs/ServerConfig.cs` | ❌ W0 | ⬜ pending |
| 01-03-03 | 03 | 2 | FND-05 | — | `ClientConfig` uses `ConfigScope.ClientSide` with Tooltips/HUD, Visual/Juice, Overhaul coexistence, and Performance sections | static + CI | `grep -q 'ConfigScope.ClientSide' Common/Configs/ClientConfig.cs && grep -q 'EnableOverhaulCoexistence' Common/Configs/ClientConfig.cs` | ❌ W0 | ⬜ pending |
| 01-04-01 | 04 | 2 | FND-06 | — | `en-US` ↔ `pt-BR` HJSON valid, no duplicate keys, no outer `Mods:`, 100% key parity, `EXP` terminology; docs updated (no Runes) | static | `python3 scripts/check_localization.py && ! grep -Eiq '\brune(s)?\b|\bruna(s)?\b' description.txt description_workshop.txt README.md` | ❌ W0 | ⬜ pending |
| 01-05-01 | 05 | 3 | FND-07 | T-01-02 | `/prog` hub with `help`/`status`/`preset`, `CommandType.World \| CommandType.Console`, `DebugMode` + host/console gating, `TerrariaOverhaul` detection | static + CI | `grep -q 'Command => "prog"' Common/Commands/ProgCommand.cs && grep -q 'TryGetMod("TerrariaOverhaul"' Progression.cs && grep -q 'DebugMode' Common/Commands/ProgCommand.cs` | ❌ W0 | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*
*(Note: Task IDs and Threat Refs will be aligned verbatim with final `01-*-PLAN.md` files once planning completes.)*

---

## Wave 0 Requirements

- [ ] `scripts/check_localization.py` — stdlib HJSON validator, duplicate-key detector, parity diff, `Mods:` wrapper guard, and `\bXP\b` guard
- [ ] `.github/workflows/build.yml` — headless CI compile verification (`windows-latest`, `.NET 8.0`)

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Headless `.tmod` compilation & artifact upload | FND-01, FND-02 | No `.NET SDK` or tModLoader installed locally (`ENVIRONMENT.md`) | Push `main` (when user approves) or trigger `workflow_dispatch` on GitHub Actions; verify `Progression.tmod` artifact builds cleanly and pin `TML_TAG` |
| In-game `ServerConfig` preset apply & auto-`Custom` flip | FND-03, FND-04 | Requires running tModLoader 1.4.4 client | Open Mod Configuration → Server Settings; switch `Balanced`→`Hardcore`, verify governed fields update; tweak a field, verify `Preset` flips to `Custom` |
| MP non-host `AcceptClientChanges` refusal | FND-03 | Requires Host & Play or dedicated server + 2nd client | Join as non-host client, attempt saving `ServerConfig`, confirm refusal message appears localized |
| In-game `/prog help`, `/prog status`, `/prog preset` + console | FND-07 | Requires running tModLoader SP/MP/server | Run `/prog help`, `/prog status` (with/without Terraria Overhaul), `/prog preset casual` with `DebugMode` off/on and from server console |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify (zero local `dotnet` commands) or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 5s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
