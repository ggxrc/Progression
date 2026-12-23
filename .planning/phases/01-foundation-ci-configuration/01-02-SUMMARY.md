---
phase: 01-foundation-ci-configuration
plan: 02
subsystem: config
tags: [tmodloader, modconfig, presets, newtonsoft, multiplayer]

requires:
  - phase: 01-foundation-ci-configuration (plan 01)
    provides: "Progression mod scaffold and net8.0 project"
provides:
  - "ServerConfig (ServerSide, 7 header sections, 31 fields, host-only AcceptClientChanges)"
  - "DifficultyPreset with ServerConfig.ApplyPreset and automatic flip to Custom"
  - "ClientConfig (ClientSide, 4 header sections, 17 fields)"
affects: [01-03, all later phases]

actuals:
  tokens: 2370
  tasks: 3
  commits: 4
plan_head_before: fea55d630675078f5d3d51a282b6610f421ccdb2
plan_head_after: d7c5e6f6df291ac22afd285356145f0a800bd578

tech-stack:
  added: []
  patterns:
    - "Every ModConfig value field carries [DefaultValue]; tModLoader omits defaults from JSON and repopulates them on load"
    - "ModConfig reference-type fields are copied in Clone()"
    - "State that must persist is reconciled in [OnSerializing], not only in OnChanged()"

key-files:
  created:
    - Common/Configs/DifficultyPreset.cs
    - Common/Configs/ServerConfig.cs
    - Common/Configs/ClientConfig.cs
  modified: []

key-decisions:
  - "Preset reconciliation also runs on serialization, and the baseline is refreshed on deserialization, because tModLoader writes config JSON before OnChanged and skips OnChanged for main-menu saves"
  - "No [JsonIgnore] on the private baseline fields: it adds 6 CS1701 warnings in tModLoader's compiler, and private fields are not saved anyway"
  - "Code outside the config UI persists a config with the public ModConfig.SaveChanges(); ConfigManager.Save is internal"

patterns-established:
  - "Preset profiles live in one place, ServerConfig.ApplyPreset, as Pick(balanced, casual, hardcore)"

requirements-completed: [FND-03, FND-04, FND-05]

coverage:
  - id: D1
    description: "ServerConfig V1 schema compiles and packages with no V2 fields"
    requirement: "FND-03"
    verification:
      - kind: other
        ref: "dotnet tModLoader.dll -server -build (staged copy): 0 errors, 0 warnings"
        status: pass
    human_judgment: false
  - id: D2
    description: "Host-only AcceptClientChanges refuses non-host multiplayer clients with a localized message"
    requirement: "FND-03"
    verification: []
    human_judgment: true
    rationale: "Compiled and reviewed only; needs a multiplayer session, and the message key arrives in plan 01-03"
  - id: D3
    description: "Presets apply, flip to Custom on manual edits, and survive menu saves, in-world saves, world re-entry and restarts"
    requirement: "FND-04"
    verification:
      - kind: integration
        ref: "Throwaway harness driving tModLoader v2026.10.3.1 Load/Save/Clone/SaveChanges: 24/24 checks"
        status: pass
    human_judgment: true
    rationale: "The harness is not committed and does not drive the in-game config UI"
  - id: D4
    description: "ClientConfig values round-trip and defaults repopulate"
    requirement: "FND-05"
    verification:
      - kind: integration
        ref: "Same harness: all 17 non-default values survive a restart; an empty file repopulates defaults"
        status: pass
    human_judgment: true
    rationale: "The harness is not committed; the config UI was not opened in-game"

duration: 8min
completed: 2026-12-23
status: complete
---

# Phase 1 Plan 02: Server and Client Configs Summary

**One server config with Casual, Balanced and Hardcore presets that survive tModLoader's save order, and one client config for HUD, juice, Terraria Overhaul and performance settings.**

## Performance

- **Duration:** about 8 min
- **Started:** 2026-12-23T22:56:12Z
- **Completed:** 2026-12-23T23:04:02Z
- **Tasks:** 3
- **Files:** 3 created

## Accomplishments

- `ServerConfig`: 7 header sections, 31 fields, zero V2 fields, host-only `AcceptClientChanges`.
- `DifficultyPreset`: `ApplyPreset` writes 19 governed fields; editing one of them flips the preset to `Custom`.
- `ClientConfig`: 4 header sections, 17 fields.
- Each C# task built with 0 errors and 0 warnings on tModLoader v2026.10.3.1.

## Task Commits

