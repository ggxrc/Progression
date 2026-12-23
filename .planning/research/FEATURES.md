# Feature Research

**Domain:** Terraria 1.4.4.x / tModLoader equipment progression & energetic XP RPG mod
**Researched:** 2026-12-23
**Confidence:** HIGH

## Feature Landscape

### Table Stakes (Users Expect These)

Features users assume exist in any Terraria equipment progression mod. Missing these = mod feels broken or incomplete, especially in SP+MP or alongside Calamity/Thorium.

| Feature | Why Expected | Complexity | Notes |
|---------|--------------|------------|-------|
| **Natural Use-Based Equipment XP** | Core convention established by *Signature Equipment*, *Weapon Enchantments*, and *Another RPG Mod*: weapons gain XP from dealing damage/kills, armor from taking damage, accessories passively while equipped during combat. | MEDIUM | Must support melee, ranged, magic, summon, and modded damage classes cleanly via `GlobalItem` + `GlobalProjectile` attribution so minions/projectiles credit the originating weapon. |
| **Deep Item Levels & Scalable Stats** | Players expect visible power growth across Weapons (damage, crit, use speed, knockback, optional size/projectile scaling), Armor (defense, damage reduction, regen, move speed), and Accessories (stat/utility scaling). | MEDIUM | Use tiered scaling curves (`ScalingTier`-style diminishing returns) and configurable **hard caps** to avoid integer overflow or game-breaking late-game multipliers in Calamity/Thorium. |
| **Prestige / Ascension Loop** | Established by *Another RPG Mod* ("ascend" at level cap): resetting item level at cap in exchange for a prestige tier and permanent multiplier/energy ceiling keeps progression rewarding from early game to Moon Lord. | LOW | Ties naturally into the XP-as-energy theme: prestige raises the item's *Energy Capacity* and *Overcharge Ceiling*. |
| **Reliable Persistence (`TagCompound` + `NetSend`/`NetReceive`)** | Players expect leveled items to keep their XP, level, prestige, and energy state across world reloads, chests, piggy banks, Magic Storage, reforges, and multiplayer transfers. | HIGH | Requires careful `GlobalItem` instancing (`InstancePerEntity`), safe `Clone`, `SaveData`/`LoadData`, and `NetSend`/`NetReceive`. Zero reliance on legacy `SignatureEquipmentDeluxe` save formats. |
| **Dynamic Item Tooltips & Minimal HUD** | Players need immediate readability: level, XP bar/percentage, energy state (Safe / Charged / Overcharged / Unstable), prestige tier, active stat bonuses, and active multipliers/streak without cluttering the screen. | LOW | Guard all drawing/UI with `!Main.dedServ`. Keep tooltips concise and color-coded to energy state. |
| **Item Overrides, Mod/Item Blacklists & Stacking Safety** | Essential for cross-mod stability with Calamity, Thorium, and stacking QoL mods; prevents broken scaling on gimmicky/scripted weapons, quest items, or stackable consumables/bags. | LOW | Expose config-driven blacklists (by item ID or mod name) and explicit per-item stat overrides. Never mutate `Item.maxStack` or attach per-entity XP data to stackable items (`maxStack > 1`). |
| **Synchronized Singleplayer + Multiplayer Netcode** | Co-op tModLoader players immediately abandon mods that desync item levels, duplicate energy, or crash dedicated servers. | HIGH | Server-authoritative XP awards, energy transfers, death hazards, zone progression, and event multipliers via `ModPacket`. All client FX/audio/UI gated behind `!Main.dedServ`. |
| **Modular `ModConfig` (Server + Client Split)** | Standard in tModLoader progression mods: players want to dial pacing from casual/no-punishment to hardcore, and independently toggle heavy visuals/audio for performance. | MEDIUM | Split into `ServerConfig` (`ConfigScope.ServerSide`) for XP/scaling/overcharge/zones/anti-farm/events and `ClientConfig` (`ConfigScope.ClientSide`) for particles, screen shake, flash, HUD layout, and tooltip verbosity. |
| **Localization (`en-US` + `pt-BR`)** | Expected for polished tModLoader mods and required by project scope. | LOW | Keep all UI labels, tooltips, config headers, chat announcements, and zone warnings in `.hjson` localization keys from day one. |

### Differentiators (Competitive Advantage)

Features that set `Progression` apart from *Signature Equipment*, *Weapon Enchantments*, and *Another RPG Mod*, all unified under the **XP-as-tangible-energy** core value.

