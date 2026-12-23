# Roadmap: Progression

## Overview

**Progression** is a clean greenfield tModLoader 1.4.4 (`.NET 8.0`) rewrite built around **`EXP`** as a kinetic energy resource (with **V1** cleanly rewriting all existing legacy `Common/` systems and preparing the schema for **EXP-as-Energy**, and **V2** adding brand-new features: Overcharge & Instability, Radioactive Energy Zones, Active EXP Manipulation UI, Prestige, World Anomalies, Analytics, and curated Modpack Presets). The V1 roadmap delivers all 23 v1 requirements across 5 cohesive vertical phases — keeping `Progression.csproj` cleanly compilable on GitHub Actions CI after every phase, supporting both Singleplayer and synchronized Multiplayer, and treating **Terraria Overhaul** as an optional companion mod for enhanced audiovisual juice.

## Phases

**Phase Numbering:**
- Integer phases (1–5): Planned V1 rewrite milestone work
- Decimal phases (e.g., 2.1, 2.2): Urgent insertions (marked with INSERTED)

- [ ] **Phase 1: Foundation, CI & Configuration** - Clean greenfield tModLoader 1.4.4 (`.NET 8.0`) repo, legacy retirement, headless GitHub Actions CI build (HJSON parity + `.tmod`), consolidated `ServerConfig`/`ClientConfig` with presets, fresh `en-US`/`pt-BR` localization (`EXP`), and modular `/prog` command hub
- [ ] **Phase 2: Core EXP-as-Energy & Equipment Progression** - Natural combat EXP for weapons/armor/accessories, scaling tiers & hard caps, EXP-as-Energy-ready `TagCompound` persistence, batched MP sync, cross-mod compat guards, and dynamic tooltips
- [ ] **Phase 3: World Progression & Leveled Enemies** - Boss/milestone world-level tracking, world-level notifications, scaled leveled enemies with boss/modded-NPC safety clamps, and bonus EXP rewards
- [ ] **Phase 4: Dynamic Events, Kill Streaks & Anti-Farm** - Stacking event EXP multipliers, server-tracked kill streaks with `KillStreakHUD`, and multi-layer configurable anti-farm protections
- [ ] **Phase 5: Visual Effects & Sensory Juice** - Client-only tier-evolving auras/trails/inventory glow (additive PNG textures), animations/notifications/audio cues, and optional **Terraria Overhaul** coexistence toggles gated by `ClientConfig`

## Phase Details

