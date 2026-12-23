# Progression

## What This Is

**Progression** is a clean rewrite of a Terraria / tModLoader (1.4.4 / .NET 8) progression mod that treats **XP as a tangible energetic element** players absorb through combat and actively manipulate (extract, transfer, infuse, and overcharge) to empower equipment. It pairs deep equipment customization and high-satisfaction sensory "juice" effects with volatile risk-reward mechanics — energy overcharge, death consequences, escalating radioactive energy zones, leveled enemies, dynamic events, and kill streaks — all governed by modular `ModConfig` controls for both Singleplayer and synchronized Multiplayer.

## Core Value

Treat XP as a kinetic, manipulable energetic element that empowers equipment through rewarding growth, high-risk overcharge, and unmistakable sensory juice — playable cleanly from early game to Moon Lord in both Singleplayer and Multiplayer.

## Requirements

### Validated

(None yet — clean rewrite; ship to validate)

### Active

- [ ] Clean greenfield tModLoader 1.4.4 (.NET 8) codebase under mod name `Progression` (replacing legacy `SignatureEquipmentDeluxe` implementation and duplicate project files; GitHub Actions build verification)
- [ ] Hybrid XP-as-Energy system: equipment absorbs XP energy naturally through combat/use (weapons, armor, accessories) AND players can extract, transfer, infuse, and overcharge XP energy across items
- [ ] Equipment progression: deep levels, prestige, and scalable stats across weapons, armor, accessories, and projectiles with scaling tiers, hard caps, item overrides, and blacklists
- [ ] Energy Overcharge & Instability risk-reward: pushing XP energy beyond safe limits grants high power spikes with volatile instability and meaningful death consequences (streak/energy loss, dropping overcharged gear, triggering hazards)
- [ ] Radioactive Energy Zones & Leveled Enemies: dying with overcharged/unstable gear spawns multi-tier escalating radioactive zones with empowered/leveled enemies and a dramatic final lethal explosion requiring shelter; world progression scales enemy difficulty
- [ ] Dynamic Events, Kill Streaks & Anti-Farm: stacking XP multipliers for bosses, invasions, and world events, sequential kill streak bonuses, and configurable anti-farm penalties
- [ ] Full Sensory Juice Package: flowing combat energy particles/orbs, tier-evolving auras and projectile trails, inventory glow, level-up/milestone animations and sounds, subtle tactile feedback (screen shake/flash), and dynamic HUD/tooltips
- [ ] Modular `ModConfig` customization allowing players to tune everything from casual/no-punishment play to extreme hardcore risk-reward, plus client visual/performance toggles
- [ ] Synchronized Singleplayer + Multiplayer netcode designed from foundation, cross-mod compatibility (e.g., Calamity, Thorium), and `en-US` + `pt-BR` localization

### Out of Scope

- Separate Rune items and rune-slot socket subsystem — unified into pure XP-energy overcharge and instability mechanics so all risk-reward stays cohesive under the energy theme without legacy bloat
- Backward compatibility with legacy `SignatureEquipmentDeluxe` saves (`TagCompound`), configs, or class structure — clean rewrite starting fresh
- Local `.NET` / tModLoader builds on the Android Termux+proot environment — no `.NET SDK` or tModLoader installed locally; compilation happens via GitHub Actions or an external machine

## Context

- **Origin & Why Rewrite:** This repository contains a legacy ~55-file C# implementation (`Common/`, duplicate `Progression.csproj` / `SignatureEquipmentDeluxe.csproj`, `.disabled` files) plus outdated docs (`docs/PRD.md`, `docs/RFC.md`, `README.md`) from an earlier `SignatureEquipmentDeluxe` attempt where accumulated agent errors forced ideas to be shelved.
- **Clean Slate Policy:** Codebase mapping and doc ingestion were intentionally skipped. Legacy code under `Common/` does NOT dictate architecture, naming (`Signature*`), or conventions and will be replaced cleanly. Only the core concept and, selectively on demand during XP/scaling design, existing mathematical formulas (`Common/Systems/ScalingCalculator.cs`, `ScalingTier.cs`, `XPMultiplierTier.cs`, `StatHardCap.cs`, `SignatureProgressionSystem.cs`) may be consulted as reference before retiring legacy files.
- **Target Ecosystem:** Terraria 1.4.4.x / tModLoader (.NET 8.0), author `ggxrc`, mod internal/display name `Progression`, designed for Singleplayer + Multiplayer and coexistence with major content mods (Calamity, Thorium).
- **Development Environment:** Per local untracked `ENVIRONMENT.md`, local work runs on Android Termux + `proot-distro` Debian 13 (`aarch64`) without `.NET SDK` or `..\tModLoader.targets`. Build verification runs via GitHub Actions or an external machine, favoring clean, modular, incrementally compilable phases.

## Constraints

- **Tech Stack:** Terraria 1.4.4.x / tModLoader (.NET 8.0 / C#) — follow canonical tModLoader hooks (`Mod`, `GlobalItem`, `GlobalProjectile`, `GlobalNPC`, `ModPlayer`, `ModSystem`, `ModConfig`, `ModPacket`)
- **Multiplayer:** Client/server authority and packet synchronization must be built into every system from the start, with dedicated-server safety (`!Main.dedServ` guards for visuals/audio/UI)
- **Cross-Mod Compatibility:** Avoid destructive overrides of vanilla/modded items; respect `GlobalItem` instancing/cloning, item stacking safety, and expose blacklists/overrides for mods like Calamity and Thorium
- **Build & Verification:** No local `.NET` build available in this environment — rely on GitHub Actions CI or remote build; keep phases cleanly structured and free of speculative bloat (Ponytail + GSD)
- **Theme Cohesion:** All high-risk modifiers and hazards stem from XP-as-energy (overcharge/instability/radiation), not a separate Rune item system

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Clean greenfield rewrite (skip codebase map & doc ingest) | Avoid inheriting legacy `Signature*` architecture, bugs, and stale RFC constraints; consult legacy math formulas only on demand | — Pending |
| Hybrid XP-as-Energy core mechanic | Items absorb XP naturally on use while allowing active extraction, transfer, infusion, and overcharge between items | — Pending |
| Unify high-risk modifiers under Energy Overcharge & Instability (drop separate Runes) | Cohesive energy theme linking overcharge, death penalties, and radioactive zones without extra item/slot bloat | — Pending |
| Singleplayer + synchronized Multiplayer from v1 | Prevents painful retrofits; ensures netcode and dedicated-server guards are foundational | — Pending |
| Full playable early-game-to-Moon-Lord scope for v1 | Deliver complete loop across all chosen pillars with modular `ModConfig` and full sensory juice | — Pending |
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
*Last updated: 2026-12-23 after initialization*
