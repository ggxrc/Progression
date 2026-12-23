# Requirements: Progression

**Defined:** 2026-12-23
**Core Value:** Treat EXP as a kinetic, manipulable energetic element that empowers equipment through rewarding growth, clean world scaling, and unmistakable sensory juice — playable cleanly from early game to Moon Lord in both Singleplayer and Multiplayer.

## v1 Requirements

Requirements for the V1 clean rewrite (5 phases, rewriting all existing legacy `Common/` systems with `EXP` terminology and an EXP-as-Energy-ready schema). Each maps to exactly one roadmap phase.

### Foundation, CI & Configuration

- [ ] **FND-01**: Repository builds cleanly as a single tModLoader 1.4.4 (`.NET 8.0`) mod (`Progression.cs`, `Progression.csproj`, `Progression.sln`, `build.txt` at `version = 0.2.0` with `sortAfter = TerrariaOverhaul` and complete `buildIgnore`), retiring legacy `Common/`, `SignatureEquipmentDeluxe.csproj`, `tmodproject.json`, `.disabled` files, `.github/*-instructions.md`, and `docs/`
- [ ] **FND-02**: GitHub Actions CI workflow (`.github/workflows/build.yml` on `push` to `main`, `pull_request`, and `workflow_dispatch`) validates `en-US` ↔ `pt-BR` HJSON key parity, compiles `Progression.tmod` headlessly on `windows-latest` (`.NET 8.0`) via `tModLoader.dll -build`, and uploads the built artifact
- [ ] **FND-03**: Server-side `ServerConfig` (`ConfigScope.ServerSide`, organized with `[Header]` sections) consolidates all V1 tuning in one tab (Presets, EXP & Progression, Equipment Scaling, World & Leveled Enemies, Events/Kill Streaks/Anti-Farm, Compatibility/Blacklists/Overrides, Debug) with zero dead V2 fields, and restricts `AcceptClientChanges` to Host & Play host or dedicated server console with a localized refusal message
- [ ] **FND-04**: `ServerConfig` includes a `DifficultyPreset` selector (`Balanced` default, `Casual`, `Hardcore`, `Custom`) that populates cohesive V1 profiles in one click and automatically flips to `Custom` when any governed field is edited manually
- [ ] **FND-05**: Client-side `ClientConfig` (`ConfigScope.ClientSide`) lets each player independently toggle and tune juice effects (particle density, auras, trails, inventory glow, milestones, animations/notifications, SFX, subtle feedback), **Terraria Overhaul** optional coexistence toggles, HUD/tooltip verbosity, and performance caps
- [ ] **FND-06**: Fresh `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson` files localize all user-facing strings (tooltips, UI labels, config headers/descriptions, warnings, commands) using **`EXP`** terminology with verified 100% key parity; `description.txt`, `description_workshop.txt`, and `README.md` are updated concisely (no Rune references, noting optional **Terraria Overhaul** companion)
- [ ] **FND-07**: Unified modular `/prog` chat command hub replaces legacy standalone commands (no aliases). Phase 1 ships `help`, `status` (version, preset, MP mode, **Terraria Overhaul** runtime detection), `preset`, and clean routing for Phases 2–4; read-only commands are always allowed while state-mutating commands require `DebugMode = true` and server/host authority in Multiplayer

### Core EXP-as-Energy & Equipment Progression

- [ ] **ENG-01**: Weapons gain EXP naturally from dealing damage and killing enemies across melee, ranged, magic, summon, and modded `DamageClass` types, with projectile and minion hits attributed via `GlobalProjectile.OnSpawn` (`IEntitySource` + parent chains)
- [ ] **ENG-02**: Armor pieces gain EXP from taking/mitigating damage and accessories gain EXP passively while equipped during active combat
- [ ] **ENG-03**: Equipment levels up from accumulated EXP and grants configurable stat scaling across weapons (damage, crit, use speed, knockback, optional projectile scaling), armor (defense, life/regen), and accessories using diminishing-return scaling tiers and configurable hard caps
- [ ] **ENG-04**: Item EXP, level, and EXP-as-Energy-ready fields persist reliably across saves, chests, reforges, and world reloads via `TagCompound` (`NeedsSaving` skipping untouched items) with strict `maxStack == 1` gating (`AppliesToEntity` + `CanStack`) so v2 Overcharge/Manipulation can extend the schema without save breaks
- [ ] **ENG-05**: All EXP awards, item updates, and combat attributions execute with server authority and synchronize across Multiplayer clients via batched `ModPacket` deltas (4–6 Hz) and `NetSend`/`NetReceive` without dedicated-server crashes (`!Main.dedServ`)
- [ ] **ENG-06**: Dynamic, color-coded item tooltips display current level, EXP progress, and active stat bonuses cleanly in both `en-US` and `pt-BR`
- [ ] **ENG-07**: Cross-mod compatibility hooks use additive `StatModifier` defaults, clamped `UseTimeMultiplier`, `NaN`/`Infinity` guards, `CountsAsClass`, and config-driven item/mod blacklists and overrides so Calamity, Thorium, and other modded items/classes coexist without breaking