| Feature | Value Proposition | Complexity | Notes |
|---------|-------------------|------------|-------|
| **Hybrid XP-as-Energy Manipulation (Extract / Transfer / Infuse)** | Unlike *Signature Equipment* (locked to the item) or *Weapon Enchantments* (requires separate Crafting Table + Essence currency items), players directly manipulate raw XP energy: **Extract** from old gear, **Transfer** between items, and **Infuse** into new favorites with minimal friction. | HIGH | Eliminates dead grinding when upgrading tiers while preserving the emotional loop of "carrying forward your weapon's energy." Include configurable transfer efficiency (e.g., 70–100%) to prevent trivial exploits. |
| **Energy Overcharge & Instability Risk-Reward** | Replaces separate Rune/enchantment socket bloat with a cohesive high-stakes mechanic: pushing an item's XP energy past its safe capacity grants dramatic power spikes alongside growing **Instability** (volatile stat swings, visual crackling, higher risk on death). | HIGH | Cleanly unifies power fantasy and punishment in one resource (`Energy` / `OverchargeRatio`). Players can intentionally run safe, charged, or dangerously overcharged builds. |
| **Meaningful Death Consequences (Overcharge-Scaled)** | Dying is rarely meaningful in Terraria leveling mods. Here, death scales with carried energy/instability: kill streak reset, partial XP/energy bleed, option to drop overcharged gear, and risk of triggering a catastrophic energy leak. | MEDIUM | Fully configurable via `ServerConfig` so casual players can disable harsh losses while hardcore players get high-tension stakes. |
| **Escalating Radioactive Energy Zones (Multi-Tier + Final Explosion)** | Signature spectacle mechanic: dying with overcharged/unstable gear spawns a persistent world hazard zone where leaked XP energy mutates the area across escalating tiers — empowering nearby enemies and culminating in a dramatic lethal final explosion requiring shelter/evacuation. | HIGH | Track active zones in `ModSystem` (synced to clients, persisted in world `TagCompound`). Telegraph tiers clearly with ambient radiation particles, geiger/hum audio cues, countdown/HUD warnings, and distinct safe-shelter logic. |
| **Leveled Enemies (World-Progression Scaled)** | Counterbalances player equipment power creep so progression remains challenging from early game to Moon Lord, plus synergizes with Radioactive Zones which further empower/mutate local enemies. | MEDIUM | Scale HP, damage, and XP yield based on world progression flags (Bosses defeated, Hardmode, Plantera, Moon Lord) and proximity to Radioactive Zones. Include blacklists/boss scaling clamps to avoid breaking Calamity/Thorium boss fights. |
| **Dynamic Events & Stacking XP Multipliers** | Rewards fighting during high-intensity moments: Blood Moon, Goblin/Pirate/Martian invasions, Solar Eclipse, Lunar Pillars, and Boss fights grant stacking energy XP multipliers with clear HUD feedback. | LOW | Uses `XPMultiplierTier`-style calculation stacking safely with event flags and capped maximum multiplier to prevent exponential runaway. |
| **Sequential Kill Streaks** | Creates fast, kinetic combat flow: chaining kills within a decay window builds escalating XP-energy gain (and subtle visual energy intensity). Dying or letting the timer expire resets the streak. | LOW | Synced server-side per player with client-side HUD pulse and pitch-rising audio cue. |
| **Configurable Anti-Farm Protections** | Prevents AFK statue farms, target dummies, and trivial low-tier mob grinding from breaking the economy (especially critical when XP energy is transferable/overchargeable). | MEDIUM | Multi-layered checks: ignore statue-spawned NPCs (`NPC.SpawnedFromStatue`), target dummies/friendly critters, diminishing returns on repeated same-NPC kills or kills far below player/item tier, all toggleable in `ServerConfig`. |
| **Full Sensory Juice Package** | Most leveling mods are dry spreadsheet numbers. `Progression` makes XP energy *feel* alive: flowing energy particles/orbs from kills to equipped gear, tier-evolving auras and projectile trails, inventory slot glow by energy/overcharge tier, level-up/prestige animations & sounds, subtle screen shake/flash, and radioactive zone distortion/ambience. | HIGH | Strictly client-side (`!Main.dedServ`) with granular performance/intensity toggles in `ClientConfig` (particle density, aura toggle, screen shake/flash toggle). |

### Anti-Features (Commonly Requested, Often Problematic)

Features that seem appealing in RPG/leveling mods but undermine theme cohesion, create maintenance/compatibility nightmares, or are explicitly out of scope per `PROJECT.md`.

