# Roadmap: Progression

## Overview

**Progression** is a clean greenfield tModLoader 1.4.4 (`.NET 8.0`) rewrite built around XP as a kinetic, manipulable energy resource that empowers equipment through rewarding growth, volatile overcharge risk-reward, escalating radioactive zones, dynamic events/streaks, and a full sensory juice package. The v1 roadmap delivers all 27 v1 requirements across 6 cohesive vertical MVP phases — starting with a clean CI-verifiable foundation and ending with full client-side sensory polish — keeping `Progression.csproj` cleanly compilable on GitHub Actions CI after every phase and working cleanly in both Singleplayer and synchronized Multiplayer.

## Phases

**Phase Numbering:**
- Integer phases (1, 2, 3): Planned milestone work
- Decimal phases (2.1, 2.2): Urgent insertions (marked with INSERTED)

- [ ] **Phase 1: Foundation, CI & Configuration** - Clean greenfield tModLoader 1.4.4 (`.NET 8.0`) repo, headless GitHub Actions CI build, modular `ModConfig` presets/toggles, `en-US`/`pt-BR` localization, and `/prog` debug commands
- [ ] **Phase 2: Core XP-as-Energy & Equipment Progression** - Natural combat XP energy for weapons/armor/accessories, scaling tiers & caps, `TagCompound` persistence, batched MP sync, cross-mod compat guards, and dynamic tooltips
- [ ] **Phase 3: Overcharge, Instability & Death Consequences** - Volatile energy Overcharge & Instability mechanics, clear risk communication in tooltips/gameplay state, and server-authoritative death penalties
- [ ] **Phase 4: Radioactive Energy Zones** - Persistent escalating world hazard zones spawned from overcharged deaths, throttled local BFS shelter detection with `ZoneWarningHUD`, and lethal final explosion
- [ ] **Phase 5: Dynamic Events, Kill Streaks & Anti-Farm** - Stacking event XP multipliers, server-tracked kill streaks with `KillStreakHUD`, and multi-layer configurable anti-farm protections
- [ ] **Phase 6: Full Sensory Juice Package** - Client-only flowing energy particles/orbs, tier-evolving auras/trails/inventory glow via additive PNG textures, and audio/burst/camera feedback gated by `ClientConfig`

## Phase Details

### Phase 1: Foundation, CI & Configuration
**Goal**: Establish a clean, CI-verifiable tModLoader 1.4.4 (`.NET 8.0`) repository with modular `ModConfig` controls, bilingual localization, and `/prog` admin/debug commands.
**Mode:** mvp
**Depends on**: Nothing (first phase)
**Requirements**: FND-01, FND-02, FND-03, FND-04, FND-05, FND-06, FND-07
**Success Criteria** (what must be TRUE):
  1. Repository contains a single clean mod project (`Progression.csproj`, `Progression.sln`, `build.txt`) with legacy `Common/`, duplicate `SignatureEquipmentDeluxe.csproj`, and `.disabled` files retired.
  2. GitHub Actions workflow (`.github/workflows/build.yml` on `windows-latest`, `.NET 8.0`) builds `Progression.tmod` headlessly via `tModLoader.dll -build` and uploads the artifact.
  3. Hosts/players can open `ServerConfig` to tune XP rates, scaling caps, overcharge thresholds, death penalties, radioactive zones, events, anti-farm, and item/mod blacklists & overrides, and apply `Casual`, `Balanced`, or `Hardcore` presets in one click while keeping fields individually customizable.
  4. Each player can open `ClientConfig` to independently toggle and tune juice effects (particle density, auras, trails, inventory glow, SFX, screen shake/flash) and HUD/tooltip verbosity.
  5. All Phase 1 user-facing strings appear cleanly in both `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson` with matching keys, and `/prog` admin/debug chat commands execute safely to support external playtesting.
**Plans**: TBD
**UI hint**: no

### Phase 2: Core XP-as-Energy & Equipment Progression
**Goal**: Deliver the core XP-as-energy progression loop across weapons, armor, and accessories with safe persistence, server-authoritative MP sync, cross-mod compatibility guards, and color-coded dynamic tooltips.
**Mode:** mvp
**Depends on**: Phase 1
**Requirements**: ENG-01, ENG-02, ENG-03, ENG-04, ENG-05, ENG-06, ENG-07
**Success Criteria** (what must be TRUE):
  1. Weapons gain XP energy naturally from damage/kills across melee, ranged, magic, summon, and modded `DamageClass` types (including projectiles/minions attributed via `GlobalProjectile.OnSpawn`), armor gains XP from taking/mitigating damage, and accessories gain XP passively during active combat.
  2. Equipment levels up from accumulated XP energy and applies configurable diminishing-return scaling tiers and hard caps without breaking on cross-mod classes or edge values (`StatModifier` additive defaults, clamped `UseTimeMultiplier`, `NaN`/`Infinity` guards, `CountsAsClass`, blacklists/overrides).
  3. Item XP, level, energy, and overcharge fields survive saves, chests, reforges, and world reloads via `TagCompound` (`NeedsSaving` skipping untouched items) with strict `maxStack == 1` gating preventing duplication or data loss.
  4. All XP awards and item energy updates run server-authoritatively, synchronize cleanly to clients via batched `ModPacket` deltas (4–6 Hz) and `NetSend`/`NetReceive`, and run without dedicated-server crashes (`!Main.dedServ`).
  5. Hovering over progressed equipment displays a dynamic, color-coded tooltip showing level, XP energy progress, energy/overcharge state, and active stat bonuses in both `en-US` and `pt-BR`.
