# Architecture Research

**Domain:** tModLoader 1.4.4 (.NET 8) Equipment Progression & Energy Risk-Reward Mod (`Progression`)
**Researched:** 2026-12-23
**Confidence:** MEDIUM (verified against tModLoader 1.4.4 official wiki / migration notes via web search; no local `.NET` build verification in Termux/proot)

## Standard Architecture

### System Overview

`Progression` follows a **strict layered, authority-explicit tModLoader 1.4.4 architecture**. Pure domain logic and math live separately from tModLoader entity hooks, multiplayer authority flows strictly through a single packet router (`PacketRouter`), and all rendering/audio/HUD code is isolated behind `!Main.dedServ` guards so dedicated servers never touch client types.

```
┌─────────────────────────────────────────────────────────────────────────┐
│                    Client-Only Presentation Layer                       │
│                        (guarded by !Main.dedServ)                       │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌─────────────┐ │
│  │ Energy UI &  │  │ Particles &  │  │ Aura/Trail/  │  │ Audio/Shake │ │
│  │ HUD/Tooltips │  │ Floating VFX │  │ Glow Draws   │  │ Feedback    │ │
│  └──────▲───────┘  └──────▲───────┘  └──────▲───────┘  └──────▲──────┘ │
├─────────┴─────────────────┴─────────────────┴─────────────────┴─────────┤
│                    tModLoader Entity & Hook Layer                       │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌─────────────┐ │
│  │ EnergyGlobal │  │ EnergyPlayer │  │ EnergyGlobal │  │ EnergyGlobal│ │
│  │ Item         │  │ (ModPlayer)  │  │ NPC          │  │ Projectile  │ │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘  └──────┬──────┘ │
│         │                 │                 │                 │         │
├─────────┴─────────────────┴─────────────────┴─────────────────┴─────────┤
│               World Systems & Networking Layer (Server-Auth)            │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌─────────────┐ │
│  │ PacketRouter │  │ WorldSystem  │  │ ZoneSystem   │  │ Event &     │ │
│  │ (ModPacket)  │  │ (Prog/Tier)  │  │ (Radioactive)│  │ AntiFarmSys │ │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘  └──────┬──────┘ │
├─────────┴─────────────────┴─────────────────┴─────────────────┴─────────┤
│            Pure Domain & Configuration Layer (Zero UI/Net)              │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌─────────────┐ │
│  │ Scaling &    │  │ Compat &     │  │ ServerSide   │  │ ClientSide  │ │
│  │ Energy Math  │  │ Blacklists   │  │ ModConfigs   │  │ ModConfig   │ │
│  └──────────────┘  └──────────────┘  └──────────────┘  └─────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

### Component Responsibilities

| Component | Responsibility | Typical Implementation |
|-----------|----------------|------------------------|
| **Root Mod Entry (`Progression.cs`)** | Mod lifecycle (`Load`, `Unload`), `HandlePacket` dispatch to `PacketRouter`, optional `Call()` cross-mod API | `Mod` subclass in root namespace `Progression` |
| **Pure Domain (`Core/Math`, `Core/Models`)** | XP curves, scaling tiers, hard caps, overcharge instability formulas, enums, lightweight value structs (`EnergySnapshot`) | Static pure C# classes / `readonly struct` — zero `Main.dedServ` or UI references |
| **Compat Layer (`Core/Compat`)** | Item/NPC eligibility checks, blacklist resolution, per-item override lookup, safe `ModLoader.TryGetMod` / `ModContent.TryFind` queries for Calamity/Thorium | `CompatRegistry` built once in `PostSetupContent()` using resolved `int` type IDs (never string lookups in hot loops) |
| **Config Layer (`Configs/`)** | Modular `ModConfig` splits: `GameplayConfig`, `ScalingConfig`, `WorldEventsConfig`, `OverridesConfig` (`ServerSide`), and `ClientJuiceConfig` (`ClientSide`) | `ModConfig` subclasses; `ServerSide` configs gate all authoritative formulas |
| **Item State (`Items/EnergyGlobalItem.cs`)** | Per-item energy, level, prestige, overcharge/instability state; non-destructive stat hooks; persistence (`SaveData`/`LoadData`); stacking safety (`CanStack`); item net sync (`NetSend`/`NetReceive`) | `GlobalItem` with `InstancePerEntity => true` and value-type fields only (or explicit `[CloneByReference]` / `Clone`) |
| **Player State (`Players/EnergyPlayer.cs`)** | Active energy manipulation requests (extract/transfer/infuse/overcharge), player energy buffer, kill streak counter/timer, death drop/hazard triggers, `CopyClientState`/`SendClientChanges`/`SyncPlayer` | `ModPlayer` |
| **Projectile Attribution (`Projectiles/EnergyGlobalProjectile.cs`)** | Snapshots source weapon/item energy modifiers at spawn (`OnSpawn(IEntitySource)`) so minions, turrets, and delayed projectiles credit the right weapon and apply scaled stats accurately | `GlobalProjectile` with `InstancePerEntity => true` |
| **NPC State & Scaling (`NPCs/EnergyGlobalNPC.cs`)** | Leveled enemy tier, XP payout calculation, death attribution to player/item, anti-farm diminishing returns, boss/event multipliers, enemy stat scaling | `GlobalNPC` with `InstancePerEntity => true` |
| **World Systems (`Systems/`)** | `WorldProgressionSystem` (boss phase / global tier), `RadioactiveZoneSystem` (multi-tier escalating zones, countdown, final lethal blast), `DynamicEventSystem` (active event multiplier stacking), `AntiFarmSystem` (kill density/cooldown tracking) | Focused `ModSystem` classes; server-authoritative `SaveWorldData`/`LoadWorldData` and `NetSend`/`NetReceive` |
| **Network Router (`Net/PacketRouter.cs`)** | Single typed enum (`PacketType : byte`) and symmetric `Read`/`Write` handlers with server-side validation, sender bounds checks, and relay logic | Static router class invoked by `Progression.HandlePacket` |
| **Client Presentation (`Client/`)** | Energy manipulation UI, kill-streak/zone HUD, world-level banners, flowing energy orbs/particles, auras, projectile trails, inventory glow, level-up animations, screen shake/flash, sounds | `ModSystem` (`[Autoload(Side = ModSide.Client)]` or explicit `!Main.dedServ` guards) + `UIState` |

## Recommended Project Structure

```
Progression/
├── Progression.csproj                  # Single canonical .NET 8 / tModLoader csproj (delete SignatureEquipmentDeluxe.csproj)
├── Progression.sln                     # References only Progression.csproj
├── build.txt                           # displayName = Progression, weakReferences = CalamityMod,ThoriumMod (optional)
├── Progression.cs                      # Mod root: Load/Unload, HandlePacket -> PacketRouter, Mod.Call
├── Localization/
│   ├── en-US_Mods.Progression.hjson
│   └── pt-BR_Mods.Progression.hjson
├── Core/
│   ├── Math/
│   │   ├── EnergyCurves.cs             # XP-to-level, prestige, overcharge instability math (pure)
│   │   ├── ScalingCalculator.cs        # StatModifier computation, tiering, hard caps (pure)
│   │   └── XPMultiplierCalculator.cs   # Boss/event/streak/anti-farm multiplier composition (pure)
│   ├── Models/
│   │   ├── EnergyEnums.cs              # ScalingTier, ZoneTier, WorldPhase, EquipmentKind
│   │   └── ItemEnergyState.cs          # Value struct for serializable/cloneable item state
│   └── Compat/
│       └── CompatRegistry.cs           # PostSetupContent blacklist/override int-ID cache (Calamity/Thorium safe)
├── Configs/
│   ├── GameplayConfig.cs               # ServerSide: XP rates, overcharge risk, death penalty mode
│   ├── ScalingConfig.cs                # ServerSide: tier curves, stat caps, weapon/armor/accessory toggles
│   ├── WorldEventsConfig.cs            # ServerSide: leveled enemies, radioactive zones, events, anti-farm
│   ├── OverridesConfig.cs              # ServerSide: blacklist strings, per-item override list
│   └── ClientJuiceConfig.cs            # ClientSide: particles, trails, auras, shake, HUD positions/toggles
├── Net/
│   ├── PacketType.cs                   # Byte enum of all custom packets
│   └── PacketRouter.cs                 # Symmetric encode/decode, server validation, relay helpers
├── Items/
│   └── EnergyGlobalItem.cs             # InstancePerEntity state, CanStack, Save/Load, NetSend/NetReceive, stat hooks
├── Projectiles/
│   └── EnergyGlobalProjectile.cs       # OnSpawn attribution snapshot & projectile stat scaling
├── NPCs/
│   └── EnergyGlobalNPC.cs              # Leveled enemies, death attribution, XP award dispatch
├── Players/
│   └── EnergyPlayer.cs                 # Buffer, streaks, extract/transfer/infuse/overcharge, death trigger, sync
├── Systems/
│   ├── WorldProgressionSystem.cs       # World tier / boss milestone tracking
│   ├── RadioactiveZoneSystem.cs        # Multi-tier escalating zones, timers, final blast
│   ├── DynamicEventSystem.cs           # Vanilla/modded event detection & multiplier stacking
│   └── AntiFarmSystem.cs               # Recent-kill window & diminishing returns per area/NPC type
├── Commands/
│   └── ProgressionCommands.cs          # Minimal debug/admin ModCommands (permission-checked in MP)
└── Client/                             # ALL files guarded by [Autoload(Side = ModSide.Client)] or !Main.dedServ
    ├── UI/
    │   ├── EnergyManagementUI.cs       # Extract/transfer/infuse/overcharge panel
    │   ├── KillStreakHUD.cs            # Compact dynamic streak & event multiplier HUD
    │   └── ZoneWarningHUD.cs           # Radioactive zone countdown / danger indicator
    ├── Visuals/
    │   ├── EnergyParticleSystem.cs     # Flowing orbs, level-up bursts, ambient overcharge sparks
    │   ├── AuraAndTrailSystem.cs       # Tier-evolving player/item auras & projectile trails
    │   └── InventoryGlowDrawer.cs      # PostDrawInInventory glow for leveled/overcharged items
    └── Feedback/
        └── JuiceFeedbackSystem.cs      # Sounds, micro screen-shake, flash (respects ClientJuiceConfig)
