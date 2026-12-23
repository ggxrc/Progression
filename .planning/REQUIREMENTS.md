# Requirements: Progression

**Defined:** 2026-12-23
**Core Value:** Treat XP as a kinetic, manipulable energetic element that empowers equipment through rewarding growth, high-risk overcharge, and unmistakable sensory juice — playable cleanly from early game to Moon Lord in both Singleplayer and Multiplayer.

## v1 Requirements

Requirements for initial release (v1). Each maps to exactly one roadmap phase.

### Foundation, CI & Configuration

- [ ] **FND-01**: Repository builds cleanly as a single tModLoader 1.4.4 (`.NET 8.0`) mod (`Progression.csproj`, `Progression.sln`, `build.txt`) with legacy `Common/`, duplicate `SignatureEquipmentDeluxe.csproj`, and `.disabled` files retired
- [ ] **FND-02**: GitHub Actions CI workflow (`.github/workflows/build.yml` on `windows-latest`, `.NET 8.0`) compiles `Progression.tmod` headlessly via `tModLoader.dll -build` on push/PR and uploads the built artifact
- [ ] **FND-03**: Server-side `ModConfig` modules (`ConfigScope.ServerSide`) allow hosts/players to configure XP rates, scaling caps, overcharge thresholds, death penalties, radioactive zones, events, anti-farm, and item/mod blacklists & overrides
- [ ] **FND-04**: Server-side `ModConfig` includes one-click difficulty presets (`Casual`, `Balanced`, `Hardcore`) that apply cohesive punishment and risk-reward profiles while remaining individually customizable
- [ ] **FND-05**: Client-side `ModConfig` (`ConfigScope.ClientSide`) lets each player independently toggle and tune juice effects (particle density, auras, trails, inventory glow, SFX, screen shake/flash) and HUD/tooltip verbosity
- [ ] **FND-06**: All user-facing strings (tooltips, UI labels, config headers/descriptions, warnings, commands) are localized in `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson` with verified key parity
- [ ] **FND-07**: Admin/debug chat commands (`/prog`) allow testers to inspect and manipulate item XP/energy/overcharge, spawn/clear radioactive zones, and verify multiplayer sync during external playtesting

### Core XP-as-Energy & Equipment Progression

- [ ] **ENG-01**: Weapons gain XP energy naturally from dealing damage and killing enemies across melee, ranged, magic, summon, and modded `DamageClass` types, with projectile and minion hits attributed via `GlobalProjectile.OnSpawn` (`IEntitySource` + parent chains)
- [ ] **ENG-02**: Armor pieces gain XP energy from taking/mitigating damage and accessories gain XP energy passively while equipped during active combat
- [ ] **ENG-03**: Equipment levels up from accumulated XP energy and grants configurable stat scaling across weapons (damage, crit, use speed, knockback, optional projectile scaling), armor (defense, life/regen), and accessories using diminishing-return scaling tiers and configurable hard caps
- [ ] **ENG-04**: Item XP, level, energy, and overcharge state persist reliably across saves, chests, reforges, and world reloads via `TagCompound` (`NeedsSaving` skipping untouched items) with strict `maxStack == 1` gating (`AppliesToEntity` + `CanStack`) to prevent duplication or data loss
- [ ] **ENG-05**: All XP awards, item energy updates, and combat attributions execute with server authority and synchronize across Multiplayer clients via batched `ModPacket` deltas (4–6 Hz) and `NetSend`/`NetReceive` without dedicated-server crashes (`!Main.dedServ`)
- [ ] **ENG-06**: Dynamic, color-coded item tooltips display current level, XP energy progress, energy/overcharge state, and active stat bonuses cleanly in both `en-US` and `pt-BR`
- [ ] **ENG-07**: Cross-mod compatibility hooks use additive `StatModifier` defaults, clamped `UseTimeMultiplier`, `NaN`/`Infinity` guards, `CountsAsClass`, and config-driven item/mod blacklists and overrides so Calamity and Thorium weapons/classes coexist without breaking

### Overcharge, Instability & Death Consequences

- [ ] **OVR-01**: Player can push an equipped item's XP energy beyond its safe threshold into **Overcharge**, granting escalating power bonuses alongside rising **Instability** (unified under XP energy with no separate Rune items)
- [ ] **OVR-02**: Overcharged and unstable items visibly and audibly communicate their volatility tier in tooltips and gameplay state so the player always knows their current risk level
- [ ] **OVR-03**: Dying triggers server-authoritative, config-scaled consequences based on carried energy and instability: kill streak reset, configurable partial XP/energy bleed, and optional dropping of overcharged gear

### Radioactive Energy Zones

- [ ] **RAD-01**: Dying while carrying overcharged/unstable equipment discharges leaked XP energy on the server, spawning a persistent **Radioactive Energy Zone** at the death site (saved in world `TagCompound` and synced to all clients)
- [ ] **RAD-02**: Active Radioactive Energy Zones escalate through multiple timed danger tiers (e.g., 5 tiers over configurable duration) with progressively stronger area debuffs, ambient cues, and hazard intensity
- [ ] **RAD-03**: A throttled, bounded local BFS shelter detector evaluates whether each player is protected inside an enclosed house (`Main.wallHouse` + enclosure checks, without calling `WorldGen.CheckRoom`), displaying a clear `SHELTERED` / `EXPOSED` status and countdown on `ZoneWarningHUD`
- [ ] **RAD-04**: At the end of the zone's countdown, a lethal final energy explosion kills exposed players (with configurable protection for world spawn and Town NPCs) and clears the zone cleanly across SP and MP