| Anti-Feature | Why Requested | Why Problematic | Alternative |
|--------------|---------------|-----------------|-------------|
| **Separate Rune Items & Socket Slot Subsystem** | Players familiar with *Weapon Enchantments* or ARPGs often ask for socketable runes/gems for extra customization. | Fragments the design into two competing progression systems, adds inventory/UI/netcode bloat, creates save-data complexity, and dilutes the core XP-as-energy identity (explicitly Out of Scope in `PROJECT.md`). | Unify all risk-reward modifiers directly inside **Energy Overcharge & Instability** — higher charge = stronger volatile power spike with escalating hazard risk. |
| **Legacy `SignatureEquipmentDeluxe` Save Compatibility** | Users upgrading from old attempts may ask for automatic migration of old `TagCompound` data or configs. | Legacy `Signature*` architecture and configs were retired due to accumulated errors. Supporting migration layers locks in flawed schemas and bloats a clean greenfield rewrite (Out of Scope in `PROJECT.md`). | Start with a clean, versioned `TagCompound` schema under `Progression` with clear naming and forward-compatible migration hooks for *future* v1.x+ updates only. |
| **Bloat That Breaks Calamity / Thorium** | Trying to deeply patch or hard-code custom mechanics for thousands of modded weapons, damage classes, or custom boss AI. | Causes maintenance hell, desyncs, integer overflows on Calamity endgame numbers, and broken boss balance (documented pain point of older weapon leveling mods). | Use non-destructive `GlobalItem`/`GlobalNPC` hooks, safe diminishing-return scaling + hard caps, and expose config-driven **item/mod blacklists and overrides** so pack authors can tune compatibility cleanly. |
| **Unrestricted `maxStack` / Consumable / Accessory-Slot Overrides** | Players sometimes ask to let potions, ammo, or stacked throwables level up, or to add extra equipment/enchantment slots. | Triggers notorious duplication bugs with *Max Stack Plus* / *Magic Storage*, loses per-item NBT data on stack merge, and conflicts with modded UI/slot packs. | Restrict leveling/energy strictly to non-stackable equipment (`maxStack == 1`: weapons, armor, accessories); exclude consumables, ammo, bags, and quest items. |
| **Character-Leveling Stat Trees / Class Systems** | Traditional RPG players ask for Strength/Agility/Mage skill trees alongside item leveling. | Duplicates scope already served well by *Another RPG Mod* / *Experience & Classes*, shifts focus away from equipment as energetic conduits, and doubles balance complexity. | Keep progression 100% **equipment-centric via XP energy**; players can pair `Progression` with lightweight character mods if they want both. |
| **Dedicated Mandatory Crafting-Station Economy (Ore Recycling / Multi-Tier Essences)** | *Weapon Enchantments* converts old gear into 5 tiers of Essence items + ores inside a special table. | Adds heavy item clutter, forces constant trips to a station, and duplicates *Magic Storage* / coin-farming loops. | Allow streamlined energy manipulation (**Extract / Transfer / Infuse**) directly via clean mod UI/keybind with zero item-tier clutter. |
| **Always-On Mandatory Visual Overload** | Heavy full-screen shaders, unthrottled particles, and constant screen shake for "maximum juice." | Tanks FPS during bullet-hell bosses (especially Calamity/Infernum) and causes accessibility/photosensitivity issues. | Gate every visual/audio effect behind `ClientConfig` toggles and density caps, with a lightweight "low-FX / performance" preset. |

## Feature Dependencies

```
[Clean tModLoader 1.4.4 Foundation + Server/Client ModConfig + Localization]
    └──requires──> [GlobalItem XP/Energy State + Persistence + NetSync]
                       ├──requires──> [Natural Use-Based XP Gain]
                       │                  ├──requires──> [Dynamic Events & Stacking Multipliers]
                       │                  ├──requires──> [Sequential Kill Streaks]
                       │                  └──requires──> [Anti-Farm Protections]
                       ├──requires──> [Deep Levels, Scaling Tiers, Hard Caps & Prestige]
                       │                  └──requires──> [Item Overrides, Blacklists & Stacking Safety]
                       ├──requires──> [Hybrid XP-as-Energy Manipulation (Extract/Transfer/Infuse)]
                       └──requires──> [Energy Overcharge & Instability]
                                          └──requires──> [Death Consequences (Overcharge-Scaled)]
                                                             └──requires──> [Escalating Radioactive Zones + Final Explosion]
                                                                                └──enhances──> [Leveled Enemies (World Progression + Zone Empowered)]

[Dynamic HUD & Tooltips] ──enhances──> [Levels / Energy / Overcharge / Streaks / Events / Zones]
[Full Sensory Juice Package] ──enhances──> [Use-Based XP / Overcharge / Prestige / Streaks / Radioactive Zones]
```

