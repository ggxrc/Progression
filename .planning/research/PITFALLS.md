# Pitfalls Research

**Domain:** Terraria / tModLoader 1.4.4 (.NET 8.0) Equipment Progression, Energy/Overcharge, Radioactive Zones & Multiplayer Mod (`Progression`)
**Researched:** 2026-12-23
**Confidence:** HIGH (core tModLoader 1.4.4 hooks and MP semantics cross-checked against tModLoader docs/wiki/GitHub) / MEDIUM (Calamity/Thorium specific interaction edge cases & shelter flood-fill heuristics)

## Critical Pitfalls

### Pitfall 1: `GlobalItem.InstancePerEntity` Shared Mutable State, Shallow `Clone`, and Missing `AppliesToEntity`

**What goes wrong:**
Equipment XP, level, prestige, overcharge, or nested state objects leak across unrelated items, mutate simultaneously across split/copied stacks, or run needlessly on every single vanilla/modded item (blocks, potions, coins, dirt) every tick.

**Why it happens:**
- Forgetting `public override bool InstancePerEntity => true;` leaves one shared singleton instance per `GlobalItem` class across all items in the game.
- Even with `InstancePerEntity => true`, the default `Clone(Item entity, Item entityClone)` only performs a **memberwise (shallow) clone**. Any reference-type field (`List<T>`, `Dictionary<K,V>`, custom data classes, arrays) ends up shared between the original item and its clone (e.g., when splitting stacks, crafting, dropping, or syncing).
- In tModLoader 1.4.4, `AppliesToEntity(Item entity, bool lateInstantiation)` is evaluated **once** after `PostSetupContent` and cached per item type. Leaving it unimplemented creates an "uber global" that allocates per-entity instances and runs hooks on thousands of non-equipment items.
- Forgetting `NeedsSaving(Item item)` (returning `false` when an item has zero XP/energy/overcharge) bloats every `.plr` and `.wld` file with empty `TagCompound` entries.

**How to avoid:**
1. Override `InstancePerEntity => true` on the progression `GlobalItem`.
2. Store only flat value types (`int`, `float`, `long`, `byte`, `bool`, enums, or a `struct`) on the `GlobalItem` whenever possible so memberwise cloning is safe by default. If a reference type is unavoidable, explicitly deep-copy it in `Clone(Item entity, Item entityClone)`.
3. Implement `AppliesToEntity(Item entity, bool lateInstantiation)` strictly to filter to eligible equipment (weapons with `damage > 0` and not ammo/consumable unless configured, armor slots `headSlot`/`bodySlot`/`legSlot >= 0`, accessories `accessory == true`), plus check the blacklist config safely (note: config changes affecting `AppliesToEntity` require a reload if filtered statically; keep dynamic user blacklists checked early inside hooks or use a cached `HashSet<int>` rebuilt on config change).
4. Override `NeedsSaving(Item item)` to return `true` **only** when the item actually carries non-default progression/energy/overcharge data.

**Warning signs:**
- Two identical swords share the same XP bar or leveling one instantly levels a copy in a chest.
- Memory usage balloons when opening chests full of blocks/consumables or playing with Calamity/Thorium (thousands of extra item types).
- `.plr` file sizes grow unexpectedly even on characters with fresh gear.

**Phase to address:**
Phase 1 / Foundation (Item Data Model & Core `GlobalItem`)

---

### Pitfall 2: Stackable vs. Non-Stackable Item `TagCompound` Merging and Data Loss (`CanStack` / `OnStack`)

**What goes wrong:**
Stackable weapons (throwing knives, javelins, consumables, modded stackable rogue weapons from Calamity/Thorium) silently destroy XP/overcharge data when merged into another stack, or allow infinite XP/energy duplication when split and re-stacked.

**Why it happens:**
When Terraria merges `source` into `destination`, the engine keeps `destination`'s `GlobalItem` instance and discards `source`'s. Without explicit `CanStack` and `OnStack` handling:
- Putting an overcharged throwing weapon into a plain stack erases the overcharge (or turns 1 overcharged item into 999 overcharged items if the player drags the plain stack *onto* the overcharged one).
- Splitting a stack clones the `GlobalItem` data onto both stacks—if XP/energy is stored as a total pool without per-unit semantics or stack prevention, splitting doubles the total energy in the world!

**How to avoid:**
1. Decide a strict rule for stackables:
   - **Recommended (simplest & dupe-proof):** In `CanStack(Item destination, Item source)`, return `false` if **either** item has non-default XP/energy/overcharge data (unless both have identical default zeroed state), **or** require exact equality of `(Level, XP, Energy, Overcharge)` and disable energy scaling on `maxStack > 1` items by default.
2. If you *do* allow stacking progressed items (e.g., ammo/throwables):
   - Use `OnStack(Item destination, Item source, int numToTransfer)` to merge proportional XP/energy cleanly, and `SplitStack(Item destination, int numToTransfer)` to split it proportionally (checking `numToTransfer` vs `source.stack`).
3. Always guard `LoadData(Item item, TagCompound tag)` with `tag.TryGet<T>(key, out var val)` or `tag.GetInt/GetFloat` defaults, and omit writing zero/default keys in `SaveData`.

**Warning signs:**
- Dragging a stack of 1 leveled boomerang onto 99 unleveled boomerangs produces 100 leveled boomerangs (or 100 unleveled ones).
- Splitting an overcharged stackable item leaves both halves with full energy.

