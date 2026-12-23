# Walking Skeleton — Progression

**Phase:** 1
**Generated:** 2026-12-23

## Capability Proven End-to-End

> A Terraria 1.4.4 host or player builds `Progression.tmod` headlessly via GitHub Actions CI (after HJSON key-parity and `EXP` terminology checks pass), opens the consolidated `ServerConfig`/`ClientConfig` with one-click `DifficultyPreset` profiles and optional **Terraria Overhaul** detection, and runs `/prog status` in Singleplayer, Multiplayer, or the dedicated server console.

## Architectural Decisions

| Decision | Choice | Rationale |
|---|---|---|
| Framework | tModLoader 1.4.4.x / `.NET 8.0` (`LangVersion=latest`, `PlatformTarget=AnyCPU`) | Canonical Terraria 1.4.4 mod runtime; keeps `Progression.csproj` portable via `<Import Project="..\tModLoader.targets" />` |
| Analyzers | `tModLoader.CodeAssist` `0.1.5` | Catches missing `InstancePerEntity` / obsolete hooks at CI compile time with zero runtime cost |
| Terminology (`D-02`, `costly`) | **`EXP`** (never `XP`) everywhere | Enforced by `scripts/check_localization.py` in CI across keys and values |
| Save Schema (`D-03`, `one-way`) | `TagCompound` EXP-as-Energy-ready (implemented in Phase 2) | Phase 1 writes zero `TagCompound` save data; Phase 2 owns the canonical item/energy schema |
| Optional Companion (`D-04`) | **Terraria Overhaul** (`sortAfter = TerrariaOverhaul` + `ModLoader.TryGetMod`) | Zero compile-time DLL dependency so headless CI stays self-contained |
| Configuration (`D-05`–`D-08`, `costly`) | 2 configs: `ServerConfig` (`ConfigScope.ServerSide`, `DifficultyPreset` + auto-`Custom`, host-only `AcceptClientChanges`) & `ClientConfig` (`ConfigScope.ClientSide`) | Consolidates 7 legacy tabs into clean single-source-of-truth config accessors for Phases 2–5 |
| Command Surface (`D-09`–`D-11`) | Unified `/prog` hub (`CommandType.World \| CommandType.Console`) | Read-only `help`/`status` always allowed; mutating `preset` gated by `DebugMode` + host/console authority |
| Localization (`D-14`) | Fresh `Localization/en-US_Mods.Progression.hjson` & `pt-BR_Mods.Progression.hjson` | Auto-scoped `_Mods.Progression` root (no outer `Mods:` wrapper), plural `Headers:`, 100% key parity |
| CI / Build Target (`D-16`) | GitHub Actions (`windows-latest`, `.NET 8.0`, `tModLoader.dll -build`) | No local `.NET SDK` in Termux/`proot` (`ENVIRONMENT.md`); CI runs parity check before downloading tModLoader |
| Directory Layout (`D-17`, `costly`) | `Progression.cs` at root + `Common/Configs`, `Common/Commands` (`Progression.*` namespaces) | Canonical tML 1.4.4 layout; zero `Signature*` names, zero empty placeholder folders for Phases 2–5 |

## Stack Touched in Phase 1

- [x] Project scaffold (`Progression.cs`, `Progression.csproj`, `Progression.sln`, `build.txt` at `0.2.0`, legacy retirement)
- [x] Configuration & persistence surface (`ServerConfig`, `DifficultyPreset`, `ClientConfig` — JSON via `ModConfig`, zero `TagCompound` writes yet)
- [x] Command entry point (`ProgCommand` `/prog` wired for SP, MP, and dedicated server console)
- [x] Localization & static verification (`Localization/*_Mods.Progression.hjson` + `scripts/check_localization.py`)
- [x] Headless CI packaging (`.github/workflows/build.yml` producing `Progression.tmod` artifact)

## Out of Scope (Deferred to Later Slices)

- Phase 2: Combat EXP gain, equipment scaling, `TagCompound` EXP-as-Energy save schema (`D-03`), batched MP sync, dynamic tooltips, `/prog item`
- Phase 3: `WorldProgressionSystem`, `LeveledEnemySystem`, `WorldLevelNotification`, `/prog world`
- Phase 4: Dynamic event multipliers, `KillStreakHUD`, multi-layer anti-farm, `/prog event`/`streak`
- Phase 5: Tier-evolving auras, projectile trails, inventory glow, audio cues, **Terraria Overhaul** audiovisual dampening hooks
- V2: Overcharge/Instability, Radioactive Energy Zones, Active EXP Manipulation UI, Prestige, World Anomalies, Analytics, Curated Modpack Presets, Runes (permanently excluded)

## Subsequent Slice Plan

Each later phase adds one vertical slice on top of this skeleton without altering its architectural decisions:

- Phase 2: Players earn natural combat EXP on weapons/armor/accessories with `TagCompound` persistence, MP sync, and tooltips.
- Phase 3: Defeating bosses advances world progression phase and scales leveled enemies with bonus EXP rewards.
- Phase 4: Active world events and kill streaks boost EXP gain while anti-farm guards protect the economy.
- Phase 5: Leveled gear displays additive PNG visual effects/audio cues and pairs cleanly with optional **Terraria Overhaul**.