1. **Task 1: DifficultyPreset and ServerConfig schema** - `cb78359` (feat)
2. **Task 2: Preset apply and auto-Custom** - `6fd5b49` (feat)
3. **Task 3: ClientConfig** - `b6c8271` (feat)

Follow-up: `d7c5e6f` (docs) rewords one code comment.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] The planned OnLoaded/OnChanged design loses preset changes**
- **Found during:** Task 2, reading the IL of `ModConfig.SaveChanges` and `ConfigManager`
- **Issue:** `SaveChanges` writes the JSON before calling `OnChanged()`, and from the main menu does not call it at all. The file could hold `Preset=Casual` with Balanced values.
- **Fix:** `[OnSerializing]` runs `OnChanged()` on the object about to be written or sent; `[OnDeserialized]` refreshes the baseline. The constructor records an initial baseline.
- **Verification:** With the two callbacks removed, 8 of the then 22 harness checks failed; with them, all passed.
- **Committed in:** `6fd5b49`

**2. [Rule 2 - Missing Critical] Clone override for the blacklist lists**
- **Found during:** Task 1
- **Issue:** The default `Clone()` is shallow, so the config UI's copy would share the live lists. tModLoader's documentation requires an override for reference types.
- **Fix:** Copy the three lists.
- **Committed in:** `cb78359`

**3. [Dispatch instruction - warnings] `[JsonIgnore]` omitted**
- **Found during:** Task 2
- **Issue:** The attribute added 6 `CS1701` warnings in tModLoader's compiler; a pragma did not suppress them.
- **Fix:** Removed it. The fields are private: tModLoader's UI lists public members only, and the harness confirmed they are not serialized.
- **Effect on plan checks:** Task 2's `<automated>` command now exits non-zero, on its `grep -q '\[JsonIgnore\]'` clause only.
- **Committed in:** `6fd5b49`, `d7c5e6f`

**Total deviations:** 3 (1 bug, 1 missing critical, 1 warning fix). No added scope.

## Issues Encountered

- **Plan 01-03 specifies `ConfigManager.Save(server)`, which will not compile:** the method is `internal`. Use `server.SaveChanges()` after `server.ApplyPreset(preset)`. 01-03's `<automated>` grep for `ConfigManager.Save` needs the same change.
- `scripts/check_localization.py` still fails on the legacy HJSON, as recorded in 01-01. This plan did not touch localization.

## Limitations

- The config UI shows the applied preset or the flip to `Custom` after Save, not while editing.
- Choosing a preset and editing a governed field before the same save applies the preset and discards the edit.
- Hand-editing only `Preset` in the JSON file does not apply that profile.
- `[Range]` limits the UI sliders only. Loading does not clamp hand-edited values, so Phase 2 consumers should.
- The blacklists are data only. Ordinal matching is stated in a comment and has to be implemented by their consumers.

## Localization Keys for Plan 01-03

The headless build left both HJSON files unchanged, so it generated no keys. Under `Configs:` 01-03 needs:

- `ServerConfig.DisplayName`, `ServerConfig.Errors.NotHost`
- `ServerConfig.Headers.` `Presets`, `ExpProgression`, `EquipmentScaling`, `WorldEnemies`, `EventsStreaksAntiFarm`, `Compatibility`, `Debug`
- `ServerConfig.<field>.Label` and `.Tooltip` for all 31 public fields
- `ClientConfig.DisplayName`
- `ClientConfig.Headers.` `TooltipsHud`, `VisualJuice`, `TerrariaOverhaul`, `Performance`
- `ClientConfig.<field>.Label` and `.Tooltip` for all 17 public fields
- `DifficultyPreset.Tooltip`, and `.Label` and `.Tooltip` for `Balanced`, `Casual`, `Hardcore`, `Custom`

## Known Stubs

None. No code reads these settings yet; Phases 2 to 5 consume them.

## User Setup Required

None.

## Next Phase Readiness

- Plan 01-03 can read `ModContent.GetInstance<ServerConfig>()` and call `ApplyPreset` then `SaveChanges()`.
- From the IL, `SaveChanges()` on a server also broadcasts the config to clients. Not tested in multiplayer, including whether `Main.gameMenu` is false on a dedicated server at that point (when true, `SaveChanges` only writes the file).
- `STATE.md`, `ROADMAP.md` and `REQUIREMENTS.md` were not modified. FND-03's refusal message needs the 01-03 localization key.

---
*Phase: 01-foundation-ci-configuration*
*Completed: 2026-12-23*

## Self-Check: PASSED

The three config files and this summary exist, and commits `cb78359`, `6fd5b49`, `b6c8271` and `d7c5e6f` are on the branch.
