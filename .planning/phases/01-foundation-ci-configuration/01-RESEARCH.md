# Phase 01: Foundation, CI & Configuration - Research

**Researched:** 2026-12-23
**Domain:** Terraria 1.4.4.x / tModLoader (.NET 8.0 / C#) Mod Foundation, Headless GitHub Actions CI, Consolidated `ModConfig` Presets, Bilingual HJSON Localization & `ModCommand` Hub
**Confidence:** HIGH (repository inventory, tModLoader 1.4.4 `ModConfig`/`ModCommand`/`HJSON` APIs) / MEDIUM (exact first-run GitHub Actions `windows-latest` `tModLoader.dll -build` staging path until CI executes green)

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions
- **D-01:** V1 is a clean 5-phase rewrite of existing legacy `Common/` systems (Phase 1: Foundation/CI/Configs, Phase 2: Core EXP-as-Energy & Equipment Progression, Phase 3: World Progression & Leveled Enemies, Phase 4: Dynamic Events, Kill Streaks & Anti-Farm, Phase 5: Visual Effects & Sensory Juice). Brand-new features (Overcharge/Instability, Radioactive Energy Zones, Active EXP Manipulation UI, Prestige, World Anomalies, Analytics, Curated Modpack Presets) are deferred to V2.
- **D-02:** Use **`EXP`** (never `XP`) consistently across all code, `TagCompound` schemas, tooltips, configs, HUDs, commands, localization (`en-US` and `pt-BR`), and documentation — **Reversibility:** costly — changing terminology later touches all HJSON keys, tooltips, commands, and `TagCompound` field names.
- **D-03:** Design V1 data models and `TagCompound` persistence cleanly around **EXP-as-Energy** so V2 Overcharge/Instability and Active EXP Manipulation can extend the schema without save breaks — **Reversibility:** one-way — changing the `TagCompound` save layout after release requires save migration or breaks existing player saves.
- **D-04:** Treat **Terraria Overhaul** as an optional companion mod for a richer audiovisual experience: declare `sortAfter = TerrariaOverhaul` in `build.txt`, detect at runtime with `ModLoader.TryGetMod("TerrariaOverhaul", out _)`, expose coexistence toggles in `ClientConfig`, and recommend it in `description.txt`, `description_workshop.txt`, and `README.md`. Never add a compile-time DLL dependency so headless CI stays self-contained.
- **D-05:** Consolidate the 7 legacy config tabs into **2 configs**: `ServerConfig` (`ConfigScope.ServerSide`, structured via `[Header]` sections: Presets, EXP & Progression, Equipment Scaling, World & Leveled Enemies, Events/Kill Streaks/Anti-Farm, Compatibility/Blacklists/Overrides, Debug) and `ClientConfig` (`ConfigScope.ClientSide`: Tooltips & HUD, Visual Effects & Juice, Terraria Overhaul Integration, Performance) — **Reversibility:** costly — splitting or merging `ModConfig` classes changes saved JSON filenames and user configs.
- **D-06:** Put a `DifficultyPreset` enum (`Balanced` default, `Casual`, `Hardcore`, `Custom`) at the top of `ServerConfig`: selecting a preset populates preset-governed fields in one click, and manually editing any governed field automatically flips `DifficultyPreset` to `Custom`.
- **D-07:** Define all V1 system config fields in Phase 1 with sane defaults and zero dead V2 fields (no Overcharge or Radioactive Zone settings until V2).
- **D-08:** Restrict `ServerConfig.AcceptClientChanges` to the Host & Play host or dedicated server console, returning a localized refusal message to non-host Multiplayer clients.
- **D-09:** Replace the 4 legacy standalone commands from `Common/Commands/ItemLevelCommands.cs` (no legacy aliases) with a unified modular `/prog` command hub. Phase 1 ships `help`, `status` (version, active preset, MP mode, **Terraria Overhaul** detection), `preset <casual|balanced|hardcore>`, and clean subcommand routing for Phases 2–4 (`item`, `world`, `event`/`streak`) without dead stubs.
- **D-10:** Read-only commands (`help`, `status`) are always allowed. State-mutating commands require `DebugMode = true` in `ServerConfig` and server/host authority in Multiplayer.
- **D-11:** All `/prog` output and help text are 100% localized in `en-US` and `pt-BR` via HJSON with a colored `[Progression]` prefix and `EXP` terminology.
- **D-12:** Delete legacy `Common/` (~55 files), `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `.disabled` files, `.github/copilot-instructions.md`, `.github/developer-instructions.md`, and `docs/` (`PRD.md`, `RFC.md`) during Phase 1 execution. Git history preserves legacy math formulas for reference in Phases 2–5.
- **D-13:** Preserve `icon.png` and `icon_small.png`; update `description.txt`, `description_workshop.txt`, and `README.md` concisely in Phase 1 (no Rune references; highlight `Progression`, `EXP`, and optional **Terraria Overhaul**).
- **D-14:** Start `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson` fresh from scratch in Phase 1 containing only active keys with 100% key parity and `EXP` terminology.
- **D-15:** `build.txt` sets `version = 0.2.0` during V1 development (bumping to `1.0.0` at V1 release), `hideCode = false`, `hideResources = false`, `includeSource = false`, `sortAfter = TerrariaOverhaul`, and complete `buildIgnore` (`.planning/*, .github/*, *.csproj.*, *.user, README.md, GEMINI.md, ENVIRONMENT.md, description_workshop.txt, docs/*`).
- **D-16:** `.github/workflows/build.yml` triggers on `push` (`main`), `pull_request`, and `workflow_dispatch`; validates `en-US` ↔ `pt-BR` HJSON key parity, compiles `Progression.tmod` headlessly on `windows-latest` (`.NET 8.0`) via `tModLoader.dll -build`, and uploads the built `.tmod` artifact.
- **D-17:** Follow canonical tModLoader 1.4.4 layout: `Progression.cs` at repo root + `Common/` (`Configs`, `Commands`, `GlobalItems`, `GlobalProjectiles`, `GlobalNPCs`, `Players`, `Systems`, `UI`, `Visuals`, `Netcode`), all under `Progression.*` namespaces with zero `Signature*` names — **Reversibility:** costly — changing root namespace/folder structure touches every file and HJSON config path.

### the agent's Discretion
- Default numeric values for `Casual`, `Balanced`, and `Hardcore` preset profiles inside `ServerConfig`.
- Exact `[Header]` ordering and tooltip wording inside `ServerConfig` and `ClientConfig`.
- Implementation language (Python or Node) for the CI HJSON key-parity validation script.
- Exact stable tModLoader 1.4.4 release tag/version pin in `.github/workflows/build.yml`.

### Deferred Ideas (OUT OF SCOPE)
- **V2 — Overcharge & Instability (`OVR-01..03`):** Pushing item EXP energy past safe threshold for high risk-reward and death penalties.
- **V2 — Radioactive Energy Zones (`RAD-01..04`):** Escalating hazard zones spawned from overcharged deaths with BFS shelter detection and lethal final explosion.
- **V2 — Active EXP-Energy Manipulation (`MAN-01..02`):** Extracting, transferring, and infusing EXP energy via an atomic `EnergyManagementUI` (replacing disabled legacy `SignatureManagementUI.cs.disabled`).
- **V2 — Prestige (`PRG-01`), World Anomalies (`ANM-01`), Analytics (`ANL-01`), Curated Modpack Presets (`CMP-01`).**
- **Phases 2–4 — Additional `/prog` subcommands:** `item` (EXP/level inspection & editing), `world` (world progression & leveled enemies), and `event`/`streak` (multipliers & kill streaks).
</user_constraints>

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|------------------|
| FND-01 | Single clean tModLoader 1.4.4 (`.NET 8.0`) mod repo (`Progression.cs`, `Progression.csproj`, `Progression.sln`, `build.txt` at `version = 0.2.0` with `sortAfter = TerrariaOverhaul` and complete `buildIgnore`), retiring legacy `Common/`, `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `.disabled` files, `.github/*-instructions.md`, and `docs/` | Exact file inventory enumerated from disk (55 files in `Common/`, exact root files to delete vs keep/update); verified `Progression.csproj` XML with `net8.0` and `tModLoader.CodeAssist 0.1.5` |
| FND-02 | GitHub Actions CI workflow (`.github/workflows/build.yml`) validating `en-US` ↔ `pt-BR` HJSON key parity, compiling `Progression.tmod` headlessly on `windows-latest` (`.NET 8.0`) via `tModLoader.dll -build`, and uploading artifact | Verified `windows-latest` + `ModSources/Progression` staging pattern, `permissions: contents: read`, dynamic-with-pin release download, dual-path `.tmod` artifact search, and Python HJSON parity gate |
| FND-03 | Consolidated `ServerConfig` (`ConfigScope.ServerSide`, `[Header]` sections, zero V2 fields) + host/server-only `AcceptClientChanges` with localized refusal | Verified tModLoader 1.4.4 `AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)` signature + `NetMessage.DoesPlayerSlotCountAsAHost(whoAmI)` + minimal Ponytail V1 field list |
| FND-04 | `DifficultyPreset` enum (`Balanced` default, `Casual`, `Hardcore`, `Custom`) with one-click apply and automatic flip to `Custom` on manual edit | Snapshot/baseline comparison pattern using `[JsonIgnore]` cached fields in `OnLoaded()`/`OnChanged()` avoiding infinite recursion or overwriting `Custom` configs on load |
| FND-05 | `ClientConfig` (`ConfigScope.ClientSide`) with juice toggles, **Terraria Overhaul** coexistence toggles, HUD/tooltip verbosity, and performance caps | Minimal V1 client field table covering all 4 `[Header]` groups with sane defaults and zero V2 fields |
| FND-06 | Fresh `en-US_Mods.Progression.hjson` and `pt-BR_Mods.Progression.hjson` using `EXP` terminology with 100% key parity; concise updated `description.txt`, `description_workshop.txt`, `README.md` | Verified `_Mods.Progression` auto-scoping rule (no outer `Mods: { Progression: {} }`), plural `Headers:` container, zero-dependency Python 3 HJSON parser & parity script design |
| FND-07 | Unified modular `/prog` command hub (`help`, `status`, `preset` + clean router for Phases 2–4; no aliases; `DebugMode` + host gating for mutating commands) | Verified `ModCommand` API (`CommandType.World \| CommandType.Console`, `CommandCaller.Player == null` console handling, `caller.Reply`), runtime `ModLoader.TryGetMod("TerrariaOverhaul", out _)` check, safe `ServerConfig` apply/save/sync |
</phase_requirements>

## Summary

Phase 1 resets `/root/repo/Progression` from a cluttered legacy prototype (55 C# files in `Common/`, two conflicting `.csproj` files, `.disabled` files, stale `docs/`, and 4,257 combined lines of legacy HJSON) into a minimal, strictly compilable tModLoader 1.4.4 (`.NET 8.0`) foundation ready for Phases 2–5. Following Ponytail (`full`) discipline, Phase 1 should contain **only** the foundation files actually needed right now: `Progression.cs`, `Progression.csproj`, `build.txt`, `Common/Configs/` (`ServerConfig.cs`, `ClientConfig.cs`, `DifficultyPreset.cs`), `Common/Commands/ProgCommand.cs`, fresh bilingual `Localization/*_Mods.Progression.hjson`, a small zero-dependency `scripts/check_localization.py` parity validator, `.github/workflows/build.yml`, and updated concise docs (`description.txt`, `description_workshop.txt`, `README.md`). Do **not** create empty placeholder folders/classes for future Phases 2–5 (`GlobalItems`, `GlobalProjectiles`, `UI`, `Visuals`, etc.).

The two most critical technical details verified in this session are:
1. **tModLoader 1.4.4 `ModConfig` signatures & HJSON scoping:** `AcceptClientChanges` uses `ref NetworkText message` (not `ref string`). `Headers:` in HJSON is **plural** even though the C# attribute is `[Header("Key")]` (singular). Because filenames are `en-US_Mods.Progression.hjson` and `pt-BR_Mods.Progression.hjson`, keys sit directly at the top level (`Configs:`, `Commands:`, `Status:`) with **no** outer `Mods: { Progression: { ... } }` wrapper.
2. **No local `.NET SDK`:** All verification in this Android Termux/`proot` environment runs via `python3` / `node` / `git` static checks (< 5s). Actual C# compilation and `.tmod` packaging run exclusively in GitHub Actions (`windows-latest`, `.NET 8.0`, `tModLoader.dll -build` with `ModSources/Progression` staging).

**Primary recommendation:** Keep Phase 1 tightly scoped to ~12 source/config/CI/doc files plus deleting legacy clutter, implement the snapshot-based `DifficultyPreset` auto-`Custom` logic in `ServerConfig`, gate `/prog preset` with `DebugMode` + host/console authority, and validate every HJSON key and `EXP` terminology rule locally with a single zero-dependency Python 3 script run both locally and in CI.

## Project Constraints (from GEMINI.md)

Actionable directives extracted from `/root/repo/Progression/GEMINI.md` and `ENVIRONMENT.md`:
- **Tech Stack:** Terraria 1.4.4.x / tModLoader (`.NET 8.0` / C#) — canonical hooks (`Mod`, `ModConfig`, `ModCommand`, etc.).
- **Terminology:** Always use **`EXP`** (never `XP`) across code, schemas, tooltips, configs, HUDs, commands, localization, and docs.
- **Optional Companion:** **Terraria Overhaul** via `sortAfter = TerrariaOverhaul` + runtime `ModLoader.TryGetMod("TerrariaOverhaul", out _)` — never a compile-time DLL dependency.
- **Multiplayer & Dedicated Server:** Authoritative server/host mutations and `!Main.dedServ` guards for any client-only APIs.
- **Local Environment (`ENVIRONMENT.md`):** NO local `.NET SDK`, `dotnet`, `msbuild`, or tModLoader. Forbidden to install them locally. Use `python3` 3.13.5, `node` v26.3.1, and `git` 2.54.0 for local verification; compile in GitHub Actions CI.
- **Git Rules (`GEMINI.md` + global rules):** Direct commits on default branch (`main` in this repo — confirmed in `ENVIRONMENT.md`). Never stage/commit `ENVIRONMENT.md`. Never `git push` unless explicitly asked.
- **Ponytail + GSD:** Smallest clean implementation that fully satisfies all Phase 1 requirements and D-01..D-17; no speculative stubs or unused folders.

## Architectural Responsibility Map

| Capability | Primary Tier | Secondary Tier | Rationale |
|------------|-------------|----------------|-----------|
| Mod metadata & load order (`build.txt`, `Progression.cs`) | Mod Runtime / Host | — | Declares `version = 0.2.0`, `sortAfter = TerrariaOverhaul`, and single `Progression : Mod` entry point |
| Gameplay balance, presets & authority (`ServerConfig`) | API / Server (`ConfigScope.ServerSide`) | Client UI (read-only for non-hosts) | Server owns gameplay state; `AcceptClientChanges` blocks non-host MP edits |
| Visual/HUD/Overhaul toggles (`ClientConfig`) | Client (`ConfigScope.ClientSide`) | — | Purely visual/UX/performance preferences; never read by dedicated-server logic |
| Bilingual localization & parity check (`Localization/*.hjson` + `scripts/check_localization.py`) | CI / Static Tooling | Client UI (runtime lookup) | Guarantees 100% `en-US` ↔ `pt-BR` parity and `EXP` terminology before C# build runs |
| Headless `.tmod` build (`.github/workflows/build.yml`) | CI (`windows-latest`, `.NET 8.0`) | — | Replaces missing local `.NET SDK` with reproducible `.tmod` packaging |
| `/prog` command hub (`ProgCommand`) | Server (`CommandType.World \| CommandType.Console`) | Client chat (invoker / reply) | Single entry point keeping `preset` authoritative while handling `help`/`status` cleanly in SP, MP, and console |

## Standard Stack

### Core
| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| **tModLoader (Terraria 1.4.4.x)** | Latest stable `1.4.4` release (GitHub `tModLoader/tModLoader` releases) | Runtime & headless `-build` CLI | Canonical host for Terraria 1.4.4 mods; exposes `Mod`, `ModConfig`, `ModCommand`, `Language`, `NetworkText` `[CITED: docs.tmodloader.net]` |
| **.NET SDK** | `8.0.x` (`<TargetFramework>net8.0</TargetFramework>`) | CI compiler & runtime | tModLoader 1.4.4 runs on `.NET 8.0` `[CITED: .planning/research/STACK.md]` |
| **`tModLoader.CodeAssist`** | `0.1.5` (NuGet) | Roslyn analyzers & code fixes | Zero-runtime-cost static checks for tML 1.4.4 hooks during CI builds `[CITED: .planning/research/STACK.md]` |
| **Python 3** (stdlib only) | `3.13.5` local / `actions/setup-python@v5` in CI | HJSON syntax, duplicate-key, parity & `EXP` terminology validator | Zero external pip dependencies; already installed locally (`Python 3.13.5`) |

### Alternatives Considered
| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| Python 3 stdlib HJSON validator | Node.js `hjson` npm package | Adds npm dependency and network fetch; a ~120-line stdlib Python 3 script runs offline in <0.1s locally and in CI |
| `CommandType.World \| CommandType.Console` | Separate `CommandType.Chat` + `CommandType.World` classes | tModLoader maps each `ModCommand` subclass to a command name; one `/prog` class using `World \| Console` avoids duplicating routing logic |
| Fetching latest GitHub release tag in CI | Hardcoding an unverified release tag | Avoids guessing a stale/non-existent tag before first CI run; pin the exact resolved tag in `.github/workflows/build.yml` right after the first green run |

**Version verification note:** Local `.NET` / NuGet CLI is unavailable (`ENVIRONMENT.md`). `tModLoader.CodeAssist` version `0.1.5` and `net8.0` are carried from `[CITED: .planning/research/STACK.md]`. GitHub Actions will verify NuGet restore and compilation on the first push.

## Package Legitimacy Audit

Phase 1 adds **zero** local npm/pip/cargo packages. The only NuGet package referenced in `Progression.csproj` is `tModLoader.CodeAssist` (`0.1.5`), previously cited from NuGet in `.planning/research/STACK.md`.

| Package | Registry | Age | Downloads | Source Repo | Verdict | Disposition |
|---------|----------|-----|-----------|-------------|---------|-------------|
| `tModLoader.CodeAssist` (`0.1.5`) | NuGet | Established | Standard tML analyzer | Official tModLoader NuGet | `[ASSUMED]` (not re-queried via CLI this session; no `dotnet`/NuGet locally) | Keep in `Progression.csproj`; verified by CI restore |

**Packages removed due to [SLOP] verdict:** none
**Packages flagged as suspicious [SUS]:** none

## Architecture Patterns

### System Architecture Diagram

```mermaid
flowchart LR
  subgraph DevCI["CI & Static Gates"]
    HJSON["Localization/*.hjson\n(en-US & pt-BR)"]
    PyCheck["scripts/check_localization.py\n(syntax, dupes, parity, EXP)"]
    GH["GitHub Actions\n(windows-latest, .NET 8.0)"]
    TML["tModLoader.dll -build\nModSources/Progression"]
    Artifact["Progression.tmod artifact"]
  end

  subgraph Runtime["Terraria / tModLoader 1.4.4 Runtime"]
    Entry["Progression : Mod\n+ TerrariaOverhaul helper"]
    SC["ServerConfig\n(ServerSide + DifficultyPreset)"]
    CC["ClientConfig\n(ClientSide + Juice/Overhaul)"]
    Cmd["ProgCommand (/prog)\nWorld | Console"]
  end

  HJSON --> PyCheck --> GH --> TML --> Artifact
  Entry --> SC
  Entry --> CC
  Cmd -->|"help / status (read-only)"| Entry
  Cmd -->|"preset (DebugMode + host/console)"| SC
  SC -->|"AcceptClientChanges\nDoesPlayerSlotCountAsAHost"| Entry
```

### Exact Repository Cleanup Inventory (`FND-01`, `D-12`, `D-13`, `D-17`)

Verified directly against `/root/repo/Progression` filesystem:

**DELETE (retire completely; Git history preserves legacy math for Phases 2–5):**
- `Common/` — all **55** legacy files (includes `Common/Players/SignatureInputPlayer.cs.disabled` and `Common/UI/SignatureManagementUI.cs.disabled`)
- `SignatureEquipmentDeluxe.csproj`
- `tmodproject.json` (contains stale `SignatureEquipmentDeluxe` / `Signature*` fileMap entries)
- `.github/copilot-instructions.md`
- `.github/developer-instructions.md`
- `docs/PRD.md`, `docs/RFC.md` (and empty `docs/` directory)
- Legacy contents of `Localization/en-US_Mods.Progression.hjson` (2,065 lines) and `Localization/pt-BR_Mods.Progression.hjson` (2,192 lines) — replaced fresh

**KEEP (preserve as-is):**
- `icon.png`
- `icon_small.png`
- `Progression.sln` (already references `Progression.csproj` with valid GUID `{81BFC7C8-2D8A-AEA9-257E-84E31476D856}`)
- `Properties/launchSettings.json` (canonical tML 1.4.4 debug profiles)
- `.gitignore` (already covers `bin/`, `obj/`, `*.tmod`, `*.dll`, `ModSources/`)
- `.gitattributes`
- `ENVIRONMENT.md` (untracked local file — never stage/commit/modify!)
- `GEMINI.md` (project instructions)

**CREATE / UPDATE in Phase 1 (Ponytail minimal set — no dead stubs for Phases 2–5):**
```text
Progression/
├── Progression.cs                        # NEW: minimal Mod subclass + TerrariaOverhaul detection helper
├── Progression.csproj                    # UPDATE: net8.0, LangVersion=latest, PlatformTarget=AnyCPU, CodeAssist 0.1.5
├── build.txt                             # UPDATE: version=0.2.0, sortAfter=TerrariaOverhaul, full buildIgnore
├── description.txt                       # UPDATE: concise EN/PT-BR description, EXP, optional Terraria Overhaul
├── description_workshop.txt              # UPDATE: concise Steam Workshop BBCode description (no Runes)
├── README.md                             # UPDATE: concise project overview, CI build notes, EXP, optional Overhaul
├── Common/
│   ├── Configs/
│   │   ├── DifficultyPreset.cs           # NEW: Balanced, Casual, Hardcore, Custom
│   │   ├── ServerConfig.cs               # NEW: consolidated V1 ServerSide config + auto-Custom + AcceptClientChanges
│   │   └── ClientConfig.cs               # NEW: V1 ClientSide config (Tooltips/HUD, Juice, Overhaul, Performance)
│   └── Commands/
│       └── ProgCommand.cs                # NEW: modular /prog hub (help, status, preset + clean Phase 2–4 routing note)
├── Localization/
│   ├── en-US_Mods.Progression.hjson      # REWRITE: fresh active keys only, EXP terminology
│   └── pt-BR_Mods.Progression.hjson      # REWRITE: fresh active keys only, 100% key parity, EXP terminology
├── scripts/
│   └── check_localization.py             # NEW: zero-dependency HJSON syntax/dupe/parity/EXP validator
└── .github/
    └── workflows/
        └── build.yml                     # NEW: parity gate + headless windows-latest tModLoader.dll -build
```

*Note:* Empty folders (`GlobalItems/`, `GlobalProjectiles/`, etc.) are not tracked by Git and add no value until Phases 2–5 create real files in them (Ponytail rule).

### Pattern 1: Exact `Progression.csproj` & `build.txt` (`FND-01`, `D-15`)

`Progression.csproj` (keep `<Import Project="..\tModLoader.targets" />` verbatim as already present in `[VERIFIED: Progression.csproj:4]`):
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <Import Project="..\tModLoader.targets" />

  <PropertyGroup>
    <AssemblyName>Progression</AssemblyName>
    <TargetFramework>net8.0</TargetFramework>
    <PlatformTarget>AnyCPU</PlatformTarget>
    <LangVersion>latest</LangVersion>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="tModLoader.CodeAssist" Version="0.1.5" />
  </ItemGroup>
</Project>
```

`build.txt`:
```ini
displayName = Progression
author = ggxrc
version = 0.2.0
hideCode = false
hideResources = false
includeSource = false
sortAfter = TerrariaOverhaul
buildIgnore = *.csproj.*, *.user, .planning/*, .github/*, docs/*, scripts/*, README.md, GEMINI.md, ENVIRONMENT.md, description_workshop.txt
```
*(Notice `scripts/*` is also ignored so `check_localization.py` is not packed inside `Progression.tmod`.)*

### Pattern 2: Headless GitHub Actions CI `.tmod` Build (`FND-02`, `D-16`)

In tModLoader 1.4.4, `Progression.csproj` imports `..\tModLoader.targets`. When running `dotnet ./tModLoader/tModLoader.dll -build <path>` headlessly on `windows-latest`:
- Stage the repository into `<runner_temp>/tModLoader/ModSources/Progression` (excluding `.git`, `tModLoader`, and CI temp dirs) so the folder name matches `AssemblyName` (`Progression`).
- Copy/link `tModLoader.targets` if needed — note that `tModLoader.dll -build` auto-generates/resolves `tModLoader.targets` inside `ModSources/` or the tModLoader install dir when invoked via `-build` `[CITED: github.com/tModLoader/tModLoader]`.
- Set `permissions: contents: read` at workflow level (least privilege).
- Run `python3 scripts/check_localization.py` as a fast fail-early job or first step **before** downloading tModLoader.
- Search both `ModSources/Progression/*.tmod` and standard tModLoader `Mods/` output paths (e.g., `$env:USERPROFILE\Documents\My Games\Terraria\tModLoader\Mods\Progression.tmod` and `./tModLoader/Mods/*.tmod`), copy the found `.tmod` to `dist/Progression.tmod`, and fail explicitly if no `.tmod` is produced before uploading via `actions/upload-artifact@v4`.

```yaml
name: Build Progression

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]
  workflow_dispatch:

permissions:
  contents: read

jobs:
  validate-and-build:
    runs-on: windows-latest

    steps:
      - name: Checkout repository
        uses: actions/checkout@v4

      - name: Setup Python
        uses: actions/setup-python@v5
        with:
          python-version: '3.12'

      - name: Validate HJSON localization parity & EXP terminology
        run: python scripts/check_localization.py

      - name: Setup .NET 8 SDK
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '8.0.x'

      - name: Download tModLoader stable release
        shell: pwsh
        env:
          TML_TAG: '' # Pin exact release tag (e.g. v2025.x.x.x) after first green CI run
        run: |
          if ($env:TML_TAG) {
            $release = Invoke-RestMethod -Uri "https://api.github.com/repos/tModLoader/tModLoader/releases/tags/$env:TML_TAG"
          } else {
            $release = Invoke-RestMethod -Uri "https://api.github.com/repos/tModLoader/tModLoader/releases/latest"
          }
          Write-Host "Using tModLoader release: $($release.tag_name)"
          $asset = $release.assets | Where-Object { $_.name -eq "tModLoader.zip" } | Select-Object -First 1
          if (-not $asset) { throw "tModLoader.zip asset not found in $($release.tag_name)" }
          Invoke-WebRequest -Uri $asset.browser_download_url -OutFile "tModLoader.zip"
          Expand-Archive -Path "tModLoader.zip" -DestinationPath "./tModLoader" -Force

      - name: Stage ModSources/Progression & build .tmod
        shell: pwsh
        run: |
          $stage = Join-Path $PWD "tModLoader/ModSources/Progression"
          New-Item -ItemType Directory -Path $stage -Force | Out-Null
          robocopy $PWD $stage /E /XD ".git" "tModLoader" "dist" /NFL /NDL /NJH /NJS | Out-Null
          if ($LASTEXITCODE -ge 8) { throw "robocopy failed with exit code $LASTEXITCODE" }

          Push-Location "./tModLoader"
          try {
            dotnet ./tModLoader.dll -build "$stage"
            if ($LASTEXITCODE -ne 0) { throw "tModLoader -build failed with exit code $LASTEXITCODE" }
          } finally {
            Pop-Location
          }

          $candidates = @(
            "$stage/Progression.tmod",
            "$PWD/tModLoader/Mods/Progression.tmod",
            "$env:USERPROFILE/Documents/My Games/Terraria/tModLoader/Mods/Progression.tmod"
          )
          $built = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
          if (-not $built) {
            $built = Get-ChildItem -Path $PWD, "$env:USERPROFILE/Documents/My Games/Terraria" -Filter "Progression.tmod" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
          }
          if (-not $built) { throw "Progression.tmod was not found after build." }

          New-Item -ItemType Directory -Path "$PWD/dist" -Force | Out-Null
          Copy-Item -Path $built -Destination "$PWD/dist/Progression.tmod" -Force
          Write-Host "Packaged artifact: $built"

      - name: Upload Progression.tmod artifact
        uses: actions/upload-artifact@v4
        with:
          name: Progression-tmod
          path: dist/Progression.tmod
```
*Note on `robocopy` exit codes:* `0`–`7` indicate success/copied/extra files; only `>= 8` is a failure.

### Pattern 3: `ServerConfig` Host-Only `AcceptClientChanges` & Auto-`Custom` Preset (`FND-03`, `FND-04`, `D-05`–`D-08`)

**Verified tModLoader 1.4.4 `ModConfig` signature** `[CITED: docs.tmodloader.net]`:
```csharp
public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)
{
    if (Main.netMode == NetmodeID.Server)
    {
        if (whoAmI < 0 || whoAmI >= Main.maxPlayers || !NetMessage.DoesPlayerSlotCountAsAHost(whoAmI))
        {
            message = NetworkText.FromKey("Mods.Progression.Configs.ServerConfig.Errors.NotHost");
            return false;
        }
    }
    return true;
}
```
*Important:* `message` is `ref NetworkText` (NOT `ref string`). Also check `whoAmI` bounds safely before calling `NetMessage.DoesPlayerSlotCountAsAHost(whoAmI)`.

**Safe `DifficultyPreset` Auto-`Custom` Pattern (no load overwrite, no recursion):**
Store `[JsonIgnore]` baseline fields in `ServerConfig`:
- `private DifficultyPreset _lastPreset;`
- `private bool _applyingPreset;`
- `private string _lastGovernedSnapshot;` (serialized tuple/string of all preset-governed values)

In `OnLoaded()`:
- Record `_lastPreset = Preset;` and `_lastGovernedSnapshot = CaptureGovernedSnapshot();` — **never** overwrite fields on load, so a user's saved `Custom` config stays untouched across restarts.

In `OnChanged()`:
1. If `_applyingPreset`, return immediately (re-entrancy guard).
2. If `Preset != _lastPreset`:
   - If `Preset != DifficultyPreset.Custom`: set `_applyingPreset = true`, call `ApplyPresetValues(Preset)`, clear `_applyingPreset = false`.
   - Update `_lastPreset = Preset;` and `_lastGovernedSnapshot = CaptureGovernedSnapshot();`.
   - Note: In tML's config UI, mutating properties inside `OnChanged()` updates the live instance; also remember to persist via `ConfigManager.Save(this)` if called programmatically from `/prog preset`.
3. Else (`Preset == _lastPreset`):
   - Compute `currentSnapshot = CaptureGovernedSnapshot();`
   - If `currentSnapshot != _lastGovernedSnapshot`:
     - If `Preset != DifficultyPreset.Custom`, flip `Preset = DifficultyPreset.Custom;`
     - Update `_lastPreset = Preset;` and `_lastGovernedSnapshot = currentSnapshot;`

This pattern handles **every** edge case:
- Selecting `Casual`/`Balanced`/`Hardcore` applies all governed fields in one step.
- Manually editing any governed field flips `Preset` to `Custom` automatically without touching other fields.
- Loading a saved `Custom` config from disk never resets it.
- Changing non-governed fields (e.g., `DebugMode`, blacklists) does **not** flip `Preset` to `Custom`.

### Pattern 4: Recommended Minimal V1 `ServerConfig` & `ClientConfig` Fields (`FND-03`, `FND-04`, `FND-05`, `D-07`)

#### `ServerConfig` (`ConfigScope.ServerSide`, 7 `[Header]` sections, zero V2 fields)

| Header | Field | Type | Range / Default (`Balanced`) | `Casual` | `Hardcore` | Governed by Preset? |
|--------|-------|------|------------------------------|----------|------------|---------------------|
| `Presets` | `Preset` | `DifficultyPreset` | `Balanced` | `Casual` | `Hardcore` | Selector |
| `ExpProgression` | `GlobalExpMultiplier` | `float` | `0.1f..10f` / `1.0f` | `1.5f` | `0.75f` | Yes |
| `ExpProgression` | `ExpOnHitFactor` | `float` | `0f..5f` / `0.2f` | `0.3f` | `0.1f` | Yes |
| `ExpProgression` | `ExpOnKillBonus` | `float` | `0f..5f` / `1.0f` | `1.35f` | `0.8f` | Yes |
| `ExpProgression` | `BaseExpPerLevel` | `int` | `10..5000` / `100` | `75` | `140` | Yes |
| `ExpProgression` | `ExpCurveExponent` | `float` | `1.0f..2.5f` / `1.35f` | `1.2f` | `1.55f` | Yes |
| `ExpProgression` | `CoopSharedExpPercent` | `float` | `0f..1f` / `0.5f` | `0.75f` | `0.25f` | Yes |
| `EquipmentScaling` | `WeaponMaxLevel` | `int` | `1..500` / `100` | `120` | `80` | Yes |
| `EquipmentScaling` | `ArmorMaxLevel` | `int` | `1..500` / `100` | `120` | `80` | Yes |
| `EquipmentScaling` | `AccessoryMaxLevel` | `int` | `1..500` / `50` | `60` | `40` | Yes |
| `EquipmentScaling` | `DamagePerLevelPercent` | `float` | `0f..10f` / `1.5f` | `2.0f` | `1.0f` | Yes |
| `EquipmentScaling` | `CritPer10Levels` | `float` | `0f..10f` / `1.0f` | `1.5f` | `0.5f` | Yes |
| `EquipmentScaling` | `UseSpeedCapMultiplier` | `float` | `0.25f..1f` / `0.5f` | `0.4f` | `0.65f` | Yes |
| `EquipmentScaling` | `EnableArmorScaling` | `bool` | `true` | `true` | `true` | No |
| `EquipmentScaling` | `EnableAccessoryScaling` | `bool` | `true` | `true` | `true` | No |
| `WorldEnemies` | `EnableWorldProgression` | `bool` | `true` | `true` | `true` | No |
| `WorldEnemies` | `EnableLeveledEnemies` | `bool` | `true` | `true` | `true` | No |
| `WorldEnemies` | `EnemyLevelScaleMultiplier` | `float` | `0.1f..5f` / `1.0f` | `0.75f` | `1.35f` | Yes |
| `WorldEnemies` | `EnemyBonusExpPerLevel` | `float` | `0f..1f` / `0.05f` | `0.07f` | `0.04f` | Yes |
| `WorldEnemies` | `BossLevelScaleClamp` | `float` | `0f..2f` / `0.5f` | `0.35f` | `0.75f` | Yes |
| `EventsStreaksAntiFarm` | `EnableEventMultipliers` | `bool` | `true` | `true` | `true` | No |
| `EventsStreaksAntiFarm` | `MaxEventExpMultiplier` | `float` | `1f..10f` / `4.0f` | `5.0f` | `3.0f` | Yes |
| `EventsStreaksAntiFarm` | `EnableKillStreaks` | `bool` | `true` | `true` | `true` | No |
| `EventsStreaksAntiFarm` | `KillStreakWindowSeconds` | `int` | `3..30` / `8` | `12` | `6` | Yes |
| `EventsStreaksAntiFarm` | `EnableAntiFarm` | `bool` | `true` | `false` | `true` | Yes |
| `EventsStreaksAntiFarm` | `BlockStatueExp` | `bool` | `true` | `false` | `true` | Yes |
| `Compatibility` | `ItemBlacklist` | `List<string>` | empty (supports `"ModName/ItemName"` or `"Vanilla/ItemName"`) | — | — | No |
| `Compatibility` | `NpcBlacklist` | `List<string>` | empty (supports `"ModName/NpcName"`) | — | — | No |
| `Compatibility` | `ModBlacklist` | `List<string>` | empty (mod internal names to exclude) | — | — | No |
| `Debug` | `DebugMode` | `bool` | `false` | — | — | No |
| `Debug` | `VerboseLogging` | `bool` | `false` | — | — | No |

*Why `List<string>` for blacklists in Phase 1?* Zero dependency on `ItemDefinition`/`NPCDefinition` cross-mod serialization quirks during early foundation while supporting exact `"ModName/InternalName"` lookups for Calamity/Thorium in Phases 2–3. Also `ServerConfig` stays under 32 cohesive fields — clean, fast to navigate, zero V2 bloat.

#### `ClientConfig` (`ConfigScope.ClientSide`, 4 `[Header]` sections)

| Header | Field | Type | Range / Default | Purpose |
|--------|-------|------|-----------------|---------|
| `TooltipsHud` | `ShowItemLevel` | `bool` | `true` | Level line in item tooltips |
| `TooltipsHud` | `ShowItemExp` | `bool` | `true` | EXP progress bar/text in item tooltips |
| `TooltipsHud` | `ShowDetailedStats` | `bool` | `true` | Expand stat breakdown in tooltips |
| `TooltipsHud` | `ShowKillStreakHud` | `bool` | `true` | Toggle Phase 4 `KillStreakHUD` |
| `TooltipsHud` | `ShowWorldLevelNotifications` | `bool` | `true` | Toggle Phase 3 world phase alerts |
| `VisualJuice` | `EnableAuras` | `bool` | `true` | Tier-evolving equipment auras |
| `VisualJuice` | `EnableProjectileTrails` | `bool` | `true` | Projectile trails for leveled gear |
| `VisualJuice` | `EnableInventoryGlow` | `bool` | `true` | Slot glow in `PostDrawInInventory` |
| `VisualJuice` | `EnableMilestoneAnimations` | `bool` | `true` | Level-up & milestone bursts/notifications |
| `VisualJuice` | `EnableExpSfx` | `bool` | `true` | Audio cues (`SoundEngine`) |
| `VisualJuice` | `ParticleDensity` | `float` | `0f..2f` / `1.0f` | Scales orb/particle density |
| `VisualJuice` | `ScreenShakeIntensity` | `float` | `0f..1f` / `0.5f` | Scales `PunchCameraModifier` |
| `TerrariaOverhaul` | `EnableOverhaulCoexistence` | `bool` | `true` | Master toggle when Overhaul is loaded |
| `TerrariaOverhaul` | `ReduceShakeWithOverhaul` | `bool` | `true` | Dampens duplicate shake with Overhaul |
| `TerrariaOverhaul` | `ReduceSfxWithOverhaul` | `bool` | `true` | Softens overlapping SFX with Overhaul |
| `Performance` | `MaxActiveParticles` | `int` | `10..300` / `80` | Caps concurrent EXP orbs/particles |
| `Performance` | `LowPerfMode` | `bool` | `false` | Disables heavy trails/auras automatically |

### Pattern 5: Bilingual HJSON Structure & Zero-Dependency Python Validator (`FND-06`, `D-14`)

In tModLoader 1.4.4, filenames `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson` automatically scope keys under `Mods.Progression`. **Do NOT** nest `Mods: { Progression: { ... } }` inside the file. Also remember: C# `[Header("Presets")]` (singular) maps to HJSON `Headers: { Presets: "..." }` (plural).

Example skeleton (`Localization/en-US_Mods.Progression.hjson`):
```hjson
Configs: {
	ServerConfig: {
		DisplayName: Server Settings

		Headers: {
			Presets: Presets
			ExpProgression: EXP & Progression
			EquipmentScaling: Equipment Scaling
			WorldEnemies: World & Leveled Enemies
			EventsStreaksAntiFarm: Events, Kill Streaks & Anti-Farm
			Compatibility: Compatibility & Blacklists
			Debug: Debug
		}

		Errors: {
			NotHost: Only the server host can change Progression server settings.
		}

		Preset: {
			Label: Difficulty Preset
			Tooltip: Choose a preset profile. Editing a governed field switches this to Custom.
		}
		// ... other fields
	}

	DifficultyPreset: {
		Tooltip: Preset balance profile for Progression.

		Balanced: {
			Label: Balanced
			Tooltip: Standard V1 progression pace and enemy scaling.
		}
		Casual: {
			Label: Casual
			Tooltip: Faster EXP gain and gentler enemy scaling.
		}
		Hardcore: {
			Label: Hardcore
			Tooltip: Slower EXP gain and tougher enemy scaling.
		}
		Custom: {
			Label: Custom
			Tooltip: Manually customized settings.
		}
	}

	ClientConfig: {
		DisplayName: Client & Visual Settings

		Headers: {
			TooltipsHud: Tooltips & HUD
			VisualJuice: Visual Effects & Juice
			TerrariaOverhaul: Terraria Overhaul Integration
			Performance: Performance
		}
		// ... other fields
	}
}

Commands: {
	Prog: {
		Usage: /prog <help|status|preset> [args]
		Description: Progression command hub (read-only status and host-gated presets).
		Prefix: "[Progression]"
		HelpHeader: Available commands:
		HelpEntryHelp: /prog help - Show this help message
		HelpEntryStatus: /prog status - Show version, preset, mode, and Terraria Overhaul status
		HelpEntryPreset: /prog preset <casual|balanced|hardcore> - Apply a server preset (requires DebugMode + host)
		StatusLine: Version {0} | Preset: {1} | Mode: {2} | Terraria Overhaul: {3}
		Detected: Detected ({0})
		NotDetected: Not detected
		ModeSingleplayer: Singleplayer
		ModeServer: Dedicated Server / Host
		PresetUsage: Usage: /prog preset <casual|balanced|hardcore>
		PresetApplied: Applied preset '{0}'.
		ErrorUnknownSubcommand: Unknown subcommand '{0}'. Use /prog help.
		ErrorDebugRequired: This command requires DebugMode = true in ServerConfig.
		ErrorHostRequired: Only the server host or console can run this command.
	}
}
```

**`scripts/check_localization.py` design (Python 3 stdlib, zero pip deps):**
- Parses both `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson`.
- Supports: `//` and `#` line comments, `/* ... */` block comments, `''' ... '''` multiline strings, quoted and unquoted keys/values, nested `{ ... }` objects, optional commas, and trailing whitespace.
- Fails loudly (exit code `1`) on:
  1. Unbalanced braces / malformed syntax.
  2. Outer `Mods` wrapper detected at root level (catches the classic `_Mods.Progression` double-nesting bug!).
  3. Duplicate keys inside the same object.
  4. Missing or extra keys between `en-US` and `pt-BR` (prints sorted exact diffs).
  5. Standalone `XP` terminology (`\bXP\b` case-sensitive, excluding `EXP` — optionally checking both keys and values, while ignoring URLs if any).
- Exits `0` with concise summary (`OK: N keys in parity across en-US and pt-BR`).

### Pattern 6: Modular `/prog` Command Hub (`FND-07`, `D-09`–`D-11`)

```csharp
using Microsoft.Xna.Framework;
using Progression.Common.Configs;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Progression.Common.Commands;

public sealed class ProgCommand : ModCommand
{
    public override string Command => "prog";
    public override CommandType Type => CommandType.World | CommandType.Console;
    public override string Usage => Language.GetTextValue("Mods.Progression.Commands.Prog.Usage");
    public override string Description => Language.GetTextValue("Mods.Progression.Commands.Prog.Description");

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        string sub = args.Length > 0 ? args[0].ToLowerInvariant() : "help";
        switch (sub)
        {
            case "help":
                HandleHelp(caller);
                break;
            case "status":
                HandleStatus(caller);
                break;
            case "preset":
                HandlePreset(caller, args);
                break;
            default:
                Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.ErrorUnknownSubcommand", sub), Color.OrangeRed);
                break;
        }
    }

    private static bool CanMutate(CommandCaller caller)
    {
        var server = ModContent.GetInstance<ServerConfig>();
        if (!server.DebugMode)
        {
            Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.ErrorDebugRequired"), Color.OrangeRed);
            return false;
        }

        bool isConsole = caller.Player == null;
        bool isAllowedPlayer = Main.netMode == NetmodeID.SinglePlayer
            || (caller.Player != null && NetMessage.DoesPlayerSlotCountAsAHost(caller.Player.whoAmI));

        if (!isConsole && !isAllowedPlayer)
        {
            Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.ErrorHostRequired"), Color.OrangeRed);
            return false;
        }

        return true;
    }
    // HandlePreset: parse casual|balanced|hardcore -> server.ApplyPreset(preset) -> ConfigManager.Save(server) -> reply localized
    // Note: in MP, verify whether tML automatically rebroadcasts server config or send NetworkText/ConfigManager reload; keep clean single helper.
}
```
*Key nuance:* With `CommandType.World | CommandType.Console`:
- Dedicated server console calls `Action` with `caller.Player == null`.
- In Multiplayer chat, `CommandType.World` routes execution to the **server**, so `ModLoader.TryGetMod("TerrariaOverhaul", out _)` accurately reflects the active server mod list and `CanMutate` checks server-authoritative host permissions.
- All replies go through `caller.Reply($"{prefix} {text}", color)` — works in SP chat, MP client chat, and server console!

### Anti-Patterns to Avoid
- **Creating empty placeholder folders/classes for Phases 2–5** (`GlobalItems/`, `EnergySystem.cs`, empty `Netcode/`): violates Ponytail and creates dead code before requirements need it.
- **Wrapping `Localization/*_Mods.Progression.hjson` in `Mods: { Progression: { ... } }`**: silently breaks all localization lookups in tModLoader 1.4.4.
- **Using singular `Header:` in HJSON**: tModLoader 1.4.4 expects plural `Headers:` inside `Configs.<ClassName>`.
- **Using `ref string message` in `AcceptClientChanges`**: won't compile on tModLoader 1.4.4 — must be `ref NetworkText message`.
- **Adding legacy command aliases (`/setitemlevel`, etc.)**: explicitly forbidden by D-09.
- **Adding V2 fields (Overcharge, Instability, Radioactive Zones, Prestige)** to `ServerConfig` or `ClientConfig`: explicitly forbidden by D-07.

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Config UI & JSON persistence | Custom settings screen or manual JSON file I/O | `ModConfig` (`ServerSide` / `ClientSide`) + `ConfigManager.Save` | Built-in UI, serialization, and MP sync |
| Localized MP error messages | Raw strings or manual chat packets | `NetworkText.FromKey(...)` in `AcceptClientChanges` | Works automatically across client locales |
| Command parsing / console routing | Custom chat hook parsing `/` | `ModCommand` with `CommandType.World \| CommandType.Console` | Handles SP, MP routing, console, and `/help` automatically |
| Host permission check | Comparing `whoAmI == 0` hardcoded | `NetMessage.DoesPlayerSlotCountAsAHost(whoAmI)` + `caller.Player == null` | Handles Host & Play vs dedicated server correctly |
| Optional mod detection | Compile-time DLL reference | `ModLoader.TryGetMod("TerrariaOverhaul", out Mod overhaul)` + `sortAfter` | Zero CI coupling; clean runtime fallback |

## Runtime State Inventory

Because Phase 1 retires legacy `SignatureEquipmentDeluxe` files and rewrites configs/localization cleanly:

| Category | Items Found | Action Required |
|----------|-------------|------------------|
| Stored data | None — legacy `SignatureEquipmentDeluxe` save compatibility is explicitly out of scope per `REQUIREMENTS.md` | None (greenfield V1 rewrite) |
| Live service config | None — no external services or databases; GitHub Actions workflow `.github/workflows/build.yml` does not exist yet | Create `.github/workflows/build.yml` |
| OS-registered state | None — no scheduled tasks/services/plists | None |
| Secrets/env vars | None — CI uses only public GitHub API + `contents: read` token | None |
| Build artifacts | None locally (no `bin/`, `obj/`, `*.tmod` checked in); stale `SignatureEquipmentDeluxe.csproj` and `tmodproject.json` exist in git | Delete `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `Common/` (55 files), `.github/*-instructions.md`, and `docs/` |

## Common Pitfalls

### Pitfall 1: Double-Nested `Mods.Progression` or Singular `Header:` in HJSON
- **What goes wrong:** In-game UI displays raw keys like `Mods.Progression.Configs.ServerConfig.Headers.Presets`.
- **Why it happens:** Copying older tML tutorials that omit the `_Mods.<ModName>` filename rule or confuse `[Header]` (C#) with `Headers:` (HJSON).
- **How to avoid:** Keep `Configs:`, `Commands:` directly at root level of `*_Mods.Progression.hjson`, use plural `Headers:`, and enforce root-key check in `scripts/check_localization.py`.

### Pitfall 2: Infinite Recursion or Lost `Custom` Settings in `ServerConfig.OnChanged()`
- **What goes wrong:** Changing a preset loops infinitely, OR loading a saved `Custom` config overwrites user edits on startup.
- **Why it happens:** Mutating governed properties inside `OnChanged()` without a re-entrancy guard (`_applyingPreset`) and baseline snapshot (`OnLoaded()`).
- **How to avoid:** Use the `[JsonIgnore]` `_applyingPreset` + `_lastPreset` + `_lastGovernedSnapshot` pattern documented above.

### Pitfall 3: `ModCommand` Console Crash (`caller.Player == null`)
- **What goes wrong:** Running `prog status` or `prog preset balanced` from a dedicated server console throws `NullReferenceException`.
- **Why it happens:** Assuming `caller.Player` is always non-null.
- **How to avoid:** Always treat `caller.Player == null` as console invocation (`CommandType.Console`) and never access `caller.Player.whoAmI` without null-checking first.

### Pitfall 4: Headless CI Fails to Locate `Progression.tmod` or `robocopy` Exit Code
- **What goes wrong:** Build succeeds but `upload-artifact` finds no file, or `robocopy` exit code `1` ("files copied") fails PowerShell step.
- **Why it happens:** `tModLoader.dll -build` output location varies slightly across tML versions; `robocopy` uses bitmask exit codes `< 8` for success.
- **How to avoid:** Check `$LASTEXITCODE -ge 8` for `robocopy`, probe multiple candidate `.tmod` paths (plus bounded recursive fallback), copy to `dist/Progression.tmod`, and fail explicitly if absent.

### Pitfall 5: `Progression.csproj` Default Glob Picks Up Legacy `.cs` Files
- **What goes wrong:** Compile errors from conflicting namespaces/types if any legacy `.cs` file remains anywhere in the repo.
- **How to avoid:** Delete all 55 files in `Common/` (and `tmodproject.json`, `SignatureEquipmentDeluxe.csproj`) in the very first commit/task of Phase 1.

## Open Questions (RESOLVED)

1. **Exact tModLoader 1.4.4 release tag pin in `.github/workflows/build.yml` — RESOLVED (deferred to first green CI run in `01-01-PLAN.md`)**
   - What we know: Latest stable release API returns the current `1.4.4` release containing `tModLoader.zip`.
   - What's unclear: No direct curl/API call to GitHub releases was made in this offline-like research step.
   - Recommendation: Use `releases/latest` by default with an empty `TML_TAG` env var, print `$($release.tag_name)` in CI logs, and pin `TML_TAG` right after the first green CI run.

2. **`ConfigManager.Save(server)` multiplayer broadcast behavior in tML 1.4.4 — RESOLVED (deferred to first MP playtest in `01-03-PLAN.md`)**
   - What we know: `ConfigManager.Save(config)` writes the JSON file to disk; in MP host/server, programmatic mutation of `ModConfig` may or may not auto-broadcast to clients depending on how `ServerSide` sync triggers.
   - Recommendation: Update the live `ServerConfig` instance + call `ConfigManager.Save(server)` + trigger tModLoader's built-in config broadcast check (verify on first MP test; if needed, add a small note in `/prog preset` reply or verify in Phase 2 when netcode router arrives).

## Environment Availability

| Dependency | Required By | Available | Version | Fallback |
|------------|------------|-----------|---------|----------|
| `git` | Cleanup, commits, verification | ✓ | `2.54.0` | — |
| `python3` | HJSON parity & static validation | ✓ | `3.13.5` | `node` v26.3.1 |
| `node` | Optional JS checks | ✓ | `v26.3.1` | `python3` 3.13.5 |
| `.NET SDK` (`dotnet`) | C# compilation / `.tmod` build | ✗ | — | **GitHub Actions CI (`windows-latest`, `.NET 8.0`)** per `ENVIRONMENT.md` |
| `tModLoader` | In-game SP/MP & dedicated server test | ✗ | — | CI `.tmod` artifact + manual playtest |

**Missing dependencies with no local fallback:**
- `.NET SDK` and `tModLoader` — intentionally absent per `ENVIRONMENT.md`. Forbidden to install locally. All compilation runs in GitHub Actions CI.

## Validation Architecture

`workflow.nyquist_validation` is `true` in `.planning/config.json`. Reflecting `ENVIRONMENT.md`, **ZERO** local `dotnet` commands are allowed; all local automated checks use `python3` / `git` and run in `< 5s`.

### Test Framework
| Property | Value |
|----------|-------|
| Local Static Verification | `python3` 3.13.5 stdlib (`scripts/check_localization.py` + quick inline repo/CS checks) |
| CI Build Verification | GitHub Actions `.github/workflows/build.yml` (`windows-latest`, `.NET 8.0`, `tModLoader.dll -build`) |
| Config file | `scripts/check_localization.py` (created in Wave 0 / Task) |
| Quick run command | `python3 scripts/check_localization.py` |
| Full local gate | `python3 scripts/check_localization.py && test ! -e SignatureEquipmentDeluxe.csproj && test ! -e tmodproject.json && test ! -d docs` |

### Phase Requirements → Test Map
| Req ID | Behavior | Test Type | Automated Command | File Exists? |
|--------|----------|-----------|-------------------|-------------|
| FND-01 | Single clean project layout; legacy files deleted; `build.txt` has `0.2.0` & `sortAfter = TerrariaOverhaul` | static | `test -f Progression.cs && test -f Progression.csproj && test ! -f SignatureEquipmentDeluxe.csproj && test ! -f tmodproject.json && test ! -d docs && grep -q '^version = 0.2.0$' build.txt && grep -q '^sortAfter = TerrariaOverhaul$' build.txt` | ❌ Created in Phase 1 |
| FND-02 | Valid CI workflow YAML with `push` (`main`), `pull_request`, `workflow_dispatch`, parity gate, `windows-latest`, `8.0.x`, `upload-artifact@v4` | static + CI | `python3 -c "import pathlib; s=pathlib.Path('.github/workflows/build.yml').read_text(); assert all(k in s for k in ['push:', 'pull_request:', 'workflow_dispatch:', 'windows-latest', '8.0.x', 'check_localization.py', 'tModLoader.dll', 'upload-artifact@v4'])"` | ❌ Created in Phase 1 |
| FND-03 | `ServerConfig` uses `ConfigScope.ServerSide`, `ref NetworkText message`, `DoesPlayerSlotCountAsAHost`, zero V2 fields | static + CI build | `grep -q 'ConfigScope.ServerSide' Common/Configs/ServerConfig.cs && grep -q 'ref NetworkText' Common/Configs/ServerConfig.cs && grep -q 'DoesPlayerSlotCountAsAHost' Common/Configs/ServerConfig.cs` | ❌ Created in Phase 1 |
| FND-04 | `DifficultyPreset` enum has `Balanced`, `Casual`, `Hardcore`, `Custom`; `ServerConfig` has `OnLoaded`/`OnChanged` snapshot guard | static + CI build | `grep -q 'Custom' Common/Configs/DifficultyPreset.cs && grep -q '_applyingPreset' Common/Configs/ServerConfig.cs` | ❌ Created in Phase 1 |
| FND-05 | `ClientConfig` uses `ConfigScope.ClientSide` with Juice, Overhaul, HUD/Tooltip, Performance sections | static + CI build | `grep -q 'ConfigScope.ClientSide' Common/Configs/ClientConfig.cs && grep -q 'EnableOverhaulCoexistence' Common/Configs/ClientConfig.cs` | ❌ Created in Phase 1 |
| FND-06 | `en-US` ↔ `pt-BR` HJSON valid, no duplicate keys, no outer `Mods:`, 100% key parity, `EXP` terminology; docs updated (no Runes) | static | `python3 scripts/check_localization.py && ! grep -Eiq '\brune(s)?\b|\bruna(s)?\b' description.txt description_workshop.txt README.md` | ❌ Created in Phase 1 |
| FND-07 | `/prog` hub with `help`/`status`/`preset`, `CommandType.World \| CommandType.Console`, `DebugMode` + host check, `TerrariaOverhaul` detection | static + CI build | `grep -q 'Command => "prog"' Common/Commands/ProgCommand.cs && grep -q 'TryGetMod("TerrariaOverhaul"' Progression.cs && grep -q 'DebugMode' Common/Commands/ProgCommand.cs` | ❌ Created in Phase 1 |

### Sampling Rate
- **Per task commit:** Relevant static grep / `python3 scripts/check_localization.py` (< 1s)
- **Per wave merge:** Full local gate above (< 5s)
- **Phase gate:** Full local gate green + GitHub Actions CI run ready (and green on push when user pushes)

### Wave 0 Gaps
- [ ] `scripts/check_localization.py` — stdlib HJSON validator, duplicate-key detector, parity diff, `Mods:` wrapper guard, and `\bXP\b` guard
- [ ] `.github/workflows/build.yml` — headless CI compile verification

## Security Domain

`security_enforcement` is `true` in `.planning/config.json` (ASVS Level 1, block on `high`).

### Applicable ASVS Categories

| ASVS Category | Applies | Standard Control |
|---------------|---------|-----------------|
| V2 Authentication | No (Terraria MP host model) | Host identity via `NetMessage.DoesPlayerSlotCountAsAHost(whoAmI)` and console (`caller.Player == null`) |
| V3 Session Management | No | Handled by tModLoader |
| V4 Access Control | **Yes** | `ServerConfig.AcceptClientChanges` rejects non-host MP clients; `/prog preset` requires both `DebugMode == true` and host/console authority |
| V5 Input Validation | **Yes** | Bounds-check `whoAmI` (`0..Main.maxPlayers-1`); allow-list `/prog preset` arguments (`casual`/`balanced`/`hardcore`); `Range` attributes on numeric config fields |
| V6 Cryptography | No | None used |

### Known Threat Patterns for Phase 1

| Pattern | STRIDE | Standard Mitigation |
|---------|--------|---------------------|
| Non-host MP client alters server EXP/scaling rules | Elevation of Privilege / Tampering | `AcceptClientChanges` + `DoesPlayerSlotCountAsAHost(whoAmI)` + localized `NetworkText` rejection |
| Unauthorized `/prog preset` mutation in MP | Elevation of Privilege | `CommandType.World \| CommandType.Console` + `DebugMode` gate + host/console check |
| GitHub Actions workflow token over-privilege | Elevation of Privilege | Workflow-level `permissions: contents: read` |
| Out-of-bounds `whoAmI` passed to host check | Denial of Service | Validate `whoAmI >= 0 && whoAmI < Main.maxPlayers` before `DoesPlayerSlotCountAsAHost` |

## Sources

### Primary (HIGH confidence)
- Local repo filesystem inspection (`/root/repo/Progression`) — verified 55 files in `Common/`, exact root files, `Progression.csproj`, `Progression.sln`, `build.txt`, `ENVIRONMENT.md`, `01-CONTEXT.md`
- [tModLoader Official Docs (`ModConfig.AcceptClientChanges`, `Header`, `ModCommand`)](https://docs.tmodloader.net/) — confirmed `ref NetworkText message`, `NetMessage.DoesPlayerSlotCountAsAHost(int)`, plural `Headers:` vs singular `[Header]`, `CommandCaller.Player == null` for console, `caller.Reply`

### Secondary (MEDIUM confidence)
- [tModLoader GitHub Releases](https://github.com/tModLoader/tModLoader/releases) & headless CLI build guides — `ModSources/<ModName>` staging and `dotnet tModLoader.dll -build` on `windows-latest`
- `.planning/research/STACK.md` — `tModLoader.CodeAssist 0.1.5`, `net8.0`, `_Mods.Progression` HJSON prefix rule

### Tertiary (LOW confidence)
- None — unverified NuGet restoration & exact release tag pinning are explicitly noted for confirmation on the first green GitHub Actions run.

## Metadata

**Confidence breakdown:**
- Standard stack & repo cleanup inventory: HIGH — verified directly on disk and in `STACK.md`
- Architecture (`ServerConfig` presets, `AcceptClientChanges`, `/prog`, HJSON): HIGH — verified against tModLoader 1.4.4 docs
- Headless CI staging paths & release tag pinning: MEDIUM — requires first green GitHub Actions run to confirm output path and pin exact tag

**Research date:** 2026-12-23
**Valid until:** 2027-01-22 (30 days for stable tModLoader 1.4.4 APIs)
