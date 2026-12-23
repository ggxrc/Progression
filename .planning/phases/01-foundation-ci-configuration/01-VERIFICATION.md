---
phase: 01-foundation-ci-configuration
verified: 2026-12-23T23:26:22Z
status: human_needed
score: 12/14 must-haves verified
covered_files:
  - ".github/workflows/build.yml"
  - ".planning/phases/01-foundation-ci-configuration/01-01-PLAN.md"
  - ".planning/phases/01-foundation-ci-configuration/01-01-SUMMARY.md"
  - ".planning/phases/01-foundation-ci-configuration/01-02-PLAN.md"
  - ".planning/phases/01-foundation-ci-configuration/01-02-SUMMARY.md"
  - ".planning/phases/01-foundation-ci-configuration/01-03-PLAN.md"
  - ".planning/phases/01-foundation-ci-configuration/01-03-SUMMARY.md"
  - "Common/Commands/ProgCommand.cs"
  - "Common/Configs/ClientConfig.cs"
  - "Common/Configs/DifficultyPreset.cs"
  - "Common/Configs/ServerConfig.cs"
  - "Localization/en-US_Mods.Progression.hjson"
  - "Localization/pt-BR_Mods.Progression.hjson"
  - "Progression.cs"
  - "Progression.csproj"
  - "README.md"
  - "build.txt"
  - "description.txt"
  - "description_workshop.txt"
  - "scripts/check_localization.py"
covered_digest: "v4:sha256:dad4f24ad2edbf750ea494a9d3d146ba3a290fc93097bfaffdfe491b2f82ce8a"
behavior_unverified: 1
overrides_applied: 0
deferred:
  - truth: "Blacklist entries compare using exact ordinal ModName/InternalName matching (01-02 truth; the lists exist and default to empty, no code compares them yet)"
    addressed_in: "Phase 2 (items, mods) and Phase 3 (NPCs)"
    evidence: "Phase 2 success criterion 2 'blacklists/overrides' (ENG-07); Phase 3 success criterion 2 'safely skipping ... blacklisted NPCs'"
  - truth: "ServerConfig holds item/mod override fields (FND-03 names a Compatibility/Blacklists/Overrides section; only the three blacklists exist)"
    addressed_in: "Phase 2"
    evidence: "Phase 2 success criterion 2 'blacklists/overrides'; ENG-07 'config-driven item/mod blacklists and overrides'"
behavior_unverified_items:
  - truth: "The GitHub Actions workflow validates localization, builds Progression.tmod on windows-latest and uploads it (roadmap success criterion 2)"
    test: "Push (when the author approves) or open a pull request, and let .github/workflows/build.yml run"
    expected: "Run is green and the Progression-tmod artifact contains Progression.tmod"
    why_human: "The workflow has never run; origin/main is still at 88f57f0. Only a GitHub runner can prove the download, runner environment, collect and upload steps"
human_verification:
  - test: "Run the workflow on GitHub (after an approved push or a pull request), then pin TML_TAG to the tag it prints. If possible, trigger two runs at once"
    expected: "Green run, Progression-tmod artifact present, parallel runs do not interfere, no tracked file changes"
    why_human: "Only CI can prove success criterion 2, FND-02 and the 01-01 backstop truth about parallel runs"
  - test: "In the graphical client, open Server Settings in en-US and pt-BR. Select Hardcore and save, then edit one preset value and save. Also select a preset and edit a value before the same save"
    expected: "Headers, labels and tooltips are localized; Hardcore values appear after saving; a manual edit shows Custom. For the combined case the preset wins and the edit is discarded; decide whether that is acceptable"
    why_human: "The config screen was never opened; the load/save path was driven in-process, not through the UI"
  - test: "Multiplayer with Host & Play and a second player: the guest tries to save Server Settings and runs /prog preset; the host saves a preset and runs /prog preset"
    expected: "Guest is refused with the localized message in the guest's language; host is accepted; the guest's config receives the applied preset"
    why_human: "No real client has connected; host detection and the refusal were exercised with fake sockets only"
  - test: "In the graphical client, open Client Settings, change several values, save and restart"
    expected: "Four localized sections, values persist"
    why_human: "Only the file round trip was exercised"
  - test: "In singleplayer chat run /prog help, /prog status and /prog preset casual with Debug Mode off then on, once without and once with Terraria Overhaul enabled"
    expected: "Localized, colored [Progression] replies; status fields are filled in; Overhaul shows detected with its version when enabled"
    why_human: "Chat rendering and the 'detected' path were never run"
