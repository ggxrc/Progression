# Phase 1: Foundation, CI & Configuration - Context

**Gathered:** 2026-12-23
**Status:** Ready for planning

<domain>
## Phase Boundary

Establish a clean, CI-verifiable tModLoader 1.4.4 (`.NET 8.0`) repository for **Progression** (V1 rewrite) with legacy code/docs retired, consolidated `ServerConfig`/`ClientConfig` with one-click difficulty presets, fresh `en-US`/`pt-BR` localization using `EXP` terminology, optional **Terraria Overhaul** metadata/runtime detection, and the unified modular `/prog` command hub.

</domain>

<decisions>
## Implementation Decisions

### Global V1/V2 Alignment & Terminology
- **D-01:** V1 is a clean 5-phase rewrite of existing legacy `Common/` systems (Phase 1: Foundation/CI/Configs, Phase 2: Core EXP-as-Energy & Equipment Progression, Phase 3: World Progression & Leveled Enemies, Phase 4: Dynamic Events, Kill Streaks & Anti-Farm, Phase 5: Visual Effects & Sensory Juice). Brand-new features (Overcharge/Instability, Radioactive Energy Zones, Active EXP Manipulation UI, Prestige, World Anomalies, Analytics, Curated Modpack Presets) are deferred to V2.
- **D-02:** Use **`EXP`** (never `XP`) consistently across all code, `TagCompound` schemas, tooltips, configs, HUDs, commands, localization (`en-US` and `pt-BR`), and documentation — **Reversibility:** costly — changing terminology later touches all HJSON keys, tooltips, commands, and `TagCompound` field names.
- **D-03:** Design V1 data models and `TagCompound` persistence cleanly around **EXP-as-Energy** so V2 Overcharge/Instability and Active EXP Manipulation can extend the schema without save breaks — **Reversibility:** one-way — changing the `TagCompound` save layout after release requires save migration or breaks existing player saves.
- **D-04:** Treat **Terraria Overhaul** as an optional companion mod for a richer audiovisual experience: declare `sortAfter = TerrariaOverhaul` in `build.txt`, detect at runtime with `ModLoader.TryGetMod("TerrariaOverhaul", out _)`, expose coexistence toggles in `ClientConfig`, and recommend it in `description.txt`, `description_workshop.txt`, and `README.md`. Never add a compile-time DLL dependency so headless CI stays self-contained.

### ModConfig Structure & Presets
- **D-05:** Consolidate the 7 legacy config tabs into **2 configs**: `ServerConfig` (`ConfigScope.ServerSide`, structured via `[Header]` sections: Presets, EXP & Progression, Equipment Scaling, World & Leveled Enemies, Events/Kill Streaks/Anti-Farm, Compatibility/Blacklists/Overrides, Debug) and `ClientConfig` (`ConfigScope.ClientSide`: Tooltips & HUD, Visual Effects & Juice, Terraria Overhaul Integration, Performance) — **Reversibility:** costly — splitting or merging `ModConfig` classes changes saved JSON filenames and user configs.
- **D-06:** Put a `DifficultyPreset` enum (`Balanced` default, `Casual`, `Hardcore`, `Custom`) at the top of `ServerConfig`: selecting a preset populates preset-governed fields in one click, and manually editing any governed field automatically flips `DifficultyPreset` to `Custom`.
- **D-07:** Define all V1 system config fields in Phase 1 with sane defaults and zero dead V2 fields (no Overcharge or Radioactive Zone settings until V2).
- **D-08:** Restrict `ServerConfig.AcceptClientChanges` to the Host & Play host or dedicated server console, returning a localized refusal message to non-host Multiplayer clients.

### `/prog` Commands & Access Control
- **D-09:** Replace the 4 legacy standalone commands from `Common/Commands/ItemLevelCommands.cs` (no legacy aliases) with a unified modular `/prog` command hub. Phase 1 ships `help`, `status` (version, active preset, MP mode, **Terraria Overhaul** detection), `preset <casual|balanced|hardcore>`, and clean subcommand routing for Phases 2–4 (`item`, `world`, `event`/`streak`) without dead stubs.
- **D-10:** Read-only commands (`help`, `status`) are always allowed. State-mutating commands require `DebugMode = true` in `ServerConfig` and server/host authority in Multiplayer.
- **D-11:** All `/prog` output and help text are 100% localized in `en-US` and `pt-BR` via HJSON with a colored `[Progression]` prefix and `EXP` terminology.

