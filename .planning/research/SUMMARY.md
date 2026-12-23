# Project Research Summary

**Project:** Progression
**Domain:** Terraria 1.4.4.x / tModLoader (.NET 8.0 / C#) equipment progression & energetic XP risk-reward mod (clean greenfield rewrite)
**Researched:** 2026-12-23
**Confidence:** MEDIUM-HIGH

## Executive Summary

**Progression** is a clean greenfield tModLoader 1.4.4 (.NET 8.0) mod that reframes equipment leveling around **XP as a tangible, manipulable energy resource**. Players absorb energy naturally through combat (weapons, armor, accessories) and actively extract, transfer, infuse, and overcharge it between gear, trading safety for volatile power spikes that can trigger death consequences and multi-tier escalating radioactive zones. The mod targets a full early-game-to-Moon-Lord loop in both Singleplayer and synchronized Multiplayer, coexisting cleanly with major content mods (Calamity, Thorium) and shipping with full `en-US` / `pt-BR` localization and modular `ModConfig` controls.

Experts build this class of tModLoader mod as a **strictly layered, server-authoritative system** using only canonical tModLoader 1.4.4 APIs: `GlobalItem` (`InstancePerEntity`), `GlobalProjectile` (`OnSpawn` attribution snapshots), `GlobalNPC` (server-side `OnKill` and scaling), `ModPlayer`, `ModSystem`, `ModConfig` (split into `ServerSide` and `ClientSide`), `TagCompound` persistence, `ModPacket` via a single typed router, and native `Terraria.UI` + additive PNG `SpriteBatch` textures (avoiding custom HLSL shaders for v1). Because the local Termux/`proot` environment has no `.NET SDK` or tModLoader, **GitHub Actions CI (`windows-latest`, .NET 8.0) executing `dotnet tModLoader.dll -build`** is a mandatory Day-1 gate, and legacy `SignatureEquipmentDeluxe` artifacts (`Common/`, duplicate `.csproj`, `.disabled` files) must be retired immediately after consulting any wanted math formulas.

The primary risks are: (1) **multiplayer desync, packet flooding, and dedicated-server crashes** from unguarded client visuals/audio/UI or `Main.LocalPlayer` access, (2) **silent item XP loss or duplication** from shallow `GlobalItem.Clone`, missing `CanStack`/`NeedsSaving`, or broken `IEntitySource` projectile attribution (minions/sub-projectiles/weapon swaps), (3) **cross-mod scaling blowups** (`StatModifier` multiplicative compounding, unclamped `UseTimeMultiplier`, `NaN` velocities) alongside Calamity/Thorium, and (4) **radioactive zone shelter lag or unfair deaths** from abusing `WorldGen.CheckRoom`. Designing server authority, value-struct `GlobalItem` state, batched delta packets (4–6 Hz), `!Main.dedServ` client isolation, and a bounded local BFS shelter check into Phase 1 prevents expensive retrofits.

## Key Findings

### Recommended Stack

See [STACK.md](./STACK.md) for full details, project file templates, and CI workflow skeleton.

**Core technologies:**
- **tModLoader 1.4.4.x + .NET 8.0 (`net8.0`)**: Canonical runtime and compiler target; `Progression.csproj` imports `..\tModLoader.targets` with zero hardcoded Steam paths and `LangVersion=latest`.
- **`tModLoader.CodeAssist` (`0.1.5`, NuGet)**: Roslyn analyzer catching missing `InstancePerEntity`, obsolete hooks, and tML 1.4.4 pitfalls at compile time with zero runtime overhead.
- **Built-in persistence, config & networking**: `TagCompound` (only non-default state), `ModConfig` split (`ServerSide` for rules/balance/compat, `ClientSide` for FX/HUD/audio), and a single `byte`-enum `ModPacket` router plus `NetSend`/`NetReceive`.
- **Native UI & additive `SpriteBatch` visuals**: `Terraria.UI` (`UIState`/`UserInterface`), `ModifyTooltips`, `Dust`, `SoundEngine.PlaySound`, `PunchCameraModifier` (with `uniqueIdentity`), and additive PNG glow textures — deferring custom HLSL `.fx`/MGCB shaders unless genuinely needed later.
- **HJSON Localization (`en-US` + `pt-BR`)**: Built-in hot-reloadable localization with strict key parity between languages.
- **GitHub Actions (`windows-latest`, `actions/setup-dotnet@v4` `8.0.x`)**: Headless `.tmod` build verification via `tModLoader.dll -build` (required because no local `.NET` toolchain exists in this environment).

### Expected Features

See [FEATURES.md](./FEATURES.md) for the full feature landscape, dependency graph, and competitor comparison.

**Must have (table stakes for v1):**
- Natural use-based equipment XP (weapons, armor, accessories, plus projectile/minion attribution)
- Deep item levels, diminishing-return scaling tiers, hard caps, and prestige/ascension (raising energy capacity)
- Reliable `TagCompound` persistence, `NetSend`/`NetReceive` sync, and strict stacking safety (`maxStack == 1` focus)
- Dynamic, color-coded item tooltips and compact HUD with `!Main.dedServ` safety
- Item/mod blacklists and per-item overrides for Calamity/Thorium compatibility
- Synchronized Singleplayer + Multiplayer netcode with server authority
- Modular `ServerSide` + `ClientSide` `ModConfig` (casual-to-hardcore tuning + FX/performance toggles) and `en-US` / `pt-BR` localization

**Should have (competitive differentiators — all in v1 per `PROJECT.md`):**
- Hybrid XP-as-energy manipulation: **Extract / Transfer / Infuse** directly via UI/keybind with configurable efficiency (no multi-tier Essence item clutter)
- **Energy Overcharge & Instability** risk-reward (unifying high-risk modifiers without a separate Rune/socket subsystem)
- Overcharge-scaled death consequences (streak reset, energy bleed, optional gear drop)
- **Escalating Radioactive Energy Zones** (multi-tier world hazard spawned by unstable deaths, empowering local enemies, culminating in a lethal shelter-required blast)
- Leveled enemies (world-progression + zone empowerment) with boss/modded-NPC safety clamps
- Dynamic event stacking XP multipliers, sequential kill streaks, and configurable multi-layer anti-farm (statues, dummies, critters, diminishing returns)
- Full sensory juice package (flowing energy orbs/particles, tier auras/trails, inventory glow, level-up/prestige VFX & SFX, subtle screen shake/flash) gated by `ClientConfig`

**Defer (v2+ / explicitly out of scope):**
- Separate Rune items / socket slot subsystem (explicitly Out of Scope — unified into Overcharge/Instability)
- Legacy `SignatureEquipmentDeluxe` save compatibility (Out of Scope — clean greenfield schema)
- Curated Calamity/Thorium overhaul preset packs (v1.x after playtest validation)
- World-wide random energy anomalies independent of player death & analytics/ledger dashboard UI (v2+)
- Character stat/class trees, mandatory crafting-station Essence economies, and unthrottled mandatory visual overload (anti-features)

### Architecture Approach

See [ARCHITECTURE.md](./ARCHITECTURE.md) for the layer diagram, folder tree, code patterns, and packet table.

The mod uses a **4-layer, authority-explicit architecture** organized into clean flat folders (`Core/`, `Configs/`, `Net/`, `Items/`, `Projectiles/`, `NPCs/`, `Players/`, `Systems/`, `Commands/`, and `Client/`):

1. **Pure Domain & Config Layer (`Core/`, `Configs/`)**: Pure XP curves, `ScalingCalculator`, `XPMultiplierCalculator`, value structs (`ItemEnergyState`), `CompatRegistry` (one-time `PostSetupContent` ID cache for Calamity/Thorium), and split `ServerSide`/`ClientSide` `ModConfig` classes — zero UI or networking imports.
2. **World Systems & Networking Layer (`Systems/`, `Net/`)**: `PacketRouter` (single `PacketType : byte` enum with symmetric read/write and server validation), `WorldProgressionSystem`, `RadioactiveZoneSystem`, `DynamicEventSystem`, and `AntiFarmSystem`.
3. **tModLoader Entity & Hook Layer (`Items/`, `Projectiles/`, `NPCs/`, `Players/`)**: `EnergyGlobalItem` (value-struct `InstancePerEntity`, `CanStack`, `NeedsSaving`, non-destructive `StatModifier` hooks), `EnergyGlobalProjectile` (`IEntitySource` attribution snapshot), `EnergyGlobalNPC` (server-side `OnKill`, damage contribution tracking, leveled scaling), and `EnergyPlayer` (energy buffer, streaks, death triggers).
4. **Client-Only Presentation Layer (`Client/`)**: All UI panels (`EnergyManagementUI`, `KillStreakHUD`, `ZoneWarningHUD`), particles, auras, trails, inventory glow, and screen-shake/sound feedback — isolated behind `[Autoload(Side = ModSide.Client)]` or `!Main.dedServ`.

### Critical Pitfalls

See [PITFALLS.md](./PITFALLS.md) for the full list, warning signs, and recovery strategies.

1. **`GlobalItem` instancing, shallow `Clone`, stacking dupes & bloat**: Always set `InstancePerEntity => true`, use a flat value struct (no shared mutable refs), filter with `AppliesToEntity`, skip untouched items in `NeedsSaving`, and enforce `CanStack` (block merging non-default items so energy cannot vanish or duplicate).
2. **Multiplayer desync, packet flooding & dedicated-server crashes**: Keep all XP/energy/zone mutations server-authoritative; batch dirty XP deltas at 10–15 ticks (4–6 Hz) instead of packet-per-hit; never touch `Main.LocalPlayer`, `SoundEngine`, `Dust`, `CombatText`, or `UI` outside `!Main.dedServ`; never read `ClientSide` config inside server logic.
3. **Broken `IEntitySource` projectile attribution & `OnKill` server-only quirks**: Snapshot weapon attribution once in `GlobalProjectile.OnSpawn` (handling both `EntitySource_ItemUse` and `EntitySource_Parent` chains for minions/sub-projectiles) without holding stale `Item` references. Track damage contribution server-side for co-op `OnKill` credit and run death bursts strictly on clients.
4. **Cross-mod scaling blowups (Calamity / Thorium)**: Never mutate `item.damage` directly; use additive `StatModifier` defaults with hard caps, clamp `UseTimeMultiplier` (`>= 0.25f`), guard `ModifyShootStats` against `NaN`/`Infinity`, and use `CountsAsClass(...)` / generic hooks so Rogue, Bard, and Healer work cleanly.
5. **Radioactive zone shelter check lag & unfair deaths**: Never call `WorldGen.CheckRoom` in gameplay ticks. Use a self-contained bounded BFS (~400–600 tiles) with local scratch buffers, throttled to every 15–30 ticks, checking enclosure + `Main.wallHouse`, protecting spawn/Town NPCs via config, and displaying a clear `SHELTERED` / `EXPOSED` HUD indicator.
6. **Legacy repo clutter & `.NET 6` CI traps**: MSBuild's default `**/*.cs` glob will compile legacy `Common/` and collide with `SignatureEquipmentDeluxe.csproj` unless retired cleanly in Phase 1; ensure CI uses `.NET 8.0` and strict PascalCase paths.

## Implications for Roadmap

Based on combined dependencies, architecture layers, and pitfall mappings, a **6-phase CI-verifiable vertical roadmap** is recommended. Every phase leaves the repository compiling cleanly on GitHub Actions.

### Phase 1: Foundation, Legacy Cleanup, Configs & CI Pipeline
**Rationale:** Legacy `Common/`, duplicate `.csproj` files, and `.disabled` files actively block clean builds, and netcode/config boundaries must exist before any gameplay hook is written.
**Delivers:** Clean single-project repo (`Progression.csproj`, `Progression.sln`, `build.txt`), GitHub Actions `.NET 8.0` headless build workflow, `Progression.cs`, `Core/Models/` + `Core/Math/` (consulting legacy math formulas read-only before deleting `Common/`), `Core/Compat/CompatRegistry.cs`, modular `ServerSide` + `ClientSide` `ModConfig` splits, `Net/PacketType.cs` + `PacketRouter.cs` scaffold, and base `Localization/` files (with a lightweight local static lint script for syntax/key parity).
**Addresses:** Clean greenfield foundation, modular `ModConfig`, `en-US` / `pt-BR` scaffolding, CI build verification.
**Avoids:** Pitfall 9 (duplicate `.csproj`, `.NET 6` mismatch, casing, `.hjson` drift), Pitfall 4 (config scope split & `!Main.dedServ` conventions), Pitfall 3 (single packet router design).

### Phase 2: Core XP-as-Energy Items, Attribution & MP Sync
**Rationale:** Every progression, manipulation, overcharge, and zone feature depends on a canonical, persisted, net-synced item energy state and reliable combat XP attribution.
**Delivers:** `EnergyGlobalItem` (`InstancePerEntity`, value struct `ItemEnergyState`, `AppliesToEntity`, `CanStack`, `NeedsSaving`, `SaveData`/`LoadData`, `NetSend`/`NetReceive`, safe `StatModifier` hooks), `EnergyGlobalProjectile` (`OnSpawn` `IEntitySource` attribution snapshot including parent chains), `EnergyGlobalNPC` (server-side `OnKill` damage tracking & XP payouts), batched delta sync (`AwardKillXP` / `SyncItemEnergy`), and minimal color-coded dynamic tooltips.
**Uses:** `TagCompound`, `GlobalItem`/`GlobalProjectile`/`GlobalNPC`, `ModPacket`, `StatModifier`.
**Addresses:** Natural use-based XP, persistence, stacking safety, MP sync, dynamic tooltips (baseline).
**Avoids:** Pitfall 1 (instancing/cloning/bloat), Pitfall 2 (stacking data loss/dupes), Pitfall 3 (packet flooding), Pitfall 6 (`IEntitySource` / weapon-swap exploits), Pitfall 7 (`OnKill` server-only).

### Phase 3: Active Energy Manipulation & Equipment Progression Depth
**Rationale:** Completes the core *XP-as-Energy* differentiator loop (Extract / Transfer / Infuse / Overcharge) on top of Phase 2's synced item state, plus deep leveling, prestige, and caps.
**Delivers:** `EnergyPlayer` energy buffer, server-validated atomic `RequestEnergyOp` flow (Extract, Transfer, Infuse, Overcharge with configurable efficiency), scaling tiers, hard caps, prestige/ascension (raising energy capacity), and `Client/UI/EnergyManagementUI.cs` (strictly `!Main.dedServ`).
**Addresses:** Hybrid XP-as-energy manipulation, deep levels & scaling tiers, hard caps, prestige/ascension.
**Avoids:** Pitfall 2 (non-atomic transfer dupes), Pitfall 3 (client-trusted mutations), Pitfall 5 (unclamped `StatModifier` / `UseTimeMultiplier`).

### Phase 4: Overcharge Instability, Death Consequences & Radioactive Zones
**Rationale:** Ties the energy risk-reward loop directly to death penalties and persistent world hazards once overcharge state and server authority are live.
**Delivers:** Instability thresholds and volatile behavior, configurable death consequences (streak reset, energy bleed, optional gear drop) executed server-side in `ModPlayer.Kill`, `RadioactiveZoneSystem` (world `TagCompound` persistence, multi-tier escalation, `SyncZoneState`, final lethal blast with bounded throttled BFS shelter check & optional spawn/town-NPC protection), and `Client/UI/ZoneWarningHUD.cs` (`SHELTERED` / `EXPOSED` badge + countdown).
**Addresses:** Energy Overcharge & Instability, meaningful death consequences, escalating Radioactive Energy Zones + final explosion.
**Avoids:** Pitfall 7 (duplicate MP zone spawns on death), Pitfall 8 (`WorldGen.CheckRoom` lag, 1-wall cheese, unfair/uncommunicated house deaths).

### Phase 5: World Progression, Leveled Enemies, Dynamic Events, Kill Streaks & Anti-Farm
**Rationale:** Balances player power creep from early game to Moon Lord and closes the AFK/statue farming loophole opened by transferable XP energy.
**Delivers:** `WorldProgressionSystem` (boss/Hardmode/Moon Lord phase tracking + `SyncWorldTier`), leveled enemies in `EnergyGlobalNPC` (world-tier + radioactive-zone empowerment with boss/modded clamps), `DynamicEventSystem` (stacking multipliers for bosses, invasions, moons, eclipses, pillars), sequential kill streaks in `EnergyPlayer` + `KillStreakHUD`, and `AntiFarmSystem` (statues, dummies, critters, diminishing returns).
**Addresses:** Leveled enemies, dynamic events & stacking multipliers, kill streaks, configurable anti-farm protections.
**Avoids:** AFK infinite-energy exploits, runaway exponential multipliers, Calamity/Thorium boss breakage.

### Phase 6: Full Sensory Juice Package, Cross-Mod Hardening & Localization Polish
**Rationale:** Sensory effects, polish, and final cross-mod/localization audits build cleanly once every gameplay state and packet signal exists and stays strictly decoupled under `Client/`.
**Delivers:** `EnergyParticleSystem` (flowing XP orbs, level-up/prestige bursts, overcharge sparks, ambient radiation), `AuraAndTrailSystem` (tier-evolving auras & projectile trails), `InventoryGlowDrawer` (`PostDrawInInventory` restoring `SpriteBatch` state), `JuiceFeedbackSystem` (`SoundEngine`, `PunchCameraModifier` with `uniqueIdentity`, screen flash — all throttled & gated by `ClientJuiceConfig` + `!Main.dedServ`), Calamity/Thorium soft-compat overrides check, and complete verified `en-US` + `pt-BR` HJSON parity.
**Addresses:** Full sensory juice package, complete `ClientConfig` toggles, cross-mod polish, localization completeness.
**Avoids:** Pitfall 4 (dedicated-server crashes), Pitfall 5 (Calamity/Thorium edge cases), FPS collapse during bullet-hell bosses / invasions, UX visual overload.

### Phase Ordering Rationale

- **Foundation + CI first (Phase 1)** removes legacy conflicts immediately and establishes a green `.NET 8.0` compilation feedback loop before writing feature code.
- **State + Attribution + Sync before Manipulation (Phase 2 → 3)** guarantees Extract/Transfer/Infuse/Overcharge mutate a single dupe-proof, server-authoritative data model.
- **Overcharge/Death before Zones (Phase 3 → 4)** mirrors the natural runtime dependency: zones spawn from unstable overcharged deaths.
- **World Scaling + Anti-Farm (Phase 5)** shares the `EnergyGlobalNPC` pipeline with Phase 4's zone-empowered enemies and seals economy exploits across Phase 3's transferable energy.
- **Juice & Polish last (Phase 6)** attaches read-only presentation layers to finalized simulation events without ever risking core server stability.

### Research Flags

Phases likely needing deeper research/validation during planning:
- **Phase 1 (GitHub Actions headless `tModLoader.dll -build`):** Exact release-tag pinning and `tModLoader.targets` resolution behavior on `windows-latest` runner is MEDIUM confidence until the first green CI run succeeds. Also confirm single HJSON naming convention (`en-US_Mods.Progression.hjson` vs `en-US.hjson`).
- **Phase 4 (Radioactive Zone shelter BFS & edge cases):** Tune enclosure rules (doors, platforms, hammered blocks, missing wall tolerance, emergency bunker minimum tile count) and Town NPC / spawn protection ergonomics during planning.
- **Phase 6 (Calamity / Thorium cross-mod nuances):** Validate specific post-Moon Lord stat caps, Rogue stackable weapon handling, Bard/Healer damage classes, and minion `ModifyWeaponDamage` refresh quirks on real modpack scenarios.

Phases with standard patterns (skip deep research-phase):
- **Phase 2 (Core `GlobalItem` / `TagCompound` / `ModPacket`):** Well-documented canonical tModLoader 1.4.4 patterns.
- **Phase 3 (Energy Buffer / UI / Prestige):** Standard `ModPlayer`, `ModPacket`, and `Terraria.UI` (`UIState`) patterns.
- **Phase 5 (World Flags, Events, Streaks, Anti-Farm):** Standard `ModSystem` / `GlobalNPC` patterns with straightforward math.

## Confidence Assessment

| Area | Confidence | Notes |
|------|------------|-------|
| Stack | HIGH (APIs) / MEDIUM (CI) | Core tModLoader 1.4.4 / .NET 8.0 APIs and `tModLoader.CodeAssist 0.1.5` verified against official docs & NuGet. Headless GitHub Actions `-build` workflow is standard community pattern but unverified in this repo until first run. |
| Features | HIGH | Clear table-stakes vs differentiator mapping against *Signature Equipment*, *Weapon Enchantments*, and *Another RPG Mod*, tightly aligned with `PROJECT.md` scope and out-of-scope rules. |
| Architecture | MEDIUM-HIGH | Canonical tModLoader 1.4.4 layered separation, `GlobalItem` value-struct pattern, `IEntitySource` attribution, and `PacketRouter` server-authority model are solid; no local `.NET` build verification available in Termux/`proot`. |
| Pitfalls | HIGH (tML core) / MEDIUM (cross-mod & BFS) | Core tML instancing, stacking, networking, `OnKill`, and `!Main.dedServ` pitfalls are well-verified. Calamity/Thorium edge cases and shelter BFS tuning remain moderate until playtested. |

**Overall confidence:** MEDIUM-HIGH

### Gaps to Address

- **First green GitHub Actions CI run:** Local environment has no `.NET SDK` or tModLoader; verify `.github/workflows/build.yml` compiles `Progression.csproj` cleanly (and pin a specific `tModLoader` release tag after first green run) during Phase 1.
- **Localization filename convention mismatch between research docs:** `STACK.md` recommends `Localization/en-US_Mods.Progression.hjson` (without wrapping keys in `Mods: { Progression: { ... } }`), while `PITFALLS.md` mentions `Localization/en-US.hjson` (with `Mods.Progression.*`). Standardize on **one** convention (`en-US_Mods.Progression.hjson` + `pt-BR_Mods.Progression.hjson`, tML 1.4.4 auto-generated style) in Phase 1 and enforce it with a local Python/Node HJSON lint script.
- **Legacy math reference extraction:** Before deleting `Common/` in Phase 1, selectively inspect `ScalingCalculator.cs`, `ScalingTier.cs`, `XPMultiplierTier.cs`, `StatHardCap.cs`, and `SignatureProgressionSystem.cs` for any formulas worth keeping (discarding all legacy structure/naming).
- **Gameplay/balance playtesting & MP testing:** Compile-only CI cannot catch balance feel, Calamity/Thorium endgame overflows, visual clutter in bullet-hell fights, or real dedicated-server latency. Build clean debug/admin `ModCommand`s (`Commands/ProgressionCommands.cs`) and config presets to speed up external playtesting.
- **Minion dynamic `ModifyWeaponDamage` quirk:** Double-check in Phase 2/6 whether summoned minions need spawn-time `DamageScale` snapshot application in `EnergyGlobalProjectile` to reflect weapon level-ups cleanly.

## Sources

### Primary (HIGH confidence)
- [Official tModLoader API Documentation](https://docs.tmodloader.net/) — `GlobalItem`, `ModConfig`, `ModSystem`, `ModPacket`, `TagCompound`, `PunchCameraModifier`, `PostDrawInInventory`, Localization
- [tModLoader GitHub Releases & Wiki](https://github.com/tModLoader/tModLoader/wiki) — `.csproj` / `tModLoader.targets`, `.NET 8.0`, `InstancePerEntity`, `Clone`, `CanStack`, `OnStack`, `AppliesToEntity`, `NeedsSaving`, `IEntitySource`, `GlobalNPC.OnKill`, multiplayer authority
- [NuGet: `tModLoader.CodeAssist` 0.1.5](https://www.nuget.org/packages/tModLoader.CodeAssist/) — analyzer package version
- Project specification: `/root/repo/Progression/.planning/PROJECT.md`

### Secondary (MEDIUM confidence)
- [GitHub Actions headless `tModLoader.dll -build` community patterns](https://github.com/tModLoader/tModLoader/releases) — `windows-latest` + `actions/setup-dotnet@v4` (`8.0.x`) build flow (verify on first repo CI run)
- Competitor mod references: *Signature Equipment* (Steam Workshop), *Weapon Enchantments* (GitHub/Wiki), *Another RPG Mod* (Terraria Community Forums) — feature benchmarking and cross-mod compatibility reports
- Terraria Community Forums — FNA / MojoShader cross-platform shader constraints and Calamity/Thorium `DamageClass` / scaling cap community wisdom

### Tertiary (LOW confidence)
- Exact shelter BFS tuning thresholds (tile cap, wall-house tolerance percentage, emergency bunker sizing) — engineering heuristics to validate during Phase 4 planning and playtesting.

---
*Research completed: 2026-12-23*
*Ready for roadmap: yes*