### Phase 1: Foundation, CI & Configuration
**Goal**: Establish a clean, CI-verifiable tModLoader 1.4.4 (`.NET 8.0`) repository with retired legacy code/docs, consolidated `ModConfig` controls & presets, fresh bilingual localization (`EXP`), optional **Terraria Overhaul** metadata/detection, and the modular `/prog` command hub.
**Mode:** mvp
**Depends on**: Nothing (first phase)
**Requirements**: FND-01, FND-02, FND-03, FND-04, FND-05, FND-06, FND-07
**Success Criteria** (what must be TRUE):
  1. Repository contains a single clean mod project (`Progression.cs`, `Progression.csproj`, `Progression.sln`, `build.txt` at `version = 0.2.0` with `sortAfter = TerrariaOverhaul` and complete `buildIgnore`), with legacy `Common/`, `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `.disabled` files, `.github/*-instructions.md`, and `docs/` retired.
  2. GitHub Actions workflow (`.github/workflows/build.yml` on `push` to `main`, `pull_request`, and `workflow_dispatch`) validates `en-US` ↔ `pt-BR` HJSON key parity, builds `Progression.tmod` headlessly on `windows-latest` (`.NET 8.0`) via `tModLoader.dll -build`, and uploads the artifact.
  3. Hosts/players can open `ServerConfig` (single consolidated server tab organized by `[Header]` sections for all V1 systems, zero dead V2 fields) to tune settings and apply `Casual`, `Balanced`, or `Hardcore` presets in one click (automatically switching to `Custom` on manual edit). Non-host MP clients are blocked by `AcceptClientChanges` with a localized refusal message.
  4. Each player can open `ClientConfig` to independently toggle and tune juice effects, **Terraria Overhaul** coexistence options, HUD/tooltip verbosity, and performance caps.
  5. Fresh `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson` contain matching keys using `EXP` terminology, `description.txt`/`description_workshop.txt`/`README.md` are updated concisely, and `/prog` ships `help`, `status` (including Terraria Overhaul detection), and `preset` with proper `DebugMode`/host gating.
**Plans**: 3/3 plans executed
Plans:
**Wave 1**
- [x] 01-01-PLAN.md — Walking Skeleton: legacy retirement, `Progression.cs`/`Progression.csproj`/`build.txt`, `scripts/check_localization.py`, and `.github/workflows/build.yml`

**Wave 2** *(blocked on Wave 1 completion)*
- [x] 01-02-PLAN.md — Consolidated `ServerConfig` (with `DifficultyPreset` auto-`Custom` & host-only `AcceptClientChanges`) and `ClientConfig` (with optional **Terraria Overhaul** toggles)

**Wave 3** *(blocked on Wave 2 completion)*
- [x] 01-03-PLAN.md — Unified `/prog` command hub (`help`, `status`, `preset`), fresh bilingual `en-US`/`pt-BR` HJSON localization (`EXP`), and concise updated docs
**UI hint**: no

### Phase 2: Core EXP-as-Energy & Equipment Progression
**Goal**: Deliver the core EXP-as-Energy-ready progression loop across weapons, armor, and accessories with safe persistence, server-authoritative MP sync, cross-mod compatibility guards, and color-coded dynamic tooltips.
**Mode:** mvp
**Depends on**: Phase 1
**Requirements**: ENG-01, ENG-02, ENG-03, ENG-04, ENG-05, ENG-06, ENG-07
**Success Criteria** (what must be TRUE):
  1. Weapons gain EXP naturally from damage/kills across melee, ranged, magic, summon, and modded `DamageClass` types (including projectiles/minions attributed via `GlobalProjectile.OnSpawn`), armor gains EXP from taking/mitigating damage, and accessories gain EXP passively during active combat.
  2. Equipment levels up from accumulated EXP and applies configurable diminishing-return scaling tiers and hard caps without breaking on cross-mod classes or edge values (`StatModifier` additive defaults, clamped `UseTimeMultiplier`, `NaN`/`Infinity` guards, `CountsAsClass`, blacklists/overrides).
  3. Item EXP, level, and EXP-as-Energy-ready fields survive saves, chests, reforges, and world reloads via `TagCompound` (`NeedsSaving` skipping untouched items) with strict `maxStack == 1` gating preventing duplication or data loss.
  4. All EXP awards and item updates run server-authoritatively, synchronize cleanly to clients via batched `ModPacket` deltas (4–6 Hz) and `NetSend`/`NetReceive`, and run without dedicated-server crashes (`!Main.dedServ`).
  5. Hovering over progressed equipment displays a dynamic, color-coded tooltip showing level, EXP progress, and active stat bonuses in both `en-US` and `pt-BR`.
**Plans**: TBD
**UI hint**: yes

### Phase 3: World Progression & Leveled Enemies
**Goal**: Rewrite world progression tracking, world-level notifications, and leveled enemy scaling with server-authoritative MP sync and safety clamps for bosses and modded NPCs.
**Mode:** mvp
**Depends on**: Phase 2
**Requirements**: WLD-01, WLD-02, WLD-03
**Success Criteria** (what must be TRUE):
  1. `WorldProgressionSystem` tracks defeated bosses and world progression phases (Pre-Hardmode, Hardmode, Post-Plantera, Post-Moon Lord), persists in world `TagCompound`, syncs across Multiplayer, and displays concise `WorldLevelNotification` alerts on phase changes.
  2. `LeveledEnemySystem` assigns and scales enemy levels, HP, damage, and defense based on world progression tier and `ServerConfig` caps/variance, safely skipping Town NPCs, target dummies, and blacklisted NPCs while clamping bosses and modded NPCs.
  3. Defeating leveled enemies awards configurable bonus EXP per enemy level through the Phase 2 pipeline with zero dedicated-server crashes (`!Main.dedServ`).
**Plans**: TBD
**UI hint**: yes

### Phase 4: Dynamic Events, Kill Streaks & Anti-Farm
**Goal**: Reward intense combat events and sequential kill chains while protecting the EXP economy with multi-layer configurable anti-farm rules.
**Mode:** mvp
**Depends on**: Phase 3
**Requirements**: EVT-01, EVT-02, EVT-03
**Success Criteria** (what must be TRUE):
  1. Active bosses, invasions (Goblin, Pirate, Martian, etc.), moons, Solar Eclipse, and Lunar Pillars apply configurable, stacking EXP multipliers capped at a safe maximum and synchronized to clients.
  2. Chaining kills within a configurable decay window builds a server-tracked Kill Streak that boosts EXP gain, resets on timeout or death, and displays live progress on `KillStreakHUD`.
  3. Multi-layer configurable Anti-Farm rules block or diminish EXP from statue-spawned NPCs (`NPC.SpawnedFromStatue`), target dummies, friendly critters, and repetitive low-tier/same-mob grinding.
**Plans**: TBD
**UI hint**: yes

### Phase 5: Visual Effects & Sensory Juice
**Goal**: Deliver the complete client-only sensory feedback layer — tier-evolving auras, projectile trails, inventory glow, animations/notifications, audio cues, and **Terraria Overhaul** coexistence — strictly gated by `!Main.dedServ` and `ClientConfig`.
**Mode:** mvp
**Depends on**: Phase 4
**Requirements**: JUC-01, JUC-02, JUC-03
**Success Criteria** (what must be TRUE):
  1. Leveled items display tier-evolving visual auras, projectile trails, and inventory slot glow (`PostDrawInInventory` preserving `SpriteBatch` state) using additive PNG textures (no custom HLSL shaders in v1), scaled and throttled by `ClientConfig`.
  2. Combat EXP gains, level-ups, milestones, and kill streaks trigger distinct client-only animations, notifications, particles/orbs, and audio cues (`SoundEngine`), strictly guarded by `!Main.dedServ` and `ClientConfig` toggles.
  3. Runtime detection of **Terraria Overhaul** (`ModLoader.TryGetMod("TerrariaOverhaul", out _)`) drives optional coexistence toggles in `ClientConfig` so both mods pair cleanly without compile-time coupling.
**Plans**: TBD
**UI hint**: yes

## Progress

**Execution Order:**
Phases execute in numeric order: 1 → 2 → 3 → 4 → 5

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Foundation, CI & Configuration | 3/3 | In Progress | - |
| 2. Core EXP-as-Energy & Equipment Progression | 0/TBD | Not started | - |
| 3. World Progression & Leveled Enemies | 0/TBD | Not started | - |
| 4. Dynamic Events, Kill Streaks & Anti-Farm | 0/TBD | Not started | - |
| 5. Visual Effects & Sensory Juice | 0/TBD | Not started | - |