---

# Phase 1: Foundation, CI & Configuration Verification Report

**Phase Goal:** Establish a clean, CI-verifiable tModLoader 1.4.4 (`.NET 8.0`) repository with retired legacy code/docs, consolidated `ModConfig` controls and presets, fresh bilingual localization (`EXP`), optional Terraria Overhaul metadata/detection, and the modular `/prog` command hub.
**Verified:** 2026-12-23T23:26:22Z, at commit d8194cc
**Status:** human_needed
**Re-verification:** No (initial verification)

## MVP mode discrepancy

ROADMAP.md marks phase 1 `Mode: mvp`, but its goal is not a user story (`user-story.validate` returns `valid: false`). The verifier's MVP rule says not to verify such a phase under MVP framing until the goal is reformatted. The caller asked for a goal verification, so this report uses the standard goal-backward method and has **no User Flow Coverage section**. To get MVP framing, run `/gsd-mvp-phase 1` (or remove the mode) and verify again.

## Goal Achievement

No code gap was found. What remains needs a GitHub run or the graphical client.

### Observable Truths

| # | Truth (source) | Status | Evidence |
|---|---|---|---|
| 1 | Single clean project; legacy code and docs retired (SC1) | VERIFIED | 55 old `Common/` files, second csproj, `tmodproject.json`, instruction files and `docs/` absent; no `.disabled` files; `build.txt` has `0.2.0`, `sortAfter = TerrariaOverhaul`, `buildIgnore` |
| 2 | CI workflow validates, builds and uploads the mod (SC2) | PRESENT_BEHAVIOR_UNVERIFIED | Triggers, steps and order present; never run |
| 3 | One server config, presets, auto-Custom, host-only changes (SC3) | VERIFIED | 7 headers, 31 fields, no V2 fields; in-process harness (below). Config screen not viewed |
| 4 | Client config toggles juice, Overhaul, HUD and performance (SC4) | VERIFIED | 4 headers, 17 fields, all non-default values survive save/load. Config screen not viewed |
| 5 | Bilingual localization, updated docs, `/prog` with gating (SC5) | VERIFIED | 136 keys in parity; every config field has Label and Tooltip in both files; docs rewritten; command branches exercised |
| 6 | Terraria Overhaul detected at runtime, no compile-time reference (01-01) | VERIFIED | `Progression.cs` uses `TryGetMod`; csproj references no Overhaul DLL. The "detected" path was not run |
| 7 | Icons, sln, launchSettings, git files and GEMINI.md intact (01-01) | VERIFIED | No diff for these paths since 88f57f0 |
| 8 | Validator rejects bad HJSON, duplicates, `Mods:` wrapper, parity gaps, `XP` (01-01) | VERIFIED | `--self-test`: 1 valid pair, 12 rejected fixtures |
| 9 | Parallel CI runs are isolated and leave tracked files alone (01-01, backstop) | UNCERTAIN (insufficient_spec) | Workflow writes only to runner-local paths, but no run exists |
| 10 | `AcceptClientChanges` bounds-checks the slot, refuses non-hosts with the localized key (01-02) | VERIFIED | Harness: slots -1, 255, 9999 and a non-loopback client refused; loopback accepted |
| 11 | Preset applies all governed fields; manual edit flips to Custom; load never overwrites Custom (01-02) | VERIFIED | Harness: all 19 governed fields from each of 3 presets; main-menu and in-world saves; reload |
| 12 | Non-governed edits keep the preset; hooks idempotent (01-02, backstop) | VERIFIED | Harness: every non-governed field, repeated `OnChanged`/`OnLoaded` (observed directly) |
| 13 | `EXP` naming, no `Signature*`, no `TagCompound` writes (01-02) | VERIFIED | Searches over code, localization and docs |
| 14 | `/prog` routing, DebugMode plus host/console gate, localized prefixed replies (01-03) | VERIFIED | Harness: remote player, bad slot, host, console, singleplayer; `help`/`status` open; future subcommands rejected as unknown |