```

### Structure Rationale

- **`Core/` (Pure Domain):** Keeps all progression math and compatibility lookups decoupled from Terraria entity lifetimes. Formulas can be reasoned about, tuned, and verified without touching networking or rendering.
- **`Net/` (Single Packet Router):** Centralizing `PacketType` and `PacketRouter` eliminates mismatched `Write`/`Read` bugs across 10+ scattered files and guarantees every mutating packet passes server validation.
- **`Client/` (Hard Server Isolation):** Putting every UI, particle, aura, glow, and sound type under `Client/` with `[Autoload(Side = ModSide.Client)]` guarantees dedicated servers never load client-only textures, `UserInterface`, or `SpriteBatch` code.
- **No `Common/` Bucket:** Legacy `Common/` mixed configs, globals, systems, UI, and `.disabled` files. Flat top-level responsibility folders match modern tModLoader 1.4.4 conventions and make CI build errors immediately obvious.
- **Legacy Retirement:** The old `Common/` folder, `SignatureEquipmentDeluxe.csproj`, and `.disabled` files are **not** referenced by the new architecture and will be deleted cleanly once any needed math formulas are consulted.

## Architectural Patterns

### Pattern 1: Value-Struct `GlobalItem` State with Explicit Cloning & Stacking Safety

**What:** Store all per-item progression fields in a single `ItemEnergyState` value struct inside `EnergyGlobalItem`. Set `InstancePerEntity => true` and keep `IsCloneable => true` trivially safe (zero mutable reference fields). Implement `CanStack`, `NeedsSaving`, `SaveData`/`LoadData`, and `NetSend`/`NetReceive`.
**When to use:** Always for per-item XP/level/prestige/overcharge data.
**Trade-offs:** Slightly larger `GlobalItem` struct memory footprint only when items carry energy, versus zero aliasing bugs, zero silent stack-merging data loss, and fast serialization.

```csharp
public struct ItemEnergyState
{
    public double StoredEnergy;
    public int Level;
    public int Prestige;
    public float Overcharge; // 0f..1f+ (above safe threshold = unstable)
    public bool IsDefault => StoredEnergy <= 0 && Level == 0 && Prestige == 0 && Overcharge <= 0f;
}

