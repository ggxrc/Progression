---
phase: 01-foundation-ci-configuration
plan: 03
subsystem: ui
tags: [tmodloader, modcommand, localization, hjson, multiplayer, docs]

requires:
  - phase: 01-foundation-ci-configuration (plan 01)
    provides: "Mod class with Terraria Overhaul detection and scripts/check_localization.py"
  - phase: 01-foundation-ci-configuration (plan 02)
    provides: "ServerConfig, ClientConfig, DifficultyPreset and ApplyPreset"
provides:
  - "/prog command hub (help, status, preset) with DebugMode plus host or console gating"
  - "en-US and pt-BR localization, 136 keys in parity"
  - "Mod descriptions and README for 0.2.0"
affects: [02, 03, 04, all later phases]

actuals:
  tokens: 7150
  tasks: 3
  commits: 3
plan_head_before: 3290b0f6c8bd15e8717e443934fedaedb77a29db
plan_head_after: ec7bea20badb2bec2f01962ca9a936843f4780c1

tech-stack:
  added: []
  patterns:
    - "New /prog subcommands go in the switch in ProgCommand.Action; anything that changes state calls CanMutate first"
    - "Localization is kept in the layout tModLoader writes back on load, so loading the mod does not rewrite the files"

key-files:
  created:
    - Common/Commands/ProgCommand.cs
  modified:
    - Localization/en-US_Mods.Progression.hjson
    - Localization/pt-BR_Mods.Progression.hjson
    - description.txt
    - description_workshop.txt
    - README.md

key-decisions:
  - "The dedicated server console takes 'prog ...' without the slash (tModLoader parsing), so the help header and README say so"
  - "Mod descriptions state that 0.2.0 has no EXP gain or leveling, instead of listing planned features as present"
  - "The credit to the inspiring mod stays as a Workshop link without its name"

patterns-established:
  - "All /prog output goes through Reply, which adds the localized [Progression] prefix"

requirements-completed: [FND-06, FND-07]

coverage:
  - id: D1
    description: "/prog help, status, unknown subcommand and preset refusal from the dedicated server console"
    requirement: "FND-07"
    verification:
      - kind: e2e
        ref: "Isolated dedicated server, tModLoader v2026.10.3.1, console commands in en-US and pt-BR"
        status: pass
    human_judgment: false
  - id: D2
    description: "/prog preset applies, saves and survives a server restart"
    requirement: "FND-07"
    verification:
      - kind: e2e
        ref: "Same server: Hardcore, Balanced and Casual written to Progression_ServerConfig.json; Casual reported after restart"
        status: pass
    human_judgment: false
  - id: D3
    description: "Non-host players are refused by /prog preset and by the server config; a localhost player is accepted and the config is broadcast"
    requirement: "FND-07"
    verification:
      - kind: integration
        ref: "Throwaway probe mod with a fake client socket on the live server; not committed"
        status: pass
    human_judgment: true
    rationale: "No real client connected, so receiving and applying the config on a client is unverified"
  - id: D4
    description: "/prog from in-game chat in singleplayer and Host & Play"
    requirement: "FND-07"
    verification: []
    human_judgment: true
    rationale: "Needs the graphical client"
  - id: D5
    description: "Complete en-US and pt-BR text for both configs, presets and /prog"
    requirement: "FND-06"
    verification:
      - kind: other
        ref: "python scripts/check_localization.py; mod load added no keys to the source HJSON"
        status: pass
    human_judgment: true
    rationale: "Wording and layout in the config UI were not viewed in-game"
  - id: D6
    description: "Descriptions and README rewritten for 0.2.0"
    requirement: "FND-06"
    verification:
      - kind: other
        ref: "Plan 01-03 Task 3 automated command"
        status: pass
    human_judgment: true
    rationale: "Public wording is the author's call"

duration: 14min
completed: 2026-12-23
status: complete
---

# Phase 1 Plan 03: Command Hub, Localization and Docs Summary

**A localized `/prog` command (help, status, preset) verified on a live dedicated server, fresh en-US and pt-BR text for every setting, and mod pages that say what 0.2.0 actually ships.**

## Performance

- **Duration:** about 14 min
- **Started:** 2026-12-23T23:06:14Z
- **Completed:** 2026-12-23T23:20:00Z
- **Tasks:** 3
- **Files:** 1 created, 5 rewritten

## Accomplishments

- `/prog help` and `status` are open to everyone. `preset` needs `DebugMode` and singleplayer, host or console.
- 136 localization keys in parity, including the host refusal message that plan 01-02 was waiting for.
- `description.txt`, `description_workshop.txt` and `README.md` rewritten.
- The staged build had 0 errors and 0 warnings.

## Task Commits

1. **Task 1: /prog command hub** - `750364e` (feat)
2. **Task 2: en-US and pt-BR localization** - `711565e` (feat)
3. **Task 3: Descriptions and README** - `ec7bea2` (docs)

## Decisions Made

- Replies use `Language.GetTextValue`, as planned, so in multiplayer they arrive in the server's language, not each player's.
- `HJSON` follows tModLoader's own rewrite (`Errors.NotHost` dotted, most strings unquoted).

## Server Behavior of SaveChanges

This settles the plan's flagged assumption and the open point from 01-02.

- On a dedicated server `Main.netMode` is 2 and `Main.gameMenu` is false when a command runs, so `SaveChanges()` writes the file and broadcasts.
- A fake client socket marked for broadcast received one packet per applied preset.
- Not covered: a real client receiving and applying that packet.

## Deviations from Plan

**1. [Rule 1 - Bug] The console does not accept a leading slash**
- **Found during:** Task 1, reading `CommandLoader.HandleCommand` and confirmed on the server (`/prog status` gives "Invalid command")
- **Fix:** The help header and README tell console users to type `prog` without the slash.
- **Committed in:** `711565e`, `ec7bea2`

**2. [Rule 2 - Accuracy] Mod pages state the current status**
- **Found during:** Task 3
- **Issue:** A roadmap alone would read as a list of working features; nothing reads the settings yet.
- **Fix:** Both descriptions and the README say there is no EXP gain or leveling in 0.2.0.
- **Committed in:** `ec7bea2`

**Total deviations:** 2. No added scope.

## Verification Notes

- The plan assumed no local .NET. Builds and server tests ran locally with tModLoader v2026.10.3.1.
- The server tests used a separate save folder in the session scratchpad. The staged builds wrote `Progression.tmod` to the user's `Documents/My Games/Terraria/tModLoader/Mods`.
- The GitHub Actions workflow has still not run.

## Known Stubs

No code reads the gameplay settings yet, although their tooltips describe the intended behavior. Phases 2 to 5 consume them.

## Still To Check In-Game

- `/prog` from chat in singleplayer and as a Host & Play host.
- A second player: refusal on saving the server config, and seeing a preset applied by the host.
- Config screen labels and tooltips in both languages.
- `status` with Terraria Overhaul installed (only the "not detected" path ran).

## User Setup Required

None.

## Next Phase Readiness

Phase 1 plans are all executed. `STATE.md`, `ROADMAP.md` and `REQUIREMENTS.md` were not modified.

---
*Phase: 01-foundation-ci-configuration*
*Completed: 2026-12-23*

## Self-Check: PASSED

The six plan files and this summary exist, and commits `750364e`, `711565e` and `ec7bea2` are on the branch.
