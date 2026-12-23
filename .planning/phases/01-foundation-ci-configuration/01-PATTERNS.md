# Phase 01: Foundation, CI & Configuration - Pattern Map

**Mapped:** 2026-12-23
**Files analyzed:** 14 create/update targets + 62 legacy deletion targets (55 files in `Common/` + 7 root/doc/github files)
**Analogs found:** 7 / 14 (root files updated in place; legacy `Common/` analogs marked **DELETE ONLY — do not reuse**)

> **Greenfield Rewrite Notice:** Phase 1 retires all legacy `Common/` code (55 files), `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `.disabled` files, `.github/*-instructions.md`, and `docs/`. Legacy files cited below exist strictly as **historical retirement/reference analogs** (what is being replaced and deleted), **never** as templates to copy verbatim.

## File Classification

### Create / Update Targets

| New/Modified File | Role | Data Flow | Closest Analog / Target | Match Quality |
|-------------------|------|-----------|-------------------------|---------------|
| `Progression.csproj` | config | batch | `Progression.csproj` (update in place) | exact |
| `Progression.sln` | config | batch | `Progression.sln` (preserve as-is; already targets `Progression.csproj`) | exact |
| `build.txt` | config | batch | `build.txt` (update in place) | exact |
| `description.txt` | config | batch | `description.txt` (rewrite in place) | exact |
| `description_workshop.txt` | config | batch | `description_workshop.txt` (rewrite in place) | exact |
| `README.md` | config | batch | `README.md` (rewrite in place) | exact |
| `Localization/en-US_Mods.Progression.hjson` | config | transform | `Localization/en-US_Mods.Progression.hjson` (rewrite fresh; drop legacy 2,065 lines) | exact |
| `Localization/pt-BR_Mods.Progression.hjson` | config | transform | `Localization/pt-BR_Mods.Progression.hjson` (rewrite fresh; drop legacy 2,192 lines) | exact |
| `Progression.cs` | entry / mod | event-driven | None (new tML 1.4.4 `Mod` entry point) | no-analog |
| `Common/Configs/DifficultyPreset.cs` | model / enum | transform | None (new enum; replaces manual multi-tab editing) | no-analog |
| `Common/Configs/ServerConfig.cs` | config | request-response | Legacy `Common/Configs/ProgressionConfig.cs`, `Common/Configs/AdvancedConfig.cs` (**DELETE**) | retirement-ref |
| `Common/Configs/ClientConfig.cs` | config | request-response | Legacy `Common/Configs/ClientConfig.cs` (**DELETE**) | retirement-ref |
| `Common/Commands/ProgCommand.cs` | controller / command | request-response | Legacy `Common/Commands/ItemLevelCommands.cs` (**DELETE**) | retirement-ref |
| `scripts/check_localization.py` | utility / validator | batch | None (new stdlib Python 3 CI gate) | no-analog |
| `.github/workflows/build.yml` | config / CI | batch | None (new headless `windows-latest` `.tmod` build) | no-analog |

### Legacy Deletion Targets (Verified via `git ls-files`)

| Path | Count | Action | Reason |
|------|-------|--------|--------|
| `Common/**` (incl. `Common/Configs/*`, `Common/Commands/ItemLevelCommands.cs`, `*.cs.disabled`) | 55 | **DELETE** | Replaced by clean V1 rewrite (`D-12`, `D-17`) |
| `SignatureEquipmentDeluxe.csproj` | 1 | **DELETE** | Duplicate legacy project file (`D-12`) |
| `tmodproject.json` | 1 | **DELETE** | Stale `SignatureEquipmentDeluxe` fileMap (`D-12`) |
| `.github/copilot-instructions.md` | 1 | **DELETE** | Superseded non-canonical instructions (`D-12`) |
| `.github/developer-instructions.md` | 1 | **DELETE** | Superseded non-canonical instructions (`D-12`) |
| `docs/PRD.md`, `docs/RFC.md` | 2 | **DELETE** | Superseded non-canonical docs (`D-12`) |

### Preserved As-Is

| Path | Reason |
|------|--------|
| `icon.png`, `icon_small.png` | Reused mod icon assets (`D-13`) |
| `Progression.sln` | Already binds `Progression.csproj` (`{81BFC7C8-2D8A-AEA9-257E-84E31476D856}`) |
| `Properties/launchSettings.json` | Canonical tML 1.4.4 debug profile |
| `.gitignore`, `.gitattributes` | Already ignore `bin/`, `obj/`, `*.tmod`, `*.dll` |
| `ENVIRONMENT.md` | Untracked local file — never stage/commit/delete |
| `GEMINI.md` | Project instructions |

---

## Pattern Assignments

### Root Project Files (Update In Place)

#### `Progression.csproj` (config, batch)
**Current file:** `Progression.csproj` (lines 1-16) — empty `<PropertyGroup>` and `<ItemGroup>`, keeps canonical `<Import Project="..\tModLoader.targets" />` (line 4).
**Pattern to apply:** Populate `AssemblyName=Progression`, `TargetFramework=net8.0`, `PlatformTarget=AnyCPU`, `LangVersion=latest`, and `<PackageReference Include="tModLoader.CodeAssist" Version="0.1.5" />` per `01-RESEARCH.md` Pattern 1.

#### `build.txt` (config, batch)
**Current file:** `build.txt` (lines 1-3):
```ini
displayName = Progression
author = ggxrc
version = 0.1.2
```
**Pattern to apply:** Bump `version = 0.2.0`, add `hideCode = false`, `hideResources = false`, `includeSource = false`, `sortAfter = TerrariaOverhaul`, and full `buildIgnore` including `scripts/*`, `ENVIRONMENT.md`, `.planning/*`, `.github/*`, `docs/*`, `README.md`, `GEMINI.md`, `description_workshop.txt` (`D-15`).

#### `Progression.sln` (config, batch)
**Current file:** `Progression.sln` (line 5) — already references `Progression.csproj` with valid GUID `{81BFC7C8-2D8A-AEA9-257E-84E31476D856}`. No edit required.

#### `description.txt`, `description_workshop.txt`, `README.md` (config, batch)
**Current files:**
- `description.txt` (lines 1-140): outdated v0.1.x roadmap referencing `SignatureEquipment` and unimplemented class mods.
- `description_workshop.txt` (lines 1-189): Steam Workshop BBCode mirroring old `description.txt`.
- `README.md` (lines 1-487): heavily stale `SignatureEquipmentDeluxe` docs with Runes, Curses, Radioactive Zones, and dead links to `docs/PRD.md`/`docs/RFC.md`.
**Pattern to apply:** Rewrite concisely for **Progression** (V1 rewrite), using **`EXP`** terminology, recommending optional **Terraria Overhaul**, documenting CI `.tmod` builds in `README.md`, with **zero Rune references** (`D-02`, `D-04`, `D-13`).

#### `Localization/en-US_Mods.Progression.hjson` & `Localization/pt-BR_Mods.Progression.hjson` (config, transform)
**Current files:** `en-US_Mods.Progression.hjson` (lines 1-40 shown of 2,065) has empty `Items: {}` / `Projectiles: {}` and legacy per-config keys (`Configs.AdvancedConfig.*`, missing `Headers:`).
**Pattern to apply:** Start fresh from scratch with **no outer `Mods: { Progression: {} }` wrapper**, plural `Headers:` inside `Configs.<ClassName>`, only active Phase 1 keys (`Configs.ServerConfig`, `Configs.DifficultyPreset`, `Configs.ClientConfig`, `Commands.Prog`), **`EXP`** terminology, and 100% `en-US` ↔ `pt-BR` parity (`D-02`, `D-14`).

---

### C# Foundation Files (Historical Retirement References — **DELETE** Legacy Files)

#### `Common/Configs/ServerConfig.cs` (config, request-response)
**Historical retirement analog (DELETE — DO NOT REUSE):**
- `Common/Configs/ProgressionConfig.cs` (lines 12-55) — used `ConfigScope.ServerSide`, hardcoded `[Header("$Mods.Progression.Config.ProgressionConfig...")]` (singular `Config` instead of auto-scoped `Configs.<Class>.Headers`), `[BackgroundColor]` noise, and mixed `XP`/`Exp` naming (`WeaponBaseXPPerHit`).
- `Common/Configs/AdvancedConfig.cs` (lines 14-56) — used `ConfigScope.ServerSide`, `DebugMode` (line 53), `HashSet<ItemDefinition>` / `HashSet<NPCDefinition>` blacklists (lines 20-23).
- Also retired into `ServerConfig`: `EventsConfig.cs`, `GameplayConfig.cs`, `IndividualItemOverride.cs`, `ScalingConfig.cs`, `StatusIncreaseType.cs`, `WeaponLevelCapMode.cs`, `WorldConfig.cs`.

**Why NOT copy:** Missing `DifficultyPreset` auto-`Custom` snapshot logic, missing `AcceptClientChanges(..., ref NetworkText message)`, inconsistent `XP` naming, and 7 fragmented tabs (`D-05`–`D-08`).

**Copy from `01-RESEARCH.md` instead:** Pattern 3 (`AcceptClientChanges` with `NetMessage.DoesPlayerSlotCountAsAHost` + `[JsonIgnore]` `_applyingPreset`/`_lastPreset`/`_lastGovernedSnapshot`) and Pattern 4 (7 `[Header("...")]` sections, zero V2 fields, `List<string>` blacklists).

---

#### `Common/Configs/ClientConfig.cs` (config, request-response)
**Historical retirement analog (DELETE — DO NOT REUSE):**
- `Common/Configs/ClientConfig.cs` (lines 12-100 of 215) — used `ConfigScope.ClientSide` (line 14), outdated `$Mods.Progression.Config.ClientConfig.*` header strings, legacy `OutlineMode` enum dependency, and lacked **Terraria Overhaul** coexistence toggles.

**Copy from `01-RESEARCH.md` instead:** Pattern 4 `ClientConfig` table — 4 `[Header]` sections (`TooltipsHud`, `VisualJuice`, `TerrariaOverhaul`, `Performance`) with zero V2 fields (`D-05`, `D-07`).

---

#### `Common/Commands/ProgCommand.cs` (controller / command, request-response)
**Historical retirement analog (DELETE — DO NOT REUSE):**
- `Common/Commands/ItemLevelCommands.cs` (lines 11-120 of 268) — defined standalone commands (`SetItemLevelCommand` `"setitemlevel"`, `ResetInventoryLevelsCommand` `"resetinventorylevels"`, etc.):
  - Used `CommandType.Chat` (line 15) — **unsafe** for MP server authority and dedicated console.
  - Hardcoded Portuguese strings (lines 17-55) — no HJSON localization.
  - No `DebugMode` check, no host check, no `caller.Player == null` null guard.
  - Mutated `globalItem.Level`/`Experience` directly (coupled to legacy `SignatureGlobalItem`).

**Copy from `01-RESEARCH.md` instead:** Pattern 6 — single `ProgCommand : ModCommand` (`Command => "prog"`, `Type => CommandType.World | CommandType.Console`), localized via `Language.GetTextValue("Mods.Progression.Commands.Prog.*")`, read-only `help`/`status` (with `ModLoader.TryGetMod("TerrariaOverhaul", out _)`), and `DebugMode` + host/console gated `preset <casual|balanced|hardcore>` (`D-09`–`D-11`).

---

## Shared Patterns

### Terminology (`EXP`, never `XP`)
**Source:** `01-CONTEXT.md` (`D-02`) + `scripts/check_localization.py`
**Apply to:** All C# code, HJSON keys/values, tooltips, `/prog` messages, and docs.

### Auto-Scoped HJSON Keys & Plural `Headers:`
**Source:** `01-RESEARCH.md` Pattern 5
**Apply to:** `Localization/en-US_Mods.Progression.hjson`, `Localization/pt-BR_Mods.Progression.hjson`, and all `[Header("Key")]` attributes in `ServerConfig`/`ClientConfig` (never nest `Mods: { Progression: {} }`).

### Host / Console Authority Check
**Source:** `01-RESEARCH.md` Patterns 3 & 6
**Apply to:** `ServerConfig.AcceptClientChanges` (`ref NetworkText message`, bounds-checked `whoAmI`) and `ProgCommand.CanMutate` (`caller.Player == null` for console OR `Main.netMode == NetmodeID.SinglePlayer` OR `NetMessage.DoesPlayerSlotCountAsAHost(caller.Player.whoAmI)`).

### Optional Companion Detection (`TerrariaOverhaul`)
**Source:** `01-CONTEXT.md` (`D-04`)
**Apply to:** `build.txt` (`sortAfter = TerrariaOverhaul`), `Progression.cs` helper (`ModLoader.TryGetMod("TerrariaOverhaul", out _)`), `/prog status`, and `ClientConfig`. Never add a compile-time DLL reference.

---

## No Analog Found

Files with no close existing match (planner uses `01-RESEARCH.md` patterns directly):

| File | Role | Data Flow | Reason |
|------|------|-----------|--------|
| `Progression.cs` | entry / mod | event-driven | No root `Mod` class exists yet in repo |
| `Common/Configs/DifficultyPreset.cs` | model / enum | transform | New preset selector enum (`Balanced`, `Casual`, `Hardcore`, `Custom`) |
| `scripts/check_localization.py` | utility / validator | batch | No localization parity script exists yet |
| `.github/workflows/build.yml` | config / CI | batch | No GitHub Actions workflow exists yet |

## Metadata

**Analog search scope:** Repo root, `Common/Configs/`, `Common/Commands/`, `Localization/` (all verified via `git ls-files`)
**Files scanned:** 12 read (`01-CONTEXT.md`, `01-RESEARCH.md`, `Progression.csproj`, `Progression.sln`, `build.txt`, `description.txt`, `description_workshop.txt`, `README.md`, `Common/Commands/ItemLevelCommands.cs`, `Common/Configs/ClientConfig.cs`, `Common/Configs/AdvancedConfig.cs`, `Common/Configs/ProgressionConfig.cs`, `Localization/en-US_Mods.Progression.hjson`)
**Pattern extraction date:** 2026-12-23