public sealed class EnergyGlobalItem : GlobalItem
{
    public override bool InstancePerEntity => true;
    public override bool IsCloneable => true;

    public ItemEnergyState State;

    public override bool CanStack(Item item1, Item item2)
    {
        var a = item1.GetGlobalItem<EnergyGlobalItem>().State;
        var b = item2.GetGlobalItem<EnergyGlobalItem>().State;
        return a.IsDefault && b.IsDefault;
    }

    public override bool NeedsSaving(Item item) => !State.IsDefault;

    public override void SaveData(Item item, TagCompound tag)
    {
        if (State.IsDefault) return;
        tag["e"] = State.StoredEnergy;
        tag["l"] = State.Level;
        tag["p"] = State.Prestige;
        tag["o"] = State.Overcharge;
    }

    public override void LoadData(Item item, TagCompound tag)
    {
        State = new ItemEnergyState
        {
            StoredEnergy = tag.GetDouble("e"),
            Level = tag.GetInt("l"),
            Prestige = tag.GetInt("p"),
            Overcharge = tag.GetFloat("o"),
        };
    }

    public override void NetSend(Item item, BinaryWriter writer)
    {
        bool hasData = !State.IsDefault;
        writer.Write(hasData);
        if (!hasData) return;
        writer.Write(State.StoredEnergy);
        writer.Write(State.Level);
        writer.Write(State.Prestige);
        writer.Write(State.Overcharge);
    }