### World Progression & Leveled Enemies

- [ ] **WLD-01**: `WorldProgressionSystem` tracks defeated bosses and world progression phases (Pre-Hardmode, Hardmode, Post-Plantera, Post-Moon Lord), persists via world `TagCompound`, synchronizes across Multiplayer, and displays concise world-level notifications (`WorldLevelNotification`)
- [ ] **WLD-02**: `LeveledEnemySystem` assigns and scales enemy levels, max life, damage, and defense based on world progression tier and `ServerConfig` caps/variance — excluding Town NPCs, target dummies, and blacklisted NPCs, with safe clamps for bosses and modded NPCs — and syncs scaled state server-authoritatively to clients
- [ ] **WLD-03**: Defeating leveled enemies awards configurable bonus EXP per enemy level and routes cleanly through the Phase 2 equipment EXP pipeline without dedicated-server crashes (`!Main.dedServ`)

### Dynamic Events, Kill Streaks & Anti-Farm

- [ ] **EVT-01**: Active bosses, invasions (Goblin, Pirate, Martian, etc.), moons, Solar Eclipse, and Lunar Pillars apply configurable, stacking EXP multipliers (with a safe max-multiplier cap) synced to clients
- [ ] **EVT-02**: Chaining kills within a configurable decay window builds a server-tracked **Kill Streak** that boosts EXP gain, resets on timeout or death, and displays live progress on `KillStreakHUD`
- [ ] **EVT-03**: Multi-layer configurable **Anti-Farm** rules block or diminish EXP from statue-spawned NPCs (`NPC.SpawnedFromStatue`), target dummies, friendly critters, and repetitive low-tier/same-mob grinding

### Visual Effects & Sensory Juice

- [ ] **JUC-01**: Leveled equipment displays tier-evolving auras, projectile trails, and inventory slot glow (`PostDrawInInventory` preserving `SpriteBatch` state) using additive PNG textures (no custom HLSL shaders in v1), scaled and throttled by `ClientConfig`
- [ ] **JUC-02**: Combat EXP gains, level-ups, milestones, and kill streaks trigger distinct client-only animations, notifications, particles/orbs, and audio cues (`SoundEngine`) strictly guarded by `!Main.dedServ` and `ClientConfig` toggles
- [ ] **JUC-03**: Runtime detection of **Terraria Overhaul** (`ModLoader.TryGetMod("TerrariaOverhaul", out _)`) governs optional audiovisual coexistence toggles in `ClientConfig` so both mods complement each other cleanly without compile-time coupling or duplicated shake/SFX spam

## v2 Requirements

Deferred to V2 (new content beyond the V1 rewrite of legacy `Common/`). Tracked here and NOT mapped to V1 roadmap phases.

### Overcharge, Instability & Death Consequences

- **OVR-01**: Player can push an equipped item's EXP energy beyond its safe threshold into **Overcharge**, granting escalating power bonuses alongside rising **Instability** (unified under EXP energy with no separate Rune items)
- **OVR-02**: Overcharged and unstable items visibly and audibly communicate their volatility tier in tooltips and gameplay state so the player always knows their current risk level
- **OVR-03**: Dying triggers server-authoritative, config-scaled consequences based on carried energy and instability: kill streak reset, configurable partial EXP/energy bleed, and optional dropping of overcharged gear

### Radioactive Energy Zones

