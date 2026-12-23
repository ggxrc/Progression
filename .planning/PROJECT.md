# Progression

## What This Is

**Progression** is a clean rewrite of a Terraria / tModLoader (1.4.4 / .NET 8) progression mod that treats **EXP as a tangible energetic element** players absorb through combat and (in v2) actively manipulate (extract, transfer, infuse, and overcharge) to empower equipment. **V1** is a clean 5-phase rewrite of the existing `Common/` systems (foundation/CI/configs, EXP-as-Energy equipment progression, world progression & leveled enemies, dynamic events/kill streaks/anti-farm, and visual effects/sensory juice with optional **Terraria Overhaul** synergy). **V2** introduces brand-new mechanics — overcharge/instability, death consequences, radioactive energy zones, active EXP manipulation UI, prestige, world anomalies, analytics, and curated modpack presets — all governed by modular `ModConfig` controls for both Singleplayer and synchronized Multiplayer.

## Core Value

Treat EXP as a kinetic, manipulable energetic element that empowers equipment through rewarding growth, clean world scaling, and unmistakable sensory juice — playable cleanly from early game to Moon Lord in both Singleplayer and Multiplayer.

## Requirements

### Validated

(None yet — clean rewrite; ship to validate)

### Active

#### V1 (Clean Rewrite of Legacy `Common/`)
- [ ] Clean greenfield tModLoader 1.4.4 (.NET 8) codebase under mod name `Progression` (replacing legacy `SignatureEquipmentDeluxe` implementation, duplicate project files, legacy docs, and stale HJSONs; GitHub Actions build verification)
- [ ] EXP-as-Energy equipment progression (schema prepared for v2 energy manipulation without save breaks): weapons, armor, accessories, and projectiles absorb EXP naturally through combat/use with scaling tiers, hard caps, item overrides, and blacklists
- [ ] World Progression & Leveled Enemies: boss/milestone world level tracking, scaled enemy stats/damage/defense with safety clamps, and world-level notifications (rewriting legacy `WorldProgressionSystem`, `LeveledEnemySystem`, `LeveledEnemyDamageSystem`, `WorldLevelNotification`)
- [ ] Dynamic Events, Kill Streaks & Anti-Farm: stacking EXP multipliers for bosses, invasions, and world events, sequential kill streak bonuses with `KillStreakHUD`, and configurable anti-farm penalties
- [ ] Visual Effects & Sensory Juice Package: auras, projectile trails, inventory glow, milestones, level-up animations, EXP notifications, and client-gated audio/feedback designed to complement **Terraria Overhaul** as an optional companion mod
- [ ] Modular `ModConfig` customization (`ServerConfig` with `Casual` / `Balanced` / `Hardcore` / `Custom` presets + `ClientConfig` visual/performance/Overhaul toggles)
- [ ] Synchronized Singleplayer + Multiplayer netcode designed from foundation, cross-mod compatibility (e.g., Calamity, Thorium), unified `/prog` command hub, and `en-US` + `pt-BR` localization using `EXP` terminology

#### V2 (New Content)
- [ ] Energy Overcharge & Instability risk-reward with death consequences (streak/EXP bleed, optional overcharged gear drop)
- [ ] Radioactive Energy Zones spawned from overcharged deaths with multi-tier escalating danger, BFS shelter detection, and lethal final explosion
- [ ] Active EXP-Energy Manipulation (extract, transfer, infuse) with atomic `EnergyManagementUI`
- [ ] Equipment Prestige/Ascension, World Energy Anomalies, in-game Analytics dashboard, and curated Calamity/Thorium preset profiles

### Out of Scope

- Separate Rune items and rune-slot socket subsystem — unified into pure EXP-energy overcharge and instability mechanics (v2) so all risk-reward stays cohesive under the energy theme without legacy bloat
- Backward compatibility with legacy `SignatureEquipmentDeluxe` saves (`TagCompound`), configs, or class structure — clean rewrite starting fresh
- Local `.NET` / tModLoader builds on the Android Termux+proot environment — no `.NET SDK` or tModLoader installed locally; compilation happens via GitHub Actions or an external machine
- Compile-time DLL dependency on **Terraria Overhaul** — kept strictly optional (`sortAfter = TerrariaOverhaul` + runtime `ModLoader.TryGetMod`) so CI stays headless and players aren't forced to install it

## Context