    public override void NetReceive(Item item, BinaryReader reader)
    {
        if (!reader.ReadBoolean()) { State = default; return; }
        State = new ItemEnergyState
        {
            StoredEnergy = reader.ReadDouble(),
            Level = reader.ReadInt32(),
            Prestige = reader.ReadInt32(),
            Overcharge = reader.ReadSingle(),
        };
    }
}
```

### Pattern 2: `IEntitySource` Projectile Attribution Snapshot

**What:** When a projectile spawns (`OnSpawn(Projectile projectile, IEntitySource source)`), capture the originating player inventory slot / item type and its current computed scaling snapshot onto `EnergyGlobalProjectile`. Do **not** guess which weapon fired a projectile when `OnHitNPC` runs later.
**When to use:** All weapon projectiles, summons/minions, whips, and delayed effects.
**Trade-offs:** Small per-projectile snapshot cost at spawn; completely eliminates wrong-weapon XP credit when players swap hotbar slots mid-flight.

```csharp
public sealed class EnergyGlobalProjectile : GlobalProjectile
{
    public override bool InstancePerEntity => true;
    public int SourceItemType;
    public int SourceItemSlot = -1; // inventory index when spawned, validated before crediting
    public float DamageScale = 1f;
    public float KnockbackScale = 1f;
    public int CritBonus;

    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        if (source is EntitySource_ItemUse_WithAmmo ammo && ammo.Item != null)
            CaptureFromItem(ammo.Entity as Player, ammo.Item);
        else if (source is EntitySource_ItemUse use && use.Item != null)
            CaptureFromItem(use.Entity as Player, use.Item);
        else if (source is EntitySource_Parent parent && parent.Entity is Projectile parentProj
                 && parentProj.TryGetGlobalProjectile<EnergyGlobalProjectile>(out var pState))
        {
            SourceItemType = pState.SourceItemType;
            SourceItemSlot = pState.SourceItemSlot;
            DamageScale = pState.DamageScale;
            KnockbackScale = pState.KnockbackScale;
            CritBonus = pState.CritBonus;
        }
    }
}
```

### Pattern 3: Non-Destructive `StatModifier` Hooks + Cached `CompatRegistry`

**What:** Never mutate `item.damage`, `item.defense`, or `item.useTime` permanently inside `SetDefaults` or ticks. Always apply bonuses through tModLoader's additive/multiplicative hooks (`ModifyWeaponDamage`, `ModifyWeaponKnockback`, `ModifyWeaponCrit`, `UpdateEquip`, `UpdateAccessory`) using `StatModifier`, gated by `CompatRegistry.IsEligible(item.type)` (resolved to `HashSet<int>` once in `PostSetupContent()`).
**When to use:** All weapon, armor, and accessory scaling — especially when Calamity or Thorium are loaded.
**Trade-offs:** Slight per-evaluation hook overhead, which is negligible for a `HashSet<int>` lookup and prevents runaway compounding bugs (`damage *= 1.1` every tick) and cross-mod breakage.

### Pattern 4: Server-Authoritative `ModPacket` Mutations with Client FX Broadcast

**What:** For gameplay mutations (XP awards, extract/transfer/infuse/overcharge, death drops, radioactive zone spawn/escalation/detonation), the **server** (or Singleplayer instance) is the single source of truth. Clients send *intent* packets (`RequestEnergyTransfer`, `RequestOvercharge`) and receive validated state updates + lightweight FX trigger packets (`BroadcastJuiceEvent`).
**When to use:** Every cross-client or persistent mutation.
**Trade-offs:** One round-trip latency on UI button clicks in MP (~20–80ms), in exchange for zero item duplication exploits and guaranteed SP/MP parity.

## Data Flow

### Explicit Authority & `ModPacket` Routing Table

| PacketType | Sender → Receiver | Payload | Server Validation | Relay / Side Effect |
|------------|-------------------|---------|-------------------|---------------------|
| `SyncPlayerState` | Client ↔ Server | `playerWhoAmI`, `energyBuffer`, `killStreak`, `streakTimer` | Server clamps buffer ≥ 0 and verifies `whoAmI` matches sender (when client→server) | Server relays via `SyncPlayer(-1, fromWho, false)` |
| `RequestEnergyOp` | Client → Server | `opType` (Extract/Transfer/Infuse/Overcharge), `srcSlot`, `dstSlot`, `amount` | Verify slots in bounds, items non-air & eligible, player owns sufficient energy, respect `ServerSide` config | Server mutates items/buffer, sends `NetMessage.SendData(MessageID.SyncEquipment)` + `SyncPlayerState` + `JuiceFeedback` |
| `AwardKillXP` | Server → Client(s) | `npcWhoAmI`, `itemSlot`, `itemType`, `xpAmount`, `leveledUp`, `newLevel` | Server-computed from `EnergyGlobalNPC` + `AntiFarmSystem` + `DynamicEventSystem` | Target client updates item visual cache & spawns energy orb VFX; no client-side XP authority |
| `SyncItemEnergy` | Server → All Clients | `playerWhoAmI`, `slot`, `ItemEnergyState` | Server-authoritative (used after server-side XP/op mutation when full slot sync is overkill) | Clients update matching slot's `EnergyGlobalItem.State` |
| `SyncWorldTier` | Server → Clients | `worldPhase`, `activeEventMask`, `eventMultiplier` | Server-only source | Updates `WorldProgressionSystem` & `DynamicEventSystem`; triggers banner VFX on clients |
| `SyncZoneState` | Server → Clients | `zoneId`, `action` (Add/Escalate/Detonate/Remove), `pos`, `radius`, `tier`, `ticksLeft` | Server-only source | Clients sync local `RadioactiveZoneSystem` list for danger HUD & particle rendering |
| `JuiceFeedback` | Server → Clients | `kind` (LevelUp/Prestige/OverchargeBurst/ZoneBlast), `worldPos`, `intensity` | Server throttles spam | Ignored on `Main.dedServ`; clients play sound/particles/micro-shake per `ClientJuiceConfig` |

### Key Data Flows

1. **Combat XP Absorption Flow (Server-Authoritative):**
   ```
   Player uses weapon → EnergyGlobalProjectile.OnSpawn snapshots source item slot/type & scale
       ↓
   Projectile hits NPC → server runs NPC.OnKill in EnergyGlobalNPC
       ↓
   XPMultiplierCalculator composes: BaseXP × WorldPhase × DynamicEvent × KillStreak × AntiFarm
       ↓
   Server awards XP to weapon (+ equipped armor/accessories share) via EnergyCurves
       ↓
   If level/prestige changed → server recalculates state & broadcasts AwardKillXP + JuiceFeedback
       ↓
   Client spawns flowing energy orb from NPC position → Player/HUD (if !Main.dedServ)
   ```

2. **Active Energy Manipulation Flow (Extract / Transfer / Infuse / Overcharge):**
   ```
   Client clicks action in EnergyManagementUI
       ↓
   Client sends RequestEnergyOp(opType, srcSlot, dstSlot, amount)
       ↓
   Server validates ownership, eligibility (CompatRegistry), limits (ScalingConfig/GameplayConfig)
       ↓
   Server applies mutation to EnergyGlobalItem.State & EnergyPlayer.EnergyBuffer
       ↓
   Server syncs equipment slot(s) + SyncPlayerState + JuiceFeedback back to clients
   ```

3. **Overcharge Death → Radioactive Zone Flow:**
   ```
   Player dies with unstable/overcharged gear (EnergyPlayer.Kill)
       ↓ (Server / SP only)
   GameplayConfig determines consequence: energy/streak loss, drop overcharged gear, spawn zone
       ↓
   RadioactiveZoneSystem creates escalating zone at death position & sends SyncZoneState
       ↓
   Zone ticks server-side: Tier 1 → Tier 2 → ... → Final Lethal Blast (checks shelter/LOS)
       ↓
   While active, NPCs spawned inside zone receive EnergyGlobalNPC radiation tier boost
   ```

4. **Cross-Mod Compatibility Flow (Calamity / Thorium):**
   ```
   PostSetupContent() runs once after all mods load
       ↓
   CompatRegistry loads OverridesConfig blacklists & per-item override strings
       ↓
   Resolves via ItemID.Search / ModContent.TryFind("CalamityMod/...", out ModItem)
       ↓
   Stores resolved int IDs in HashSet<int> blacklisted & Dictionary<int, ItemOverride>
       ↓
   Hot hooks (ModifyWeaponDamage, UpdateEquip, OnKill) check O(1) int lookup — zero string ops
   ```

### Dedicated Server Guard Strategy

- All UI, particle, aura, trail, inventory glow, screen-shake, and sound classes live under `Client/` with `[Autoload(Side = ModSide.Client)]` or explicit `if (Main.dedServ) return;` at entry points.
- `ModSystem` simulation ticks (`RadioactiveZoneSystem`, `DynamicEventSystem`, `AntiFarmSystem`) run on `Main.netMode != NetmodeID.MultiplayerClient` (i.e. Server and Singleplayer) and **never** instantiate `Dust`, `SoundStyle` playback, `UserInterface`, or `Texture2D`.
- `ModConfig` splits enforce `ConfigScope.ServerSide` for every number that affects XP, scaling, zones, death penalties, or compat; `ConfigScope.ClientSide` controls strictly visual/audio/HUD preferences so two players in MP can tune juice independently without desyncing gameplay.

## Scaling Considerations

| Scale | Architecture Adjustments |
|-------|--------------------------|
| Singleplayer / 2–4 players | Standard `InstancePerEntity` + per-kill `AwardKillXP` packet is trivial (<1 KB/s per player). |
| 8–16 players, heavy invasions / Calamity bullet-hell | Coalesce floating XP/particle packets (e.g., max 1 `JuiceFeedback` per player per 6 ticks) and batch ambient radioactive dust spawning strictly within player viewport (`Main.screenPosition`). |
| Large inventories / modded chests (hundreds of items) | `NeedsSaving(Item)` returns `false` for untouched items (`State.IsDefault`), preventing bloated `.plr`/`.wld` files and keeping `NetSend` down to 1 `bool` byte for unenergized items. |

### Scaling Priorities

1. **First bottleneck:** Particle/dust and `ModPacket` spam during dense invasions (Pumpkin Moon, Frost Moon, boss rush). *Fix:* Throttle `JuiceFeedback` server-side and cap active energy particles client-side via `ClientJuiceConfig`.
2. **Second bottleneck:** Cross-mod string lookups or reflection inside `ModifyWeaponDamage` / `UpdateInventory`. *Fix:* Resolve all mod item/NPC IDs to `int` collections once in `CompatRegistry.Build()` during `PostSetupContent()`.

## Anti-Patterns

### Anti-Pattern 1: Hardcoding `ModItem` References or Calling `Mod.Call` in Per-Frame Hooks

**What people do:** Check `item.ModItem?.Mod.Name == "CalamityMod"` or invoke `Mod.Call(...)` inside `ModifyWeaponDamage` or `PostDrawInInventory`.
**Why it's wrong:** Slows down every inventory draw and damage calculation, breaks when a mod isn't loaded, and risks `InvalidCastException` across mod updates.
**Do this instead:** List optional mods in `weakReferences` in `build.txt`, resolve IDs once in `PostSetupContent()` inside `CompatRegistry`, and query `HashSet<int>` / `Dictionary<int, ItemOverride>` in hot paths.

### Anti-Pattern 2: Mutating Base Item Stats (`item.damage += ...`) Directly

**What people do:** Modify `item.damage`, `item.crit`, or `item.defense` inside `UpdateInventory` or on level-up.
**Why it's wrong:** Stats compound infinitely on re-equip/reload, clobber reforges and Calamity/Thorium rebalances, and desync between client and server.
**Do this instead:** Apply derived bonuses exclusively inside non-destructive hooks (`ModifyWeaponDamage`, `ModifyWeaponCrit`, `ModifyWeaponKnockback`, `UpdateEquip`, `UpdateAccessory`) using `StatModifier`.

### Anti-Pattern 3: Using `GlobalItem` with `InstancePerEntity = true` Without `CanStack` / `NeedsSaving`

**What people do:** Store energy fields on a `GlobalItem` without overriding `CanStack`, causing energized items to merge into plain stacks and wipe state, or always returning `true` from `NeedsSaving` and bloating every world chest.
**Why it's wrong:** Silent data loss on stacking and bloated save/network payloads.
**Do this instead:** Override `CanStack` to block stacking unless both items are `IsDefault` (or match exact state), and gate `NeedsSaving` + `NetSend` on `!State.IsDefault`.

### Anti-Pattern 4: Client-Trusted XP / Energy Transfers

**What people do:** Let the client increment item XP or transfer energy directly and broadcast the new values to the server.
**Why it's wrong:** Easy desync, double-crediting bugs when projectiles hit simultaneously, and item/energy duplication in multiplayer.
**Do this instead:** Keep `AwardKillXP`, `RequestEnergyOp`, and `RadioactiveZoneSystem` ticks server-authoritative (`Main.netMode != NetmodeID.MultiplayerClient`).

### Anti-Pattern 5: Carrying Forward Legacy `Common/` and `.disabled` Files

**What people do:** Rewrite incrementally inside the old `Common/` folder alongside `SignatureEquipmentDeluxe.csproj`, `SignaturePlayer.cs` / `SignaturePlayerNew.cs`, and `.disabled` files.
**Why it's wrong:** Causes ambiguous namespaces (`tmodproject.json` still maps `SignatureEquipmentDeluxe`), accidental compilation of dead code, and breaks clean greenfield CI verification.
**Do this instead:** Retire legacy artifacts in a single clean commit/step before or at Phase 1 foundation, keeping only read-only reference notes from legacy math files (`ScalingCalculator.cs`, `ScalingTier.cs`, `XPMultiplierTier.cs`, `StatHardCap.cs`, `SignatureProgressionSystem.cs`) during Phase 1/2 design.

## Integration Points

### External Services & Mods

| Service / Mod | Integration Pattern | Notes |
|---------------|---------------------|-------|
| **Calamity Mod** | Optional `weakReferences` + `CompatRegistry` (`ModLoader.TryGetMod` / `ModContent.TryFind`) | Respect Calamity damage classes (`Rogue` etc.) via generic `StatModifier` (`damage +=` / `*=`); expose blacklist & cap overrides for post-Moon Lord balance |
| **Thorium Mod** | Optional `weakReferences` + `CompatRegistry` | Same non-destructive `StatModifier` approach; supports Bard/Healer/Thrower weapons without hard references |
| **GitHub Actions CI** | `.github/workflows/build.yml` on `windows-latest` with `actions/setup-dotnet@v4` (`8.0.x`) | Compiles single `Progression.csproj` targeting `net8.0`; verify `tModLoader.targets` resolution/build task strategy in Phase 1 (no local `.NET` build in Termux/proot) |
| **Localization (`en-US`, `pt-BR`)** | Standard tModLoader `Localization/*.hjson` auto-discovery | Config labels, tooltips, HUD strings, zone warnings, and command feedback use `Language.GetTextValue` keys |

### Internal Boundaries

| Boundary | Communication | Notes |
|----------|---------------|-------|
| `Core/` ↔ Entities (`Items/`, `NPCs/`, `Projectiles/`, `Players/`) | Direct synchronous calls to pure static functions | `Core/` never imports `Terraria.UI` or sends packets |
| `Entities/` ↔ `Systems/` | Direct reads on server/SP; state changes pushed through `Systems/` public API | Systems own authoritative world/zone/event/anti-farm state |
| `Client/` ↔ Gameplay State | Read-only snapshots + `PacketRouter.SendRequestEnergyOp(...)` | `Client/` never mutates `EnergyGlobalItem.State` directly in MP |
| `Progression.cs` ↔ `PacketRouter` | `HandlePacket` delegates immediately to `PacketRouter.Handle(reader, whoAmI)` | Keeps `Progression.cs` tiny and readable |

## Legacy Retirement Strategy

1. **Pre-retirement read-only reference:** Before deleting `Common/`, extract/review only the mathematical formulas worth keeping from:
   - `Common/Systems/ScalingCalculator.cs`
   - `Common/Systems/ScalingTier.cs`
   - `Common/Systems/XPMultiplierTier.cs`
   - `Common/Systems/StatHardCap.cs`
   - `Common/Systems/SignatureProgressionSystem.cs` (for XP curve ideas only — do **not** copy class structure or naming)
2. **Hard deletion in Phase 1 (Foundation):** Delete:
   - `Common/` (entire legacy tree including `*.cs.disabled`, `SignaturePlayer.cs`, `SignaturePlayerNew.cs`)
   - `SignatureEquipmentDeluxe.csproj`
   - Stale `SignatureEquipmentDeluxe` entries in `tmodproject.json` (or regenerate/clean to `rootNamespace: "Progression"` only)
   - Stale `docs/PRD.md` / `docs/RFC.md` (optional archive or remove if misleading)
3. **Single build identity:** Confirm `Progression.sln` references only `Progression.csproj`, `build.txt` defines `displayName = Progression`, and GitHub Actions compiles `Progression.csproj` cleanly to green before Phase 2 starts.

## Recommended Vertical Phase Build Order (CI-Verifiable)

Each phase leaves the repo **cleanly compilable in GitHub Actions** with no broken references or dead stubs:

1. **Phase 1 — Foundation, Legacy Cleanup & CI Scaffold**
   - Retire `Common/`, `SignatureEquipmentDeluxe.csproj`, `.disabled` files; clean `tmodproject.json` and `Progression.sln`.
   - Add `Progression.cs`, `Net/PacketType.cs` + `PacketRouter.cs` scaffold, modular `Configs/` (`ServerSide` + `ClientSide`), `Core/Models/` + `Core/Math/`, `Core/Compat/CompatRegistry.cs`, and `.github/workflows/build.yml`.
   - *CI Gate:* Clean empty-feature mod compiles on GitHub Actions (`net8.0`).
2. **Phase 2 — Core XP-as-Energy Items & Attribution (SP + MP Sync)**
   - Implement `EnergyGlobalItem` (`InstancePerEntity`, `CanStack`, `Save/Load`, `NetSend/NetReceive`, non-destructive stat hooks), `EnergyGlobalProjectile` (`OnSpawn` snapshot), and basic `EnergyGlobalNPC` XP payouts + `AwardKillXP` packet.
   - Add minimal dynamic tooltips showing level/energy/prestige.
   - *CI Gate:* Compiles cleanly; SP/MP sync contracts complete.
3. **Phase 3 — Active Energy Manipulation & Equipment Progression Depth**
   - Implement `EnergyPlayer` energy buffer, extract/transfer/infuse/overcharge `RequestEnergyOp` flow, prestige, scaling tiers, hard caps, and `Client/UI/EnergyManagementUI.cs`.
   - *CI Gate:* Compiles cleanly; client UI strictly guarded by `!Main.dedServ`.
4. **Phase 4 — Overcharge Instability, Death Consequences & Radioactive Zones**
   - Implement instability thresholds, death drops/losses, `RadioactiveZoneSystem` (multi-tier escalation + final blast with shelter check), and `ZoneWarningHUD`.
   - *CI Gate:* Server-authoritative zone tick & `SyncZoneState` verified.
5. **Phase 5 — World Progression, Leveled Enemies, Dynamic Events, Streaks & Anti-Farm**
   - Implement `WorldProgressionSystem`, leveled enemies in `EnergyGlobalNPC`, `DynamicEventSystem`, `KillStreak` tracking in `EnergyPlayer`, `AntiFarmSystem`, and `KillStreakHUD`.
   - *CI Gate:* All systems wired through `XPMultiplierCalculator` & `ServerSide` configs.
6. **Phase 6 — Full Sensory Juice Package, Cross-Mod Polish & Localization**
   - Implement `EnergyParticleSystem`, `AuraAndTrailSystem`, `InventoryGlowDrawer`, `JuiceFeedbackSystem` (all gated by `ClientJuiceConfig` + `!Main.dedServ`), Calamity/Thorium compat presets, and complete `en-US` / `pt-BR` HJSON keys.
   - *CI Gate:* Final green build + checklist audit for SP/MP dedicated-server safety.

## Sources

- tModLoader 1.4.4 Wiki — `GlobalItem` (`InstancePerEntity`, `CanStack`, `NeedsSaving`, `SaveData`/`LoadData`, `NetSend`/`NetReceive`) — https://github.com/tModLoader/tModLoader/wiki (via web search, MEDIUM confidence)
- tModLoader 1.4.4 Migration Guide (`IsCloneable`, `[CloneByReference]`, `CopyClientState`, `SendClientChanges`, `Item.IsNetStateDifferent`) — https://github.com/tModLoader/tModLoader (via web search, MEDIUM confidence)
- tModLoader 1.4.4 Cross-Mod Guide (`Mod.Call`, `weakReferences`, `ModLoader.TryGetMod`, `ModContent.TryFind`, `StatModifier`) — https://github.com/tModLoader/tModLoader/wiki (via web search, MEDIUM confidence)
- tModLoader 1.4.4 GitHub Actions .NET 8 build workflows (`actions/setup-dotnet@v4`, `windows-latest`, `tModLoader.targets`) — web search, MEDIUM confidence
- Repository context: `/root/repo/Progression/.planning/PROJECT.md`, `Progression.csproj`, `build.txt`, `tmodproject.json`

---
*Architecture research for: Progression (tModLoader 1.4.4 / .NET 8)*
*Researched: 2026-12-23*