### Legacy Code & Documentation Cleanup
- **D-12:** Delete legacy `Common/` (~55 files), `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `.disabled` files, `.github/copilot-instructions.md`, `.github/developer-instructions.md`, and `docs/` (`PRD.md`, `RFC.md`) during Phase 1 execution. Git history preserves legacy math formulas for reference in Phases 2–5.
- **D-13:** Preserve `icon.png` and `icon_small.png`; update `description.txt`, `description_workshop.txt`, and `README.md` concisely in Phase 1 (no Rune references; highlight `Progression`, `EXP`, and optional **Terraria Overhaul**).
- **D-14:** Start `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson` fresh from scratch in Phase 1 containing only active keys with 100% key parity and `EXP` terminology.

### Build, Metadata, CI & Code Layout
- **D-15:** `build.txt` sets `version = 0.2.0` during V1 development (bumping to `1.0.0` at V1 release), `hideCode = false`, `hideResources = false`, `includeSource = false`, `sortAfter = TerrariaOverhaul`, and complete `buildIgnore` (`.planning/*, .github/*, *.csproj.*, *.user, README.md, GEMINI.md, ENVIRONMENT.md, description_workshop.txt, docs/*`).
- **D-16:** `.github/workflows/build.yml` triggers on `push` (`main`), `pull_request`, and `workflow_dispatch`; validates `en-US` ↔ `pt-BR` HJSON key parity, compiles `Progression.tmod` on `windows-latest` with `.NET 8.0` via `tModLoader.dll -build`, and uploads the built `.tmod` artifact.
- **D-17:** Follow canonical tModLoader 1.4.4 layout: `Progression.cs` at repo root + `Common/` (`Configs`, `Commands`, `GlobalItems`, `GlobalProjectiles`, `GlobalNPCs`, `Players`, `Systems`, `UI`, `Visuals`, `Netcode`), all under `Progression.*` namespaces with zero `Signature*` names — **Reversibility:** costly — changing root namespace/folder structure touches every file and HJSON config path.

### the agent's Discretion
- Default numeric values for `Casual`, `Balanced`, and `Hardcore` preset profiles inside `ServerConfig`.
- Exact `[Header]` ordering and tooltip wording inside `ServerConfig` and `ClientConfig`.
- Implementation language (Python or Node) for the CI HJSON key-parity validation script.
- Exact stable tModLoader 1.4.4 release tag/version pin in `.github/workflows/build.yml`.

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Project & Scope
- `.planning/PROJECT.md` — Core value, V1 vs V2 scope split, `EXP` terminology, Terraria Overhaul optional companion, and constraints
- `.planning/REQUIREMENTS.md` — Complete V1 requirements (`FND-01..07`, `ENG-01..07`, `WLD-01..03`, `EVT-01..03`, `JUC-01..03`) and deferred V2 backlog
- `.planning/ROADMAP.md` — 5-phase V1 rewrite plan and success criteria
- `GEMINI.md` — Project instructions, rules, and stack reference

### Technical Stack
- `.planning/research/STACK.md` — tModLoader 1.4.4 / `.NET 8.0` MSBuild layout, `ModConfig`, HJSON format (`*_Mods.Progression.hjson` without nested `Mods: { Progression: {} }`), and GitHub Actions CI skeleton

*Note: Legacy `docs/PRD.md`, `docs/RFC.md`, `.github/copilot-instructions.md`, and `.github/developer-instructions.md` are non-canonical and scheduled for deletion in Phase 1.*

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `icon.png` and `icon_small.png` — keep and reuse as the mod icon assets.
- Git history of legacy `Common/Systems/ScalingCalculator.cs`, `ScalingTier.cs`, `XPMultiplierTier.cs`, `StatHardCap.cs`, and `WorldProgressionSystem.cs` — consult selectively during Phases 2–3 after Phase 1 deletes legacy `Common/`.

### Established Patterns
- `Progression.csproj`, `Progression.sln`, and `build.txt` already exist at repo root; update them rather than recreating alternate project files.
- `.gitignore` is already configured for .NET/tModLoader build outputs (`bin/`, `obj/`, `*.tmod`, `*.dll`).

### Integration Points
- `build.txt` (`sortAfter = TerrariaOverhaul`) and runtime detection helper (`ModLoader.TryGetMod("TerrariaOverhaul", out _)`) exposed to `/prog status` and `ClientConfig`/Phase 5 juice hooks.
- `/prog` command hub designed as an extensible subcommand router so Phases 2–4 plug in `item`, `world`, and `event`/`streak` handlers without refactoring.
- `ServerConfig` and `ClientConfig` act as single-source-of-truth config accessors for Phases 2–5.

</code_context>

<specifics>
## Specific Ideas

- User explicitly locked **`EXP`** (not `XP`): `"e não é XP, é EXP"`.
- User explicitly locked **V1 = rewrite of existing `Common/` systems**, **V2 = brand-new content**.
- User explicitly requested **Terraria Overhaul** as an optional companion dependency for a more satisfying graphical/audiovisual experience.

</specifics>

<deferred>
## Deferred Ideas

- **V2 — Overcharge & Instability (`OVR-01..03`):** Pushing item EXP energy past safe threshold for high risk-reward and death penalties.
- **V2 — Radioactive Energy Zones (`RAD-01..04`):** Escalating hazard zones spawned from overcharged deaths with BFS shelter detection and lethal final explosion.
- **V2 — Active EXP-Energy Manipulation (`MAN-01..02`):** Extracting, transferring, and infusing EXP energy via an atomic `EnergyManagementUI` (replacing disabled legacy `SignatureManagementUI.cs.disabled`).
- **V2 — Prestige (`PRG-01`), World Anomalies (`ANM-01`), Analytics (`ANL-01`), Curated Modpack Presets (`CMP-01`).**
- **Phases 2–4 — Additional `/prog` subcommands:** `item` (EXP/level inspection & editing), `world` (world progression & leveled enemies), and `event`/`streak` (multipliers & kill streaks).

</deferred>

---

*Phase: 1-Foundation, CI & Configuration*
*Context gathered: 2026-12-23*