**Score:** 12/14 truths verified (1 present but behavior-unverified, 1 uncertain). Deferred items are not counted.

### Deferred Items

| # | Item | Addressed In | Evidence |
|---|---|---|---|
| 1 | Ordinal blacklist matching (only the data and a comment exist) | Phases 2 and 3 | ENG-07; Phase 3 criterion 2 |
| 2 | Override fields in `ServerConfig` | Phase 2 | ENG-07 "blacklists and overrides" |

### Prohibitions

The plans give these no verification tier; all were checked against direct evidence.

| Prohibition | Result | Evidence |
|---|---|---|
| Do not pack `.github`, `.planning`, `scripts`, local env files | Holds | Listed the built `.tmod` contents |
| No compile-time Terraria Overhaul dependency | Holds | csproj |
| No V2 config fields | Holds | Both config classes |
| Do not overwrite saved Custom values on load | Holds | Harness |
| No legacy command aliases | Holds | One `ModCommand`; search |
| No standalone `XP` or Runes in player-facing text or docs | Holds | Search |

### Required Artifacts

`verify.artifacts` passed 14/14 (5 + 3 + 6). All are substantive; code artifacts compile into the mod.

### Key Link Verification

`verify.key-links` reported 8 of 9 links unverified because it looks for the target file path inside the source. Each was checked by hand.

| Link | Status | Note |
|---|---|---|
| Workflow to localization script | WIRED | Runs before the tModLoader download |
| Workflow to mod build | WIRED | `-build` compiles the staged folder; it does not read `Progression.csproj` |
| `Progression.cs` to `build.txt` (`TerrariaOverhaul`) | WIRED | Same mod name in both |
| `ServerConfig` to `DifficultyPreset` | WIRED | Harness |
| `ServerConfig` to HJSON (`Errors.NotHost`, headers) | WIRED | Keys present in both languages |
| `ProgCommand` to `ServerConfig` (`ApplyPreset`, `SaveChanges`) | WIRED | Saved file re-read in harness |
| `ProgCommand` to `TryGetTerrariaOverhaulVersion` | WIRED | Called by `status` |
| `ProgCommand` to HJSON keys | WIRED | All keys present |
| Script to HJSON files | WIRED | Script run |

Data-flow trace: the only rendered values are `/prog status` fields (mod version, preset, net mode, Overhaul version), all read from live sources. No gameplay code reads the settings yet, which is the planned scope.

### Behavioral Spot-Checks

| Behavior | Command | Result | Status |
|---|---|---|---|
| Local build | `dotnet build Progression.csproj` | 0 errors, 0 warnings | PASS |
| CI-equivalent build of a `git archive` copy | `dotnet tModLoader.dll -server -build` | 0 errors, 0 warnings, package written | PASS |
| Build failure fails the step | same, with an injected syntax error | exit 1, no `.tmod` | PASS |
| Workflow PowerShell | parsed all 4 blocks; ran the stage block on a clone, then built the staged folder | 0 parse errors; build succeeded | PASS |
| Release asset exists | GitHub releases API | `v2026.10.3.1` has `tModLoader.zip` | PASS |
| Localization | `check_localization.py` and `--self-test` | exit 0, 136 keys | PASS |
| Config and command behavior | throwaway harness against tModLoader and the built assembly | 308 checks, 0 failures | PASS |

The harness is not committed, so no repository test protects truths 10 to 14. It calls `ConfigManager` load/save and `ModConfig.SaveChanges` through reflection, with fake sockets and a fake command caller. The dedicated-server runs reported in the 01-03 summary were not repeated. Builds used redirected save folders; no tracked file changed.