### Dynamic Events, Kill Streaks & Anti-Farm

- [ ] **EVT-01**: Active bosses, invasions (Goblin, Pirate, Martian, etc.), moons, Solar Eclipse, and Lunar Pillars apply configurable, stacking XP-energy multipliers (with a safe max-multiplier cap) synced to clients
- [ ] **EVT-02**: Chaining kills within a configurable decay window builds a server-tracked **Kill Streak** that boosts XP-energy gain, resets on timeout or death, and displays live progress on `KillStreakHUD`
- [ ] **EVT-03**: Multi-layer configurable **Anti-Farm** rules block or diminish XP energy from statue-spawned NPCs (`NPC.SpawnedFromStatue`), target dummies, friendly critters, and repetitive low-tier/same-mob grinding

### Full Sensory Juice Package

- [ ] **JUC-01**: Combat XP gains spawn client-only flowing energy particles/orbs from enemies toward the player/item, scaled and throttled by `ClientConfig` particle density caps
- [ ] **JUC-02**: Leveled and overcharged items display tier-evolving visual auras, projectile trails, and inventory slot glow (`PostDrawInInventory` preserving `SpriteBatch` state) using additive PNG textures (no custom HLSL shaders in v1)
- [ ] **JUC-03**: Level-up, milestone, kill streak, overcharge threshold, and radioactive zone events trigger distinct client-only audio cues (`SoundEngine`), animations/bursts, and subtle tactile feedback (`PunchCameraModifier` with `uniqueIdentity` and optional flash), strictly guarded by `!Main.dedServ` and `ClientConfig` toggles

## v2 Requirements

Deferred to a future milestone. Tracked here but NOT mapped to v1 roadmap phases.

### Active Energy Manipulation

- **MAN-01**: Player can extract XP energy from equipment into a shared player energy buffer with configurable efficiency
- **MAN-02**: Player can transfer and infuse stored XP energy into other equipment via an atomic server-validated `EnergyManagementUI`

### Prestige & World Enemy Scaling

- **PRG-01**: Player can prestige/ascend an item at max level, resetting its level in exchange for a permanent prestige tier and raised energy/overcharge ceiling
- **WLD-01**: Enemies scale dynamically with world progression milestones (Bosses, Hardmode, Plantera, Moon Lord) and receive extra empowerment inside Radioactive Energy Zones (with boss/modded-NPC safety clamps)
- **WLD-02**: Optional world-wide energy anomaly events independent of player death

### Analytics & Curated Modpack Presets

- **ANL-01**: Player can view an in-game energy analytics and progression ledger dashboard UI
- **CMP-01**: Curated default balance/override preset profiles for Calamity and Thorium based on community playtest feedback

## Out of Scope

Explicitly excluded. Documented to prevent scope creep.

| Feature | Reason |
|---------|--------|
| Separate Rune items and socket-slot subsystem | Unified under pure XP-energy Overcharge & Instability to maintain theme cohesion and avoid inventory/UI/netcode bloat |
| Legacy `SignatureEquipmentDeluxe` save (`TagCompound`) / `ModConfig` compatibility | Clean greenfield rewrite retiring flawed legacy schemas |
| Character-leveling stat trees / class systems | Progression stays 100% equipment-centric via XP energy |
| Mandatory crafting-station multi-tier Essence item economies | Avoids inventory clutter and Magic Storage friction |
| Custom HLSL `.fx` / MGCB compiled shaders in v1 | Additive PNG textures avoid FNA/MojoShader cross-platform crashes and CI shader-compiler complexity |
| Local `.NET` / tModLoader compilation in Android Termux+proot | No local `.NET SDK` or tModLoader installed; builds run via GitHub Actions or external machine |

## Traceability

Which phases cover which v1 requirements. Updated during roadmap creation.

| Requirement | Phase | Status |
|-------------|-------|--------|
| FND-01 | Pending | Pending |
| FND-02 | Pending | Pending |
| FND-03 | Pending | Pending |
| FND-04 | Pending | Pending |
| FND-05 | Pending | Pending |
| FND-06 | Pending | Pending |
| FND-07 | Pending | Pending |
| ENG-01 | Pending | Pending |
| ENG-02 | Pending | Pending |
| ENG-03 | Pending | Pending |
| ENG-04 | Pending | Pending |
| ENG-05 | Pending | Pending |
| ENG-06 | Pending | Pending |
| ENG-07 | Pending | Pending |
| OVR-01 | Pending | Pending |
| OVR-02 | Pending | Pending |
| OVR-03 | Pending | Pending |
| RAD-01 | Pending | Pending |
| RAD-02 | Pending | Pending |
| RAD-03 | Pending | Pending |
| RAD-04 | Pending | Pending |
| EVT-01 | Pending | Pending |
| EVT-02 | Pending | Pending |
| EVT-03 | Pending | Pending |
| JUC-01 | Pending | Pending |
| JUC-02 | Pending | Pending |
| JUC-03 | Pending | Pending |

**Coverage:**
- v1 requirements: 27 total
- Mapped to phases: 0
- Unmapped: 27 ⚠️

---
*Requirements defined: 2026-12-23*
*Last updated: 2026-12-23 after initial definition*