**Plans**: TBD
**UI hint**: yes

### Phase 3: Overcharge, Instability & Death Consequences
**Goal**: Enable high-risk, high-reward energy Overcharge and Instability on equipped items with clear risk feedback and server-authoritative death penalties.
**Mode:** mvp
**Depends on**: Phase 2
**Requirements**: OVR-01, OVR-02, OVR-03
**Success Criteria** (what must be TRUE):
  1. Players can push an equipped item's XP energy beyond its safe threshold into Overcharge, receiving escalating power bonuses paired with rising Instability (unified under XP energy with no separate Rune items).
  2. Overcharged and unstable items visibly and audibly communicate their current volatility tier in tooltips and gameplay state so players always know their risk level.
  3. Dying triggers server-authoritative, config-scaled consequences based on carried energy and instability: kill streak reset hook, configurable partial XP/energy bleed, and optional dropping of overcharged gear.
**Plans**: TBD
**UI hint**: yes

### Phase 4: Radioactive Energy Zones
**Goal**: Spawn persistent, escalating Radioactive Energy Zones from overcharged deaths with throttled local BFS shelter detection, clear HUD warnings, and a lethal final explosion.
**Mode:** mvp
**Depends on**: Phase 3
**Requirements**: RAD-01, RAD-02, RAD-03, RAD-04
**Success Criteria** (what must be TRUE):
  1. Dying while carrying overcharged/unstable gear discharges leaked XP energy on the server and spawns a persistent Radioactive Energy Zone at the death site that saves in world `TagCompound` and syncs to all clients.
  2. Active zones escalate through multiple timed danger tiers (e.g., 5 tiers over configurable duration) with progressively stronger area debuffs, ambient cues, and hazard intensity.
  3. A throttled, bounded local BFS shelter detector (using `Main.wallHouse` and enclosure checks, without calling `WorldGen.CheckRoom`) evaluates protection and updates `ZoneWarningHUD` with a clear `SHELTERED` / `EXPOSED` status and countdown.
  4. When the countdown finishes, the final lethal explosion kills exposed players (respecting configurable protection for world spawn and Town NPCs) and cleanly removes the zone across Singleplayer and Multiplayer.
**Plans**: TBD
**UI hint**: yes

### Phase 5: Dynamic Events, Kill Streaks & Anti-Farm
**Goal**: Reward intense combat events and sequential kill chains while protecting the XP-energy economy with multi-layer configurable anti-farm rules.
**Mode:** mvp
**Depends on**: Phase 4
**Requirements**: EVT-01, EVT-02, EVT-03
**Success Criteria** (what must be TRUE):
  1. Active bosses, invasions (Goblin, Pirate, Martian, etc.), moons, Solar Eclipse, and Lunar Pillars apply configurable, stacking XP-energy multipliers capped at a safe maximum and synchronized to clients.
  2. Chaining kills within a configurable decay window builds a server-tracked Kill Streak that boosts XP-energy gain, resets on timeout or death, and displays live progress on `KillStreakHUD`.
  3. Multi-layer configurable Anti-Farm rules block or diminish XP energy from statue-spawned NPCs (`NPC.SpawnedFromStatue`), target dummies, friendly critters, and repetitive low-tier/same-mob grinding.
**Plans**: TBD
**UI hint**: yes

### Phase 6: Full Sensory Juice Package
**Goal**: Deliver the complete client-only sensory feedback layer — flowing energy particles, tier-evolving visual auras/trails/inventory glow, and audio/burst/camera juice — strictly gated by `!Main.dedServ` and `ClientConfig`.
**Mode:** mvp
**Depends on**: Phase 5
**Requirements**: JUC-01, JUC-02, JUC-03
**Success Criteria** (what must be TRUE):
  1. Combat XP gains spawn client-only flowing energy particles/orbs traveling from enemies toward the player/item, scaled and throttled by `ClientConfig` particle density caps.
  2. Leveled and overcharged items display tier-evolving visual auras, projectile trails, and inventory slot glow (`PostDrawInInventory` preserving `SpriteBatch` state) using additive PNG textures (no custom HLSL shaders).
  3. Level-up, milestone, kill streak, overcharge threshold, and radioactive zone events trigger distinct client-only audio cues (`SoundEngine`), animations/bursts, and subtle tactile feedback (`PunchCameraModifier` with `uniqueIdentity` and optional flash), strictly guarded by `!Main.dedServ` and `ClientConfig` toggles.
**Plans**: TBD
**UI hint**: yes

## Progress

**Execution Order:**
Phases execute in numeric order: 1 → 2 → 3 → 4 → 5 → 6

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Foundation, CI & Configuration | 0/TBD | Not started | - |
| 2. Core XP-as-Energy & Equipment Progression | 0/TBD | Not started | - |
| 3. Overcharge, Instability & Death Consequences | 0/TBD | Not started | - |
| 4. Radioactive Energy Zones | 0/TBD | Not started | - |
| 5. Dynamic Events, Kill Streaks & Anti-Farm | 0/TBD | Not started | - |
| 6. Full Sensory Juice Package | 0/TBD | Not started | - |