### Probe Execution

None declared and no `scripts/*/tests/probe-*.sh`.

### Requirements Coverage

All seven IDs are claimed by a plan; none is orphaned.

| Requirement | Plan | Status | Evidence and limits |
|---|---|---|---|
| FND-01 | 01-01 | SATISFIED | Truths 1, 6, 7; both local builds |
| FND-02 | 01-01 | NEEDS HUMAN | Workflow present and locally rehearsed in part; never run on GitHub |
| FND-03 | 01-02 | SATISFIED | Truths 3, 10. Override fields deferred; real client refusal untested |
| FND-04 | 01-02 | SATISFIED | Truths 11, 12. UI untested |
| FND-05 | 01-02 | SATISFIED | Truth 4. "Subtle feedback" has no field of its own; read here as the screen shake slider |
| FND-06 | 01-03 | SATISFIED | Truth 5; in-game layout not viewed |
| FND-07 | 01-03 | SATISFIED | Truth 14; chat use not viewed |

REQUIREMENTS.md still shows all seven as Pending.

### Accepted Deviations

- `server.SaveChanges()` is used instead of the internal `ConfigManager.Save`.
- `[JsonIgnore]` is omitted on three private fields, so the 01-02 Task 2 grep for it fails. The harness confirms presets behave correctly without it.

Neither affects a must-have truth, so no override entry is needed.

### Anti-Patterns and Observations

No `TBD`, `FIXME`, `XXX`, `TODO`, stubs or empty handlers in the phase files. No blockers.

| File | Observation | Severity |
|---|---|---|
| `Common/Configs/ServerConfig.cs` (`OnChanged`) | Selecting a preset and editing a governed field before the same save discards the edit | Warning |
| `Common/Configs/ServerConfig.cs` | Hand-edited JSON is not reconciled on load: editing only `Preset` does not apply that profile, and editing only a governed value keeps the old preset name instead of `Custom`. `[Range]` does not clamp loaded values, so Phase 2 consumers should | Warning |
| `Common/Configs/ServerConfig.cs` | Later phases will need more fields (per-event multipliers, anti-farm thresholds, more stat caps) despite D-07 "all V1 fields in Phase 1" | Info |
| `Common/Configs/ServerConfig.cs` | The host check trusts loopback addresses, so a player arriving through a local TCP tunnel would likely count as host | Info |
| `build.txt` | `Properties/launchSettings.json` is packed into the `.tmod` | Info |
| `Progression.csproj` | CI never restores `tModLoader.CodeAssist` | Info |
| `.github/workflows/build.yml` | `pull_request` is limited to `main`, as planned; `TML_TAG` is unpinned until the first green run | Info |
| Localization and tooltips | Settings describe features that arrive in Phases 2 to 5; the mod pages say so | Info |

A separate code review, `01-REVIEW.md`, appeared while this verification was running (0 critical, 7 warnings). Its WR-01 to WR-03 match the preset and range rows above. WR-04 (a failed save in `/prog preset` shows as a usage error) and WR-05 (repeated spaces break `/prog` arguments) were not reproduced here; neither changes a truth above, but both are worth triaging.

### Human Verification Required

1. **CI run.** Push (on the author's approval) or open a pull request. Expect a green run with the `Progression-tmod` artifact; pin `TML_TAG`.
2. **Server config screen**, both languages: presets apply on Save and manual edits show Custom. Decide whether discarding an edit made together with a preset choice is acceptable.
3. **Multiplayer** with a second player: guest refused, host accepted, guest receives the preset.
4. **Client config screen:** localized sections and persistence.
5. **`/prog` from chat** in singleplayer, with and without Terraria Overhaul.

### Gaps Summary

No implementation gaps. The phase cannot be marked passed: the "CI-verifiable" part of the goal is unproven until the workflow runs, and nothing has been seen in the graphical client.

---

_Verified: 2026-12-23T23:26:22Z_
_Verifier: Claude (gsd-verifier)_
