---
phase: 01-foundation-ci-configuration
plan: 01
subsystem: infra
tags: [tmodloader, net8, github-actions, hjson, localization]

requires: []
provides:
  - "Single-project Progression scaffold (root Mod class, net8.0 csproj, build.txt 0.2.0) with legacy code and docs removed"
  - "Runtime-only Terraria Overhaul detection helpers on Progression.Progression"
  - "scripts/check_localization.py: stdlib HJSON syntax, duplicate-key, Mods-wrapper, parity and EXP validator"
  - ".github/workflows/build.yml: headless windows-latest build of Progression.tmod (not yet run)"
affects: [01-02, 01-03, all later phases]

actuals:
  tokens: 4266
  tasks: 3
  commits: 3
plan_head_before: 88f57f0273c56c6ffbfc89b3921aa8d995431dcc
plan_head_after: c6cec7335d7a1d63ba374f88efb8478d031589e6

tech-stack:
  added: ["tModLoader.CodeAssist 0.1.5 (declared, analyzer only)", "GitHub Actions"]
  patterns:
    - "Optional companion mods are detected with ModLoader.TryGetMod, never referenced at compile time"
    - "Localization is validated before any C# build step"

key-files:
  created:
    - Progression.cs
    - scripts/check_localization.py
    - .github/workflows/build.yml
  modified:
    - Progression.csproj
    - build.txt

key-decisions:
  - "CI builds with `tModLoader.dll -server -build`, matching the invocation in tModLoader's tMLMod.targets"
  - "TML_TAG is left empty as planned; the latest stable release on 2026-12-23 is v2026.10.3.1"
  - "The validator also rejects dotted/nested key collisions and arrays, and treats $parentVal as the parent key"

patterns-established:
  - "Validator failures name the file and line; --self-test covers each rejection path"

requirements-completed: [FND-01, FND-02]

coverage:
  - id: D1
    description: "Legacy code and docs retired; root scaffold, csproj and build.txt in place"
    requirement: "FND-01"
    verification:
      - kind: other
        ref: "01-01-PLAN.md Task 1 <automated> file and grep checks"
        status: pass
    human_judgment: false
  - id: D2
    description: "The new scaffold compiles and packages into Progression.tmod"
    requirement: "FND-01"
    verification: []
    human_judgment: true
    rationale: "No build was run in the worktree; the orchestrator builds in the main checkout after merge"
  - id: D3
    description: "Localization validator accepts a valid pair and rejects invalid fixtures"
    requirement: "FND-02"
    verification:
      - kind: unit
        ref: "python3 scripts/check_localization.py --self-test"
        status: pass
    human_judgment: false
  - id: D4
    description: "GitHub Actions workflow builds and uploads Progression.tmod"
    requirement: "FND-02"
    verification: []
    human_judgment: true
    rationale: "Only string-presence, step-order and PowerShell syntax checks ran; the workflow has never run on GitHub"

duration: 5min
completed: 2026-12-23
status: complete
---

# Phase 1 Plan 01: Walking Skeleton Summary

**Legacy `Common/` retired and replaced by a single Progression mod scaffold, a stdlib localization gate and a headless tModLoader CI workflow; C# compilation and the CI run are still unverified.**

## Performance

- **Duration:** about 5 min
- **Started:** 2026-12-23T22:49:29Z
- **Completed:** 2026-12-23T22:54:00Z
- **Tasks:** 3
- **Files:** 3 created, 2 modified, 61 deleted

## Accomplishments

- Removed the 55 files in `Common/`, the duplicate project file, `tmodproject.json`, two instruction files and two docs.
- Added `Progression.cs` with `TerrariaOverhaulModName`, `IsTerrariaOverhaulLoaded` and `TryGetTerrariaOverhaulVersion`.
- Added the localization validator; its self-test passes (1 valid pair, 12 rejected fixtures).
- Added the CI workflow with `contents: read` and the localization gate ahead of the tModLoader download.

## Task Commits

1. **Task 1: Retire legacy clutter and wire clean root scaffold** - `c94a385` (feat)
2. **Task 2: HJSON parity and EXP validator** - `d4e6aeb` (feat)
3. **Task 3: Headless CI workflow** - `c6cec73` (feat)

The tracer gate after Task 1 passed: its automated check was re-run before Task 2.

## Decisions Made

See `key-decisions` above. `actuals.tokens` is chars/4 over the five created or modified files and excludes deletions.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] tModLoader.zip would have been packed into the mod**
- **Found during:** Task 3
- **Issue:** The research sketch downloads `tModLoader.zip` into the repository root, which `robocopy` then stages into the mod folder; `buildIgnore` does not exclude it.
- **Fix:** Download to `$env:RUNNER_TEMP`.
- **Committed in:** `c6cec73`

**2. [Rule 3 - Blocking] Added `-server` to the headless build command**
- **Found during:** Task 3
- **Issue:** The plan gives `tModLoader.dll -build`; the installed `tMLMod.targets` invokes `-server -build`.
- **Fix:** Used the `-server -build` form. The form without `-server` was not tried.
- **Committed in:** `c6cec73`

**3. [Rule 2 - Robustness] Small CI hardening**
- **Found during:** Task 3
- **Fix:** Authenticated the release API call with the read-only `github.token`, added `timeout-minutes: 20` and `if-no-files-found: error`, and added `exit 0` after `robocopy` because staging is its own step.
- **Committed in:** `c6cec73`

**Total deviations:** 3 auto-fixed (one each of Rules 1, 2, 3). No added scope.

## Issues Encountered

- **The CI localization gate fails on the current HJSON files.** Both legacy files parse, but there are 169 keys present in en-US and missing in pt-BR. Plan 01-03 is meant to rewrite them; a push before then gives a red run.
- **No build was run.** Per the dispatch instructions, the orchestrator runs `dotnet build` in the main checkout after merge.
- **That local build does not exercise the CI path.** `dotnet build` passes the MSBuild-compiled assembly to tModLoader with `-eac`; CI passes no `-eac`, so tModLoader compiles the sources itself.
- **CI never restores NuGet packages.** The threat model (T-01-SC) expects CI to verify the `tModLoader.CodeAssist` restore, but `tModLoader.dll -build` does not do that. The package and version were confirmed on nuget.org (author JavidPack, tModLoader repository).
- **The CodeAssist package may be redundant.** The installed `tMLMod.targets` already adds a bundled `tModCodeAssist` 1.0.0 analyzer. Kept as the plan specifies.

## Known Stubs

None.

## User Setup Required

None.

## Next Phase Readiness

- Plan 01-02 can add configs under `Common/Configs/` in the `Progression.*` namespace.
- `README.md` still mentions `Common/` and `docs/` as legacy files being replaced; the docs rewrite is not part of this plan.
- After the first green CI run, pin `TML_TAG` to the tag it prints.
- `STATE.md`, `ROADMAP.md` and `REQUIREMENTS.md` were not modified; FND-02 is unproven until a CI run passes.

## Self-Check: PASSED

All five created or modified files exist, and commits `c94a385`, `d4e6aeb` and `c6cec73` are on the branch.

---
*Phase: 01-foundation-ci-configuration*
*Completed: 2026-12-23*