- **RAD-01**: Dying while carrying overcharged/unstable equipment discharges leaked EXP energy on the server, spawning a persistent **Radioactive Energy Zone** at the death site (saved in world `TagCompound` and synced to all clients)
- **RAD-02**: Active Radioactive Energy Zones escalate through multiple timed danger tiers (e.g., 5 tiers over configurable duration) with progressively stronger area debuffs, ambient cues, and hazard intensity
- **RAD-03**: A throttled, bounded local BFS shelter detector evaluates whether each player is protected inside an enclosed house (`Main.wallHouse` + enclosure checks, without calling `WorldGen.CheckRoom`), displaying a clear `SHELTERED` / `EXPOSED` status and countdown on `ZoneWarningHUD`
- **RAD-04**: At the end of the zone's countdown, a lethal final energy explosion kills exposed players (with configurable protection for world spawn and Town NPCs) and clears the zone cleanly across SP and MP

### Active EXP-Energy Manipulation

- **MAN-01**: Player can extract EXP energy from equipment into a shared player energy buffer with configurable efficiency
- **MAN-02**: Player can transfer and infuse stored EXP energy into other equipment via an atomic server-validated `EnergyManagementUI`

### Prestige, World Anomalies, Analytics & Presets

- **PRG-01**: Player can prestige/ascend an item at max level, resetting its level in exchange for a permanent prestige tier and raised energy/overcharge ceiling
- **ANM-01**: Optional world-wide energy anomaly events independent of player death (plus extra enemy empowerment inside Radioactive Energy Zones)
- **ANL-01**: Player can view an in-game energy analytics and progression ledger dashboard UI
- **CMP-01**: Curated default balance/override preset profiles for Calamity and Thorium based on community playtest feedback

## Out of Scope

Explicitly excluded. Documented to prevent scope creep.

| Feature | Reason |
|---------|--------|
| Separate Rune items and socket-slot subsystem | Unified under pure EXP-energy Overcharge & Instability (v2) to maintain theme cohesion and avoid inventory/UI/netcode bloat |
| Legacy `SignatureEquipmentDeluxe` save (`TagCompound`) / `ModConfig` compatibility | Clean greenfield rewrite retiring flawed legacy schemas |
| Character-leveling stat trees / class systems | Progression stays 100% equipment-centric via EXP energy |
| Mandatory crafting-station multi-tier Essence item economies | Avoids inventory clutter and Magic Storage friction |
| Custom HLSL `.fx` / MGCB compiled shaders in v1 | Additive PNG textures avoid FNA/MojoShader cross-platform crashes and CI shader-compiler complexity |
| Compile-time DLL dependency on **Terraria Overhaul** | Keeps headless CI clean and makes Terraria Overhaul strictly optional |
| Local `.NET` / tModLoader compilation in Android Termux+proot | No local `.NET SDK` or tModLoader installed; builds run via GitHub Actions or external machine |

## Traceability

Which phases cover which v1 requirements. Updated after V1/V2 realignment.

| Requirement | Phase | Status |
|-------------|-------|--------|
| FND-01 | Phase 1 | Pending |
| FND-02 | Phase 1 | Pending |
| FND-03 | Phase 1 | Pending |
| FND-04 | Phase 1 | Pending |
| FND-05 | Phase 1 | Pending |
| FND-06 | Phase 1 | Pending |
| FND-07 | Phase 1 | Pending |
| ENG-01 | Phase 2 | Pending |
| ENG-02 | Phase 2 | Pending |
| ENG-03 | Phase 2 | Pending |
| ENG-04 | Phase 2 | Pending |
| ENG-05 | Phase 2 | Pending |
| ENG-06 | Phase 2 | Pending |
| ENG-07 | Phase 2 | Pending |
| WLD-01 | Phase 3 | Pending |
| WLD-02 | Phase 3 | Pending |
| WLD-03 | Phase 3 | Pending |
| EVT-01 | Phase 4 | Pending |
| EVT-02 | Phase 4 | Pending |
| EVT-03 | Phase 4 | Pending |
| JUC-01 | Phase 5 | Pending |
| JUC-02 | Phase 5 | Pending |
| JUC-03 | Phase 5 | Pending |

**Coverage:**
- v1 requirements: 23 total
- Mapped to phases: 23
- Unmapped: 0 ✓

---
*Requirements defined: 2026-12-23*
*Last updated: 2026-12-23 after V1/V2 realignment & Phase 1 context*