**Phase to address:**
Phase 1 / Foundation (Item Data Model) and Phase 2 / Energy Extraction, Transfer & Overcharge

---

### Pitfall 3: `NetSend`/`NetReceive` vs. `ModPacket` Desync, Stale References, and Packet Flooding

**What goes wrong:**
In Multiplayer, item XP/energy bars show stale values on clients, overcharge explosions trigger twice or not at all, players see other players' weapons at Level 0, or servers lag/disconnect under heavy combat with high-hit-rate weapons (miniguns, Zenith, piercing beams, Calamity/Thorium bullet hell).

**Why it happens:**
- **Wrong sync channel:** `GlobalItem.NetSend`/`NetReceive` runs automatically whenever Terraria syncs an item slot (pickup, world drop, inventory sync), whereas *live combat* mutations (XP gained on hit, energy drained, kill streaks) do **not** automatically fire `NetSend` for every player every tick. Developers either forget to send `ModPacket` deltas or call `NetMessage.SendData(MessageID.SyncEquipment, ...)` on every single hit.
- **Packet flooding:** Sending a `ModPacket` on every `OnHitNPC` with a fast weapon or multi-segment worm boss (Eater of Worlds, Destroyer, Devourer of Gods) produces hundreds of packets per second per player.
- **Binary read/write mismatch:** Writing `int` and reading `short`/`float` in `ModPacket` or `NetSend`/`NetReceive` silently corrupts the remainder of the network stream, kicking clients or desyncing unrelated mods.
- **Stale entity references:** Passing `Item` or `NPC` references implicitly doesn't work across the network; sending an `NPC.whoAmI` that already died/respawned before the packet arrived applies logic to the wrong NPC.
- **Forgetting Singleplayer:** Putting state updates *only* inside `HandlePacket` breaks Singleplayer (`Main.netMode == NetmodeID.SinglePlayer`), where packets are never sent/received.

**How to avoid:**
1. Use a **single `byte` message-type enum** routed through `Mod.HandlePacket(BinaryReader reader, int whoAmI)`.
2. Enforce **Server-as-Authority**: Client requests actions (`ExtractEnergy`, `TransferEnergy`, `TriggerOvercharge`) → Server validates player alive, inventory slots valid, amounts legal → Server mutates state and broadcasts authoritative result.
3. **Batch/throttle XP & energy packets:** Never send a packet on every hit. Accumulate dirty XP/energy deltas per `(playerWhoAmI, slot)` in a server-side dictionary/buffer and flush via a single compact packet every **10–15 ticks (4–6 Hz)** or on significant events (level-up, prestige, overcharge threshold crossed, death).
4. Keep `GlobalItem.NetSend`/`NetReceive` **minimal and bit-packed** (1 header byte flags indicating which fields are present; skip writing anything when the item is unprogressed).
5. Always update state cleanly in Singleplayer paths and keep `Write`/`Read` paired in a single helper class/struct so field order cannot drift.
6. Validate `whoAmI` and `active` bounds on every server-side packet read (`if (slot < 0 || slot >= Main.InventorySlotsTotal)`).

**Warning signs:**
- High ping or rubber-banding specifically during boss fights with piercing weapons or worm bosses.
- Client tooltips briefly snap back to old XP values or disagree with the host after a transfer/infusion.
- `EndOfStreamException` or corrupted packet errors in `server.log`.

**Phase to address:**
Phase 1 / Foundation (Packet Router & Sync Architecture) — enforce in every subsequent gameplay phase.

---

### Pitfall 4: Dedicated-Server Crashes from Client Visuals, Audio, UI, and Shaders

**What goes wrong:**
Mod works perfectly in Singleplayer and even Host & Play, then immediately crashes a dedicated server (`tModLoaderServer`) on load, on hit, on level-up, or when a radioactive zone spawns with `NullReferenceException` or `InvalidOperationException`.

**Why it happens:**
Dedicated servers run headless (`Main.dedServ == true` / `Main.netMode == NetmodeID.Server`): no graphics device, no audio engine, no UI layers, no loaded shaders/textures, and `Main.LocalPlayer` is meaningless/invalid (`Main.myPlayer == 255` on server). Common accidental crashes:
- Calling `SoundEngine.PlaySound(...)`, `Dust.NewDust(...)`, `CombatText.NewText(...)`, or screen-shake systems inside `OnKill`, `OnHitNPC`, `PostUpdateWorld`, or `HandlePacket` server branches.
- Loading `Effect` shaders (`ModContent.Request<Effect>(...)`), `Texture2D` assets, or registering `UserInterface` / `UIState` in `ModSystem.Load()` without `if (!Main.dedServ)`.
- Referencing `Main.LocalPlayer` inside `GlobalItem`, `GlobalProjectile`, `GlobalNPC`, or `ModPlayer` hooks that execute on the server.
- Accessing client-side `ModConfig` (`ConfigScope.ClientSide`) from server-only logic (it holds default/uninitialized values or fails to reflect player preferences on a dedicated server).

**How to avoid:**
1. Wrap **all** asset/shader/UI/keybind loading in `if (!Main.dedServ)`.
2. Guard **all** `SoundEngine`, `Dust`, `Gore`, `CombatText`, lighting, screen shake, and particle rendering calls with `if (Main.netMode != NetmodeID.Server)` (or run them strictly in client-side `ModPacket` receive handlers / `HitEffect` / `Draw*` hooks).
3. Never use `Main.LocalPlayer` in shared gameplay code (`GlobalItem`, `GlobalNPC`, `GlobalProjectile`, `ModSystem`). Always use the hook's `player` parameter, `Main.player[projectile.owner]`, or iterate `Main.ActivePlayers`.
4. Split `ModConfig` cleanly into:
   - `ConfigScope.ServerSide` (XP rates, scaling, caps, blacklists, overcharge, radioactive zones, anti-farm, difficulty)
   - `ConfigScope.ClientSide` (particles, auras, trails, screen shake, glow, HUD layout, sounds, performance toggles)