### Dependency Notes

- **Persistence + NetSync requires Clean Foundation:** Every item state field (`XP`, `Level`, `Prestige`, `Energy`, `Instability`) must have a single canonical data model with `TagCompound` save/load and `NetSend`/`NetReceive` before gameplay systems write to it.
- **Hybrid Energy Manipulation requires GlobalItem XP/Energy State:** Extract/transfer/infuse simply mutates the same server-validated energy pool rather than spawning separate Essence items.
- **Overcharge & Instability requires Levels/Energy Capacity:** Safe energy ceilings are derived from item level and prestige; overcharge is defined relative to that ceiling.
- **Radioactive Zones requires Overcharge Death Consequences:** Zones spawn when death discharges unstable/overcharged energy into the world; the hazard scales with the discharged energy tier.
- **Leveled Enemies enhances Radioactive Zones:** World-progression enemy scaling shares the same `GlobalNPC` stat-scaling pipeline that Radioactive Zones use to empower nearby enemies.
- **Sensory Juice & HUD enhance everything but block nothing:** Visual/audio hooks consume read-only snapshots of energy/streak/zone state behind `!Main.dedServ`, keeping simulation and presentation cleanly decoupled.
- **Anti-Farm conflicts with Uncapped Transferable XP:** Without statue/dummy/diminishing-return checks, hybrid energy extraction turns AFK farms into infinite instant overcharge on any weapon.

## MVP Definition

### Launch With (v1 — Complete Early-Game to Moon-Lord Loop per `PROJECT.md`)

`PROJECT.md` explicitly targets a **full playable early-game-to-Moon-Lord v1** across all chosen pillars. Scoping cleanly without bloat means launching with tight, cohesive implementations of every core pillar:

- [ ] Clean greenfield `Progression` tModLoader 1.4.4 (.NET 8) project with GitHub Actions CI build verification and `en-US` + `pt-BR` localization
- [ ] `GlobalItem` XP/energy data model (`XP`, `Level`, `Prestige`, `Energy`, `Instability`) with `TagCompound` persistence, `NetSend`/`NetReceive`, stacking safety, and item/mod blacklists & overrides
- [ ] Natural use-based XP gain (weapons, armor, accessories, projectile attribution) + tiered scaling curves, hard caps, and prestige/ascension
- [ ] Hybrid XP-as-Energy manipulation (Extract / Transfer / Infuse) with configurable efficiency and server-authoritative `ModPacket` sync
- [ ] Energy Overcharge & Instability risk-reward + configurable death consequences (streak reset, energy bleed, gear drop toggle)
- [ ] Multi-tier escalating Radioactive Energy Zones with empowered enemies, shelter-required final explosion, and world persistence/sync
- [ ] Leveled Enemies (world-progression scaling + zone empowerment) with boss/modded-NPC safety clamps
- [ ] Dynamic Events multipliers, Sequential Kill Streaks, and configurable Anti-Farm protections (statue/dummy/diminishing returns)
- [ ] Full Sensory Juice Package (energy orbs/particles, tier auras/trails, inventory glow, level-up/milestone VFX & SFX, screen shake/flash) + clean HUD/tooltips — all `!Main.dedServ` safe with `ClientConfig` toggles
- [ ] Modular `ServerConfig` + `ClientConfig` (including casual-to-hardcore preset tuning)

### Add After Validation (v1.x)

- [ ] Fine-tuned balance presets specifically curated after real Calamity / Thorium community playthrough feedback
- [ ] Additional optional energy infusion visual themes or dye-compatible aura customization
- [ ] Expanded mod-pack compatibility preset list (e.g., default override/blacklist profiles for popular overhaul mods)

### Future Consideration (v2+)

- [ ] Optional world-wide energy anomaly events independent of player death (defer until core death-spawned Radioactive Zones are thoroughly balanced in MP)
- [ ] In-game progression analytics / energy ledger UI (nice-to-have dashboard; tooltips + compact HUD are sufficient for v1)

## Feature Prioritization Matrix