- **Origin & Why Rewrite:** This repository contains a legacy ~55-file C# implementation (`Common/`, duplicate `Progression.csproj` / `SignatureEquipmentDeluxe.csproj`, `.disabled` files) plus outdated docs (`docs/PRD.md`, `docs/RFC.md`, `README.md`) from an earlier `SignatureEquipmentDeluxe` attempt where accumulated agent errors forced ideas to be shelved.
- **V1 vs V2 Scope Split:** V1 cleanly rewrites every system that already existed in `Common/` (including World Progression & Leveled Enemies). Features that only existed as PRD ideas or were never implemented in `Common/` (Overcharge/Instability, Radioactive Energy Zones, Active EXP Manipulation UI, Prestige, World Anomalies, Analytics, Modpack Presets) belong to V2.
- **Terminology:** The mod consistently uses **`EXP`** (never `XP`) across code, `TagCompound` schemas, tooltips, configs, HUDs, commands, localization, and documentation.
- **Clean Slate Policy:** Legacy `Common/`, `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `.disabled` files, legacy `.github/*-instructions.md`, and `docs/` are retired in Phase 1. Git history preserves legacy math formulas (`Common/Systems/ScalingCalculator.cs`, `ScalingTier.cs`, `XPMultiplierTier.cs`, `StatHardCap.cs`, `WorldProgressionSystem.cs`) for selective reference during Phases 2–5.
- **Optional Companion Mod:** Visual juice and combat feedback are designed to pair nicely with **Terraria Overhaul** as an optional dependency (`sortAfter = TerrariaOverhaul` + `ModLoader.TryGetMod("TerrariaOverhaul", out _)` + `ClientConfig` toggles), without requiring it to compile or play.
- **Target Ecosystem:** Terraria 1.4.4.x / tModLoader (.NET 8.0), author `ggxrc`, mod internal/display name `Progression`, designed for Singleplayer + Multiplayer and coexistence with major content mods (Calamity, Thorium, Terraria Overhaul).
- **Development Environment:** Per local untracked `ENVIRONMENT.md`, local work runs on Android Termux + `proot-distro` Debian 13 (`aarch64`) without `.NET SDK` or `..\tModLoader.targets`. Build verification runs via GitHub Actions or an external machine, favoring clean, modular, incrementally compilable phases.

## Constraints

- **Tech Stack:** Terraria 1.4.4.x / tModLoader (.NET 8.0 / C#) — follow canonical tModLoader hooks (`Mod`, `GlobalItem`, `GlobalProjectile`, `GlobalNPC`, `ModPlayer`, `ModSystem`, `ModConfig`, `ModPacket`)
- **Multiplayer:** Client/server authority and packet synchronization must be built into every system from the start, with dedicated-server safety (`!Main.dedServ` guards for visuals/audio/UI)
- **Cross-Mod Compatibility:** Avoid destructive overrides of vanilla/modded items; respect `GlobalItem` instancing/cloning, item stacking safety, and expose blacklists/overrides for mods like Calamity and Thorium
- **Build & Verification:** No local `.NET` build available in this environment — rely on GitHub Actions CI or remote build; keep phases cleanly structured and free of speculative bloat (Ponytail + GSD)
- **Theme Cohesion:** All high-risk modifiers and hazards (in v2) stem from EXP-as-energy (overcharge/instability/radiation), not a separate Rune item system

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Clean greenfield rewrite (retire legacy `Common/`, docs, duplicate `.csproj`) | Avoid inheriting legacy `Signature*` architecture, bugs, and stale RFC constraints; consult Git history math formulas only on demand | — Pending |
| V1 = rewrite of `Common/` (5 phases); V2 = brand-new content | Keeps v1 focused and shippable while ensuring World Progression & Leveled Enemies are rewritten now and Overcharge/Radioactive Zones/Active Manipulation arrive cleanly in v2 | — Pending |
| Standardize terminology on **`EXP`** (never `XP`) | Matches project/user terminology across schema, tooltips, configs, HUD, commands, and `en-US`/`pt-BR` localization | — Pending |
| V1 data model prepared for EXP-as-Energy | Avoids save-breaking `TagCompound` migrations when v2 introduces Overcharge, Instability, and Active EXP Manipulation | — Pending |
| **Terraria Overhaul** as optional companion mod | Richer audiovisual experience for players who install it without adding a compile-time DLL requirement or breaking headless CI | — Pending |
| Unify high-risk modifiers under Energy Overcharge & Instability (drop separate Runes) | Cohesive energy theme linking overcharge, death penalties, and radioactive zones (v2) without extra item/slot bloat | — Pending |
| Singleplayer + synchronized Multiplayer from v1 | Prevents painful retrofits; ensures netcode and dedicated-server guards are foundational | — Pending |
| Commit `.planning/` docs on current branch (`main`) | Repo default branch is `main`; user explicitly confirmed tracking planning docs on `main` | — Pending |

## Evolution

This document evolves at phase transitions and milestone boundaries.

**After each phase transition** (via `/gsd-transition`):
1. Requirements invalidated? → Move to Out of Scope with reason
2. Requirements validated? → Move to Validated with phase reference
3. New requirements emerged? → Add to Active
4. Decisions to log? → Add to Key Decisions
5. "What This Is" still accurate? → Update if drifted

**After each milestone** (via `/gsd-complete-milestone`):
1. Full review of all sections
2. Core Value check — still the right priority?
3. Audit Out of Scope — reasons still valid?
4. Update Context with current state

---
*Last updated: 2026-12-23 after V1/V2 scope realignment & Phase 1 context*