5. Never read `ClientSide` config inside server-side gameplay calculations.

**Warning signs:**
- Any `grep` hit for `Main.LocalPlayer`, `SoundEngine`, `Dust.NewDust`, `CombatText`, `Main.instance.GraphicsDevice`, or `UserInterface` outside `!Main.dedServ` / `NetmodeID.Server` checks.
- Test fails or throws during `Load()` when launching via `tModLoaderServer` (or Host & Play vs. dedicated server mismatch).

**Phase to address:**
Phase 1 / Foundation (Config Split & Guard Convention) and Phase 5 / Sensory Juice & UI (Enforce `!Main.dedServ` on every effect).

---

### Pitfall 5: `ModifyWeaponDamage` / `UseTimeMultiplier` / `ModifyShootStats` Hazards with Calamity & Thorium

**What goes wrong:**
Weapon stats explode exponentially to `int.MaxValue` / overflow, attack speeds freeze the game or hit division-by-zero (`0f` or negative useTime), `NaN` velocities crash collision math, or modded damage classes (Calamity's Rogue, Thorium's Bard/Healer) get broken or ignored.

**Why it happens:**
- **Additive vs. Multiplicative confusion:** In tModLoader 1.4.4, `StatModifier` computes `(Base + @base) * Additive * Multiplicative + Flat` (note `Additive` starts at `1f`; `damage += 0.2f` adds 20% additively, whereas `damage *= 1.2f` multiplies *all* other mods' bonuses together). In Calamity post-Moon Lord scaling, unchecked multiplicative stacking rapidly produces absurd damage numbers and integer overflows.
- **Unclamped `UseTimeMultiplier`:** Returning `<= 0f` or near-zero (e.g., `0.001f`) causes infinite loops, zero-frame firing, or thousands of swings per tick.
- **Unchecked `ModifyShootStats` vectors:** Multiplying `velocity` without guarding `float.IsNaN`, `float.IsInfinity`, or max magnitude breaks physics/tile-collision and causes runaway projectiles.
- **Hard-coding vanilla `DamageClass` checks:** Checking `item.DamageType == DamageClass.Melee` excludes Calamity `TrueMeleeDamageClass` / `MeleeNoSpeedDamageClass` / `RogueDamageClass` and Thorium's `Bard`/`Healer` classes.
- **Minion `ModifyWeaponDamage` quirk:** In tML 1.4.4, continuously updating minions/sentries may not re-evaluate weapon `ModifyWeaponDamage` dynamically after spawn; scaling must also be considered on projectile creation/hit hooks where appropriate.

**How to avoid:**
1. Default to `damage += bonus` (additive) or modest `Base` scaling inside `ModifyWeaponDamage`, reserving `Multiplicative` strictly for rare prestige/overcharge spikes with **explicit hard caps** from `StatHardCap` / `ModConfig`.
2. Always clamp `UseTimeMultiplier` return values: `return MathHelper.Clamp(mult, 0.25f, 4f);` (configurable floor, never `<= 0.05f`!).
3. In `ModifyShootStats`, validate incoming `velocity` and `position` against `NaN`/`Infinity` before modifying, and clamp velocity magnitude to a safe ceiling (e.g., prevent exceeding engine physics limits).
4. Use `item.CountsAsClass(DamageClass.X)` (or treat all non-zero-damage weapons generically without assuming only the 4 vanilla classes) so Calamity Rogue, Thorium Bard/Healer, and custom classes work out of the box.
5. Guard against recursion/infinite loops: never invoke `ApplyDamage` or spawn recursive projectiles inside `ModifyHitNPC`/`ModifyWeaponDamage` hooks without a re-entrancy guard or source check.
6. Support configurable blacklists and per-item/per-mod overrides (`ModContent.TryFind<ModItem>`) rather than hard dependencies on Calamity or Thorium.

**Warning signs:**
- Damage values turn negative (signed `int` overflow) or read `NaN`/`∞` in tooltips with Calamity/Thorium equipped.
- Holding left-click with a high-level overcharged weapon drops FPS to 1 or freezes Terraria.
- Summon weapons show boosted tooltip damage while minions deal unscaled base damage.

**Phase to address:**
Phase 2 / Scaling Calculator & Stat Application, Phase 6 / Cross-Mod Compatibility Hardening.

---

### Pitfall 6: Broken `IEntitySource` Projectile-to-Weapon Attribution (Minions, Turrets, Secondary Projectiles, Melee Projectiles)

**What goes wrong:**
Summon staves, sentry staves, beam swords, yoyos, or modded weapons that spawn child projectiles (e.g., projectile A spawns explosion/bolt B on hit) never gain XP, or credit XP to whatever random item the player *switched to* while the projectile was in flight (weapon-swap exploit).

**Why it happens:**
- Developers read `player.HeldItem` inside `GlobalProjectile.OnHitNPC` instead of capturing the originating `Item` at spawn time (`OnSpawn(Projectile projectile, IEntitySource source)`).
- `source` is not always `EntitySource_ItemUse`:
  - Direct weapons/ammo: `EntitySource_ItemUse` / `EntitySource_ItemUse_WithAmmo`
  - Secondary projectiles fired by a projectile (e.g., minion firing a laser, Terrablade/Flairon sub-projectiles, grenade shrapnel): `EntitySource_Parent` where `parentSource.Entity` is another `Projectile` — you must inherit the parent projectile's tracked weapon data!
  - Armor set bonuses / accessory procs: `EntitySource_Parent` (player) or `EntitySource_Misc` / `EntitySource_Buff`.
  - Melee swing projectiles (e.g., modern 1.4.4 Terra Blade, Excalibur, modded broadswords): spawn as projectiles with `EntitySource_ItemUse`, not pure `GlobalItem.OnHitNPC`.
- If a weapon is dropped, stored in a chest, or swapped after summoning a minion, holding a raw `Item` reference inside `GlobalProjectile` risks pointing at a stale/replaced/moved inventory slot (`Item` reference can become a completely different item if `netDefaults`/replacement happens).

**How to avoid:**
1. Create a lightweight `GlobalProjectile` with `InstancePerEntity => true` that resolves source attribution **once** in `OnSpawn(Projectile projectile, IEntitySource source)`:
   - If `source is EntitySource_ItemUse itemUse`: capture originating `itemType = itemUse.Item.type`, player `owner`, and (best-effort) a stable **weapon UID/Guid** stored on the weapon's `GlobalItem` (or `(owner, itemType, slot)` fallback if un-instanced) so weapon swapping cannot steal XP.
   - If `source is EntitySource_Parent parent && parent.Entity is Projectile parentProj`: copy the attribution fields directly from `parentProj`'s `GlobalProjectile`.
2. Do **not** hold onto a live `Item` reference long-term across ticks for minions/turrets; look up the live weapon by UID in the player's inventory/banks when crediting XP, or gracefully credit to `itemType` match / XP reserve if the item is no longer equipped.
3. Exclude hostile/unowned projectiles (`projectile.friendly`, `projectile.owner` valid `0..Main.maxPlayers-1`).
4. Double-credit prevention: verify melee weapons that deal both contact and projectile hits do not grant unfair double-dip bonuses unless intended via balanced XP-per-damage/per-kill rules.

**Warning signs:**
- Players swap from a weak summon staff to an endgame sword and the sword levels up while minions kill bosses.
- Sub-projectiles / shrapnel / turrets produce zero XP and zero energy particles.
- Weapon-switching after shooting a slow magic bolt credits the newly held weapon.

**Phase to address:**
Phase 2 / Combat XP Attribution & `GlobalProjectile` Core.

---

### Pitfall 7: Multiplayer Kill/Death Hook Quirks (`OnKill` Server-Side Only, `CheckDead` vs. `PreKill`, XP Credit)

**What goes wrong:**
In Multiplayer, only the host gets kill XP, kill streaks never increment for clients, everyone gets double XP, or death-triggered radioactive zones never visually appear on clients (or fail to spawn when a player dies to DoT/fall/explosion).

**Why it happens:**
- **`GlobalNPC.OnKill(NPC npc)` runs server-side only (and in Singleplayer).** It does *not* execute on Multiplayer clients. Trying to show dust/sound/combat text or read `Main.LocalPlayer` inside `OnKill` fails silently or crashes a dedicated server.
- **`npc.lastInteraction` pitfalls:** On kill, `npc.lastInteraction` points only to the *last* player who dealt damage (and can be `255` for traps/lava/NPC kills/debuffs). Using it alone denies co-op teammates XP for contributing to boss kills, or gives 100% credit to a player who stole the last 1 HP hit.
- **`player.Kill` / `ModPlayer.Kill` vs. `PreKill`:** `ModPlayer.Kill` runs when the player dies, but custom death triggers (overcharge death explosion, radioactive zone spawn) must guard server authority so a client doesn't spawn duplicate zones for every connected player.
- **`GlobalNPC.HitEffect` vs. `OnKill`:** Visual death effects (burst orbs, shockwaves, gore) belong in `HitEffect` (when `npc.life <= 0` and `Main.netMode != NetmodeID.Server`) or triggered via an explicit server→client `ModPacket`.

**How to avoid:**
1. **Track damage contribution per NPC server-side** (a compact `Dictionary<int, int>` or fixed array `[Main.maxPlayers]` of damage dealt on an instanced `GlobalNPC`, only for bosses/high-value/leveled NPCs if memory matters).
2. In `GlobalNPC.OnKill(NPC npc)` (authoritative server/SP):
   - Determine eligible players: last hitter gets kill-streak credit; co-op contributors within range/damage threshold receive proportional or shared XP credit (configurable via `ModConfig`).
   - Run anti-farm checks server-side (statue spawns `npc.SpawnedFromStatue`, critters, low-value repeated kills, dummy/friendly NPCs).
   - Queue XP/streak delta packets and fire a compact visual-effect notification packet so clients spawn flowing XP orbs from the dead NPC's position to the credited player(s).
3. Put **visual death bursts** strictly inside client-side guards (`HitEffect` with `npc.life <= 0` or packet handler).
4. For player death penalties (energy loss, dropping overcharged gear, spawning a Radioactive Zone), execute state mutation in `ModPlayer.Kill` **only when `Main.netMode != NetmodeID.MultiplayerClient`** (i.e., Singleplayer or Server), then broadcast zone creation to all clients via `ModPacket`.

**Warning signs:**
- Clients never gain kill streaks or see XP orbs flying on NPC death in Multiplayer.
- Statue-spawned enemies or critters rapidly max out weapons/streaks.
- Dying once in Multiplayer spawns 2+ overlapping radioactive zones or deletes gear twice.

**Phase to address:**
Phase 2 / Combat XP & Kill Streaks, Phase 4 / Overcharge Death Consequences & Radioactive Zones.

---

### Pitfall 8: Radioactive Zone Housing/Shelter Detection Edge Cases (`WorldGen.CheckRoom`, `Main.wallHouse`, Performance)

**What goes wrong:**
Players die inside their own carefully built houses during the final lethal radioactive blast, OR players cheese shelter by placing a single wooden wall tile in an open field, OR server tick rate collapses to <10 FPS when scanning housing every tick for multiple players inside active zones.

**Why it happens:**
- **`Main.wallHouse[wall]` alone is not a shelter:** Standing in front of 1 player-placed wall tile in open air passes a naive `Main.wallHouse` check.
- **Calling `WorldGen.CheckRoom` / flood-fill every tick is expensive:** `WorldGen` room scans mutate global static arrays (`WorldGen.roomX1`, `roomX2`, `numRoomTiles`, etc.) and are **not thread-safe or cheap** to invoke 60 times/second per player. Also, valid NPC housing requires a chair, table, and light source — a bunker/emergency shelter made during a crisis often lacks furniture and would unfairly fail strict NPC housing checks.
- **Modded/player-placed safe walls vs. unsafe walls:** Underground dirt/stone/dungeon walls (`Main.wallHouse[wall] == false`) fail, while modded walls only count if their mod set `Main.wallHouse[Type] = true`.
- **Town NPC proximity edge cases:** Relying on `player.townNPCs` means destroying a zone near a town can trap/kill NPCs or allow players to cheese zones simply by dragging the Guide's house nearby; conversely, ignoring town proximity lets griefers spawn lethal zones inside spawn town.

**How to avoid:**
1. **Separate "Shelter Check" from "Strict NPC Housing":**
   - Define a clear, fast, player-comprehensible shelter check: bounded BFS/flood-fill (capped at e.g. **max 400–600 tiles**, bounding box e.g. `±20` tiles) starting at the player's tile, requiring:
     - Enclosed on all sides by solid tiles, doors, or platforms (no leak to open sky/out-of-bounds).
     - Background walls behind checked interior tiles have `Main.wallHouse[tile.wall] == true` (configurable tolerance e.g. 90%+ so a single missing corner/window wall doesn't unfairly kill the player).
     - Minimum interior area (e.g., ≥ 12 tiles) so a 2×3 dirt box either counts intentionally (if desired as emergency bunker!) or requires a real room.
   - **Never mutate `WorldGen`'s static room-check arrays** during gameplay ticks; write a self-contained bounded BFS using local/pooled scratch arrays.
2. **Cache and throttle the check:**
   - Only run shelter evaluation when a player is **inside a radioactive zone**, and throttle to **once every 15–30 ticks** (or on countdown final stage / when player tile position changes).
3. **Town NPC / Spawn protection:**
   - Optionally prevent or soften lethal blast damage/zone spawning within spawn town (`Main.spawnTileX/Y` radius or near Town NPCs via `ModConfig` toggle) so players don't accidentally brick their world spawn or wipe all Town NPCs in Multiplayer.
4. **Always telegraph shelter status visibly:** Show a clear client-side HUD indicator ("SHELTERED" vs. "EXPOSED") so players *know* before the final explosion whether their room counts.

**Warning signs:**
- Server lag spikes whenever a radioactive zone countdown starts.
- Players complaining "I was inside my house and still died!" (caused by an open platform roof, missing wall behind a torch/banner, or `WorldGen.CheckRoom` furniture requirements).
- Unintended world spawn destruction killing Town NPCs repeatedly on death loops.

**Phase to address:**
Phase 4 / Radioactive Energy Zones & Final Lethal Blast.

---

### Pitfall 9: `.csproj` / Duplicate Project File / Namespace / Localization Key Cleanup in tModLoader Builds

**What goes wrong:**
GitHub Actions CI fails to build or silently compiles legacy `SignatureEquipmentDeluxe` code alongside new `Progression` code, or localization keys display raw paths like `Mods.Progression.Items.Foo` on clients (especially `pt-BR`).

**Why it happens:**
- **Existing repo state:** This repository currently contains **both** `Progression.csproj` and `SignatureEquipmentDeluxe.csproj`, plus legacy `Common/` C# files and `tmodproject.json` in the root. MSBuild SDK-style projects automatically glob `**/*.cs` unless excluded — leaving legacy files in the directory causes duplicate class definitions, ambiguous namespaces, and compile errors on the very first CI run.
- **.NET 6 vs. .NET 8 mismatch:** Older tModLoader GitHub Actions snippets specify `dotnet-version: '6.0.x'`. Terraria 1.4.4 tModLoader now runs on **.NET 8.0** — using the wrong SDK version in CI breaks builds immediately.
- **Linux case-sensitivity:** Local dev on Windows ignores case (`using progression.Common;`), whereas GitHub Actions `ubuntu-latest` is strictly case-sensitive and fails compilation if folder/namespace/using/texture paths differ in capitalization.
- **`.hjson` localization syntax & key drift:** tModLoader 1.4.4 auto-populates `.hjson` files when built locally inside tModLoader, but with **no local tModLoader build** in this environment, mismatched keys, duplicate keys inside the same HJSON object, unescaped colons/quotes, or missing `pt-BR` fallback entries can silently break text or fail parsing.
- **Stale `build.txt` / `Mod` class name mismatch:** If the `Mod` class namespace/name doesn't match the `.csproj` / `.tmod` internal name (`Progression`), tModLoader fails to load the mod or splits localization/config folders unexpectedly.

**How to avoid:**
1. In the **very first setup phase**, remove/archive `SignatureEquipmentDeluxe.csproj`, retire legacy `Common/` files cleanly (after extracting any reference math formulas needed), and ensure **exactly one** `Progression.csproj` and `Progression.sln` match `build.txt` and `public class Progression : Mod`.
2. Add a GitHub Actions workflow (`.github/workflows/build.yml`) targeting **.NET 8.0** and verifying build compilation cleanly on `push`/`pull_request` (since local Android Termux+proot has no `.NET SDK`).
3. Enforce strict PascalCase matching between folders, C# namespaces, `using` statements, and asset paths (`ModContent.Request<Texture2D>`).
4. Keep `Localization/en-US.hjson` and `Localization/pt-BR.hjson` cleanly structured with a quick Python/Node static lint check (possible right here in Termux!) verifying balanced braces, no duplicate keys, and `en-US` ↔ `pt-BR` key parity before pushing to CI.

**Warning signs:**
- Multiple `.csproj` files in repo root or leftover `.disabled` / legacy `.cs` files picked up by MSBuild's default `**/*.cs` glob.
- `dotnet-version: 6.0` in CI YAML.
- Raw `Mods.Progression...` strings appearing in tooltips/UI or missing `pt-BR` keys.
- Asset load errors on Linux CI / Steam Deck due to casing mismatch.

**Phase to address:**
Phase 1 / Repository Cleanup, Project Scaffold & CI Pipeline.

---

## Technical Debt Patterns

Shortcuts that seem reasonable but create long-term problems.

| Shortcut | Immediate Benefit | Long-term Cost | When Acceptable |
|----------|-------------------|----------------|-----------------|
| Storing XP/energy in `Dictionary<Item, Data>` on a `ModSystem` instead of `GlobalItem` | Avoids `InstancePerEntity` / `Clone` boilerplate | Massive memory leaks, breaks save/load (`TagCompound`), breaks Multiplayer sync, breaks item drops/chests | **Never** |
| Sending `ModPacket` on every `OnHitNPC` | Simple mental model, instant updates | Network flooding during fast combat/worm bosses, high ping, server disconnects | **Never** — batch/throttle at 4–6 Hz |
| Calling `Main.LocalPlayer` directly in `Global*` / `ModSystem` | Slightly shorter code | Guaranteed dedicated-server crashes and wrong-player bugs in MP | **Never** |
| Deferring Multiplayer & `!Main.dedServ` guards to a "MP Polish Phase" | Faster SP prototype | Painful rewrite of every hook, packet, config, and UI system | **Never** (per `PROJECT.md`: SP+MP from v1) |
| Hard-coding item exclusions in C# `switch` statements | Quick fix for 1–2 broken Calamity items | Unmaintainable as mods update; users can't tweak balance | Only as sane defaults; always back with `ModConfig` blacklist/overrides |
| Copying legacy `SignatureEquipmentDeluxe` files wholesale and patching bugs | Feels faster than greenfield | Re-imports accumulated agent errors, duplicate systems, and stale naming | **Never** (consult math formulas only) |
| Skipping `en-US`/`pt-BR` localization keys during feature phases | Slightly faster feature PRs | Hard-coded strings scattered across C# files; tedious rewrite before release | Only for internal debug logs |

---

## Integration Gotchas

| Integration | Common Mistake | Correct Approach |
|-------------|----------------|------------------|
| **Calamity Mod** | Assuming only vanilla `DamageClass` types exist or stacking multiplicative bonuses unchecked | Use `CountsAsClass(...)`, keep scaling additive by default with hard caps, expose item/mod blacklists for post-Moon Lord extremes and stackable Rogue weapons |
| **Thorium Mod** | Breaking Bard inspiration / Healer radiant mechanics or custom `UseTimeMultiplier` behavior | Test generic `DamageClass` compatibility, clamp `UseTimeMultiplier`, allow per-item/per-type disabling via `ModConfig` |
| **tModLoader 1.4.4 Localization** | Using deprecated `ModTranslation` / `DisplayName.SetDefault()` in C# | Use `.hjson` files under `Localization/en-US.hjson` and `Localization/pt-BR.hjson` matching strict `Mods.Progression.*` hierarchy |
| **GitHub Actions CI** | Using outdated `.NET 6.0` SDK or ignoring Linux path case-sensitivity | Target `.NET 8.0`, clean duplicate `.csproj` files, enforce exact casing on all namespaces/paths/assets |
| **ModConfig Multiplayer** | Reading `ConfigScope.ClientSide` inside server logic or forgetting `AcceptClientChanges` validation | Split gameplay settings into `ServerSide` config and visuals/audio/HUD into `ClientSide` config |
| **Dedicated Server (`tModLoaderServer`)** | Loading `Effect` shaders / `Texture2D` / `UserInterface` unconditionally in `Load()` | Guard all visual/audio/UI loading and runtime calls with `!Main.dedServ` / `Main.netMode != NetmodeID.Server` |

---

## Performance Traps

| Trap | Symptoms | Prevention | When It Breaks |
|------|----------|------------|----------------|
| Unfiltered `GlobalItem` (`AppliesToEntity` missing) | High RAM usage, slow inventory/chest/world load, GC pauses | Override `AppliesToEntity` to target eligible equipment only; override `NeedsSaving` to skip unprogressed items | Heavy modpacks (Calamity + Thorium = 10k+ items) |
| Calling `WorldGen.CheckRoom` or uncached BFS every tick | Dedicated server TPS drops sharply during zone events | Bounded BFS (max ~500 tiles), local scratch buffers, throttled to every 15–30 ticks, run only for players inside active zones | 1+ active zone with 4+ players in Multiplayer |
| Unbounded combat XP particle orbs / dust | FPS plunges during invasions, worm bosses, or zenith/piercing weapons | Cap max active orbs/particles per client, coalesce multiple small XP drops into one orb, respect `ClientSide` quality toggle | Invasions / multi-hit boss fights (100+ hits/sec) |
| Packet-per-hit XP syncing | Latency spikes, packet buffer overflow, rubber-banding | Accumulate dirty XP deltas server-side and flush compact batched packets every 10–15 ticks | Fast weapons + 4+ players in MP |
| Bloated `TagCompound` writes | Large `.plr`/`.wld` files, slow save/load | Omit default/zero fields in `SaveData`, keep keys concise, return `false` from `NeedsSaving` for untouched gear | Mid/late-game playthroughs with full chests |
| Heavy dynamic tooltip reflection/string building every frame | Stuttering when hovering over items in inventory | Only compute/cache tooltip lines for the hovered item in `ModifyTooltips` without allocating unnecessary collections or calling heavy stat simulations per line | Large inventories with 40+ modded tooltips |

---

## Security Mistakes

| Mistake | Risk | Prevention |
|---------|------|------------|
| Trusting client packets for XP/energy amounts, extraction, transfer, or overcharge | Cheating/duping via spoofed `ModPacket`s or race conditions in MP | Server validates inventory slots, item existence, energy balance, player alive state, and bounds; server alone mutates authoritative state |
| Non-atomic energy transfer (credit destination before verifying/deducting source) | Infinite energy duplication glitch | Perform validate → deduct source → credit destination synchronously in one server-side transaction |
| Unbounded array/slot index read from `BinaryReader` | Server crash (`IndexOutOfRangeException`) via malformed packet | Bounds-check `whoAmI`, inventory slot index, zone index, and numeric amounts (reject negative/NaN/Infinity) |
| Allowing lethal radioactive blasts inside world spawn with zero safeguard | Griefing players can trap everyone in a spawn-death loop or wipe all Town NPCs | Add `ModConfig` controls for spawn/town-NPC protection, max active zones, and zone damage scaling |

---

## UX Pitfalls

| Pitfall | User Impact | Better Approach |
|---------|-------------|-----------------|
| Sensory juice overload (excessive screen shake, flashing, dense aura particles) | Eye strain, motion sickness, unreadable boss projectiles (bullet hell!) | Subtle default values, client-side toggles/sliders for shake, flash, particles, auras, and HUD opacity |
| Massive unreadable tooltips | Item stats buried under 20 lines of progression text | Compact core summary line by default; expand detailed stats/formulas when holding `Shift` |
| Unfair/ambiguous shelter death | Player dies inside their house with no warning why | Clear HUD status badge (`SHELTERED` / `EXPOSED`) + audio/visual countdown telegraph during zone escalation |
| Silent punitive energy/gear loss on death | Feels broken or unfair rather than exciting risk-reward | Crisp death summary notification + configurable `ModConfig` presets (Casual / Balanced / Hardcore) |
| Unclear XP attribution during co-op | Players feel penalized for playing support/summoner/tank | Fair co-op shared XP option + clear floating orb visuals showing XP flowing to the earning gear |

---

## "Looks Done But Isn't" Checklist

- [ ] **Clean Build Scaffold:** Only `Progression.csproj` exists (`SignatureEquipmentDeluxe.csproj` and legacy `Common/` removed), CI uses `.NET 8.0`, and zero case-sensitivity mismatches exist between namespaces, folders, and asset paths.
- [ ] **Instancing & Cloning:** `InstancePerEntity => true` verified, `Clone` safely copies all fields (no shared mutable reference types), `AppliesToEntity` filters non-equipment, `NeedsSaving` skips untouched items.
- [ ] **Stacking Safety:** Dragging leveled/overcharged stackables onto plain stacks (and vice versa) and splitting stacks does not duplicate or destroy energy/XP.
- [ ] **Dedicated-Server Safety:** Zero unguarded `Main.LocalPlayer`, `SoundEngine`, `Dust`, `CombatText`, `Effect`, `Texture2D`, or `UI` calls in server-reachable code paths.
- [ ] **Multiplayer Sync:** Fast-hitting weapons and worm bosses do not flood `ModPacket`s; XP/streaks/overcharge/zones work identically in Singleplayer, Host & Play, and Dedicated Server.
- [ ] **Projectile Attribution:** Minions, sentries, melee swing projectiles, and secondary sub-projectiles attribute XP to their originating weapon even after swapping held items.
- [ ] **Kill/Death Credit:** `GlobalNPC.OnKill` handles co-op credit and anti-farm server-side; visual death bursts run only on clients (`HitEffect` / packet).
- [ ] **Cross-Mod Scaling:** `StatModifier` uses safe additive defaults with hard caps; `UseTimeMultiplier` is clamped; `ModifyShootStats` guards `NaN`/`Infinity`; `CountsAsClass` respects modded damage classes.
- [ ] **Radioactive Shelter:** Shelter BFS uses local scratch arrays (never `WorldGen.CheckRoom`), is throttled/cached, prevents 1-wall open-air cheese, and visibly displays `SHELTERED` vs. `EXPOSED`.
- [ ] **Localization Parity:** `Localization/en-US.hjson` and `Localization/pt-BR.hjson` have valid syntax, no duplicate keys, and matching key sets.

---

## Recovery Strategies

| Pitfall | Recovery Cost | Recovery Steps |
|---------|---------------|----------------|
| Shared mutable state / shallow `Clone` discovered late | HIGH | Audit all `GlobalItem`/`GlobalProjectile` fields, replace mutable collections with value types/structs, add deep-copy `Clone` |
| Legacy `.csproj` / namespace mess breaking CI | LOW–MEDIUM | Delete duplicate `.csproj`, isolate/remove legacy `Common/` files, align root namespace to `Progression`, verify via GitHub Actions |
| Packet flooding in MP | MEDIUM | Introduce server-side dirty-delta buffer flushed at 10–15 tick interval; replace per-hit `ModPacket` calls with queue pushes |
| Dedicated server crashes from juice/UI | MEDIUM | Audit all `Load()`, `OnKill()`, `HandlePacket()`, and `Global*` hooks for `!Main.dedServ` / `NetmodeID.Server` guards; split `ModConfig` scopes |
| Shelter check lag or unfair deaths | LOW–MEDIUM | Replace `WorldGen.CheckRoom` with bounded local BFS, add 15–30 tick throttle + HUD indicator, tune wall/roof tolerance |
| Weapon-swap XP exploit | MEDIUM | Store weapon UID on `GlobalItem` and capture `(owner, itemType, weaponUid)` in `GlobalProjectile.OnSpawn` via `IEntitySource` |

---

## Pitfall-to-Phase Mapping

| Pitfall | Prevention Phase | Verification |
|---------|------------------|--------------|
| P9: Duplicate `.csproj`, legacy files, `.NET 8` CI & `.hjson` lint | Phase 1: Scaffold, Cleanup & CI | GitHub Actions `.NET 8` build green; single `.csproj`; HJSON lint passes |
| P1: `GlobalItem.InstancePerEntity`, `Clone`, `AppliesToEntity`, `NeedsSaving` | Phase 1: Core Item Data Model | Code audit confirms value-type fields or deep `Clone`, `AppliesToEntity` filter, `NeedsSaving` check |
| P2: Stackable `CanStack` / `OnStack` / `SplitStack` data loss & dupes | Phase 1–2: Item Model & Energy Transfer | Static/logic review of stack merge & split paths preventing energy dupe/loss |
| P3: `NetSend`/`NetReceive` vs. batched `ModPacket` & server authority | Phase 1: Netcode Foundation (enforced in all phases) | Packet router enum, paired read/write helpers, bounds checks, delta-batch queue verified |
| P4: Dedicated-server crashes (`!Main.dedServ`, `Main.LocalPlayer`, config scope) | Phase 1: Config Split & Phase 5: Juice/UI | Static grep shows zero unguarded client calls on server paths; `ClientSide` vs `ServerSide` split |
| P6: `IEntitySource` projectile attribution (minions/turrets/sub-projectiles) | Phase 2: Combat XP & Attribution | `GlobalProjectile.OnSpawn` traces `EntitySource_ItemUse` and `EntitySource_Parent` without holding live `Item` refs |
| P7: `OnKill` server-only, `CheckDead` vs `Kill`, co-op XP credit & anti-farm | Phase 2: XP/Streaks & Phase 4: Death Hazards | Server-side damage tracking & kill logic; visuals strictly in `HitEffect`/client packet |
| P5: `StatModifier`, `UseTimeMultiplier` clamp, `ModifyShootStats` NaN, Calamity/Thorium | Phase 2: Scaling Math & Phase 6: Cross-Mod Hardening | Additive defaults, hard caps, `MathHelper.Clamp`, `IsNaN` guards, `CountsAsClass`, blacklist config |
| P8: Radioactive zone shelter BFS, `Main.wallHouse`, NPC proximity, throttling | Phase 4: Radioactive Zones & Leveled Enemies | Bounded BFS (no `WorldGen.CheckRoom`), 15–30 tick throttle, spawn protection config, HUD status |

---

## Sources

- tModLoader 1.4.4 Official Wiki & API Docs — `GlobalItem` (`InstancePerEntity`, `Clone`, `CanStack`, `OnStack`, `AppliesToEntity`, `NeedsSaving`, `SaveData`/`LoadData`), `StatModifier`, `ModPacket`, `IEntitySource`, `GlobalNPC.OnKill`
- tModLoader GitHub / Documentation — Multiplayer Networking Guide (`NetmodeID`, `Main.dedServ`, `HandlePacket` server-authority model) and Localization 1.4.4 `.hjson` migration docs
- Community Compatibility Wisdom — Calamity/Thorium `DamageClass` (`CountsAsClass`), post-Moon Lord scaling caps, minion `ModifyWeaponDamage` quirk in tML 1.4.4, and housing/shelter BFS performance patterns
- Local repo inspection — Confirmed presence of duplicate `Progression.csproj` & `SignatureEquipmentDeluxe.csproj`, legacy `Common/`, and missing `.github/workflows/` CI pipeline

---
*Pitfalls research for: Progression (Terraria / tModLoader 1.4.4 .NET 8)*
*Researched: 2026-12-23*