| Feature | User Value | Implementation Cost | Priority |
|---------|------------|---------------------|----------|
| Clean foundation + `GlobalItem` XP/energy persistence + MP sync | HIGH | HIGH | P1 |
| Natural use-based XP + scaling tiers + hard caps + prestige | HIGH | MEDIUM | P1 |
| Modular `ServerConfig` / `ClientConfig` + `en-US` / `pt-BR` | HIGH | MEDIUM | P1 |
| Dynamic tooltips & compact energy HUD | HIGH | LOW | P1 |
| Item/mod blacklists, overrides & stacking safety | HIGH | LOW | P1 |
| Hybrid XP-as-Energy manipulation (Extract / Transfer / Infuse) | HIGH | HIGH | P1 |
| Energy Overcharge & Instability + Death Consequences | HIGH | HIGH | P1 |
| Anti-Farm protections (statue/dummy/diminishing returns) | HIGH | MEDIUM | P1 |
| Escalating Radioactive Energy Zones + final explosion | HIGH | HIGH | P1 |
| Leveled Enemies (world progression + zone empowerment) | HIGH | MEDIUM | P1 |
| Dynamic Events multipliers & Sequential Kill Streaks | MEDIUM | LOW | P1 |
| Full Sensory Juice Package (particles, auras, trails, glow, SFX, shake) | HIGH | HIGH | P1 |
| Curated Calamity/Thorium balance presets | MEDIUM | LOW | P2 |
| Customizable aura color/dye integration | LOW | MEDIUM | P3 |
| Energy analytics/ledger dashboard UI | LOW | MEDIUM | P3 |

**Priority key:**
- P1: Must have for launch (v1 complete loop)
- P2: Should have, add after initial playtest validation
- P3: Nice to have, future consideration

## Competitor Feature Analysis

| Feature | Signature Equipment | Weapon Enchantments | Another RPG Mod (AnRPG) | Our Approach (`Progression`) |
|---------|---------------------|---------------------|-------------------------|------------------------------|
| **Core Loop** | Passive use-based item leveling | Item XP + Enchanting Table + socketed Enchantments | Damage-based weapon/armor XP + character RPG + rarities | Hybrid **XP-as-Energy**: natural use absorption + direct Extract/Transfer/Infuse |
| **Gear Transition** | Start over or keep old weapon scaled up | Offer old item into Essence/Ores + Infuse | Keep weapon/armor, ascend at cap | Direct XP-energy Extract/Transfer/Infuse with configurable efficiency (no item clutter) |
| **Risk-Reward / High Stakes** | Minimal (pure power creep) | Difficulty presets (50% / 25% power) | Random rarity rolls, world scaling | **Energy Overcharge & Instability** + overcharge-scaled death consequences |
| **World Hazards** | None | None | Scaled world enemies | **Escalating Radioactive Energy Zones** spawned by unstable deaths, culminating in shelter-required lethal explosion |
| **Customization Subsystem** | Config-only scaling sliders | Separate socketed Enchantment items & Power Boosters | Skill trees & ascension points | Unified pure energy system (**no Rune/socket items**); modular `ModConfig` controls everything |
| **Enemy Scaling & Events** | None | None | Yes (leveled mobs) | Leveled enemies (world + zone) + stacking event XP multipliers + kill streaks |
| **Anti-Farm** | Basic config toggles | Limited | Basic | Multi-layer (statue, dummy, critter, diminishing returns, tier gap) all configurable |
| **Sensory Juice** | Minimal (text/stats) | Minimal (table UI/tooltips) | Minimal (RPG text/bars) | Full juice: energy orbs, evolving auras/trails, inventory glow, VFX/SFX, screen shake/flash (all toggleable) |
| **Cross-Mod Safety** | Good (config scaling) | Moderate (UI/table/item complexity) | Moderate (heavy RPG hooks/rarities) | Non-destructive `GlobalItem`/`GlobalNPC`, hard caps, blacklists/overrides, strict `maxStack == 1` guard |

## Sources

- [Signature Equipment (Steam Workshop)](https://steamcommunity.com/workshop/filedetails/?id=2823892284) — use-based weapon/armor/accessory leveling, deep scaling config, Calamity/Infernum viability (via web search summary)
- [Weapon Enchantments (GitHub / Steam Workshop / Wiki)](https://github.com/andro951/WeaponEnchantments) — item XP, Offering/Essence extraction, Infusion, Enchantment Capacity, Expert/Master config presets (via web search summary)
- [Another RPG Mod (Terraria Community Forums / Steam Workshop)](https://forums.terraria.org/index.php?threads/another-rpg-mod.71369/) — damage-dealt/taken item XP, cap ascension, leveled enemies, rarities (via web search summary)
- tModLoader / Calamity / Thorium compatibility community reports — `GlobalItem` scaling overflows, custom damage classes, `maxStack` duplication bugs with `Magic Storage` and custom loot bags (via web search summary)
- Internal project specification: `/root/repo/Progression/.planning/PROJECT.md`

---
*Feature research for: Terraria 1.4.4.x / tModLoader equipment progression & energetic XP mod (`Progression`)*
*Researched: 2026-12-23*
