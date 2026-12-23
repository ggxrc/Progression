<!-- GSD:project-start source:PROJECT.md -->

## Project

**Progression**

**Progression** is a clean rewrite of a Terraria / tModLoader (1.4.4 / .NET 8) progression mod that treats **EXP as a tangible energetic element** players absorb through combat and (in v2) actively manipulate (extract, transfer, infuse, and overcharge) to empower equipment. **V1** cleanly rewrites all existing `Common/` systems (foundation/CI/configs, EXP-as-Energy equipment progression, world progression & leveled enemies, dynamic events/kill streaks/anti-farm, and visual effects/sensory juice with optional **Terraria Overhaul** synergy). **V2** introduces brand-new mechanics — overcharge/instability, death consequences, radioactive energy zones, active EXP manipulation UI, prestige, world anomalies, analytics, and curated modpack presets — all governed by modular `ModConfig` controls for both Singleplayer and synchronized Multiplayer.

**Core Value:** Treat EXP as a kinetic, manipulable energetic element that empowers equipment through rewarding growth, clean world scaling, and unmistakable sensory juice — playable cleanly from early game to Moon Lord in both Singleplayer and Multiplayer.

### Constraints

- **Tech Stack:** Terraria 1.4.4.x / tModLoader (.NET 8.0 / C#) — follow canonical tModLoader hooks (`Mod`, `GlobalItem`, `GlobalProjectile`, `GlobalNPC`, `ModPlayer`, `ModSystem`, `ModConfig`, `ModPacket`)
- **Terminology:** Always use **`EXP`** (never `XP`) across code, schemas, tooltips, configs, HUDs, commands, localization, and docs
- **Optional Companion Mod:** **Terraria Overhaul** is an optional companion (`sortAfter = TerrariaOverhaul` + runtime `ModLoader.TryGetMod`), never a compile-time DLL dependency
- **Multiplayer:** Client/server authority and packet synchronization must be built into every system from the start, with dedicated-server safety (`!Main.dedServ` guards for visuals/audio/UI)
- **Cross-Mod Compatibility:** Avoid destructive overrides of vanilla/modded items; respect `GlobalItem` instancing/cloning, item stacking safety, and expose blacklists/overrides for mods like Calamity and Thorium
- **Build & Verification:** No local `.NET` build available in this environment — rely on GitHub Actions CI or remote build; keep phases cleanly structured and free of speculative bloat (Ponytail + GSD)
- **Theme Cohesion:** All high-risk modifiers and hazards (in v2) stem from EXP-as-energy (overcharge/instability/radiation), not a separate Rune item system

<!-- GSD:project-end -->

<!-- GSD:stack-start source:research/STACK.md -->

## Technology Stack

## Recommended Stack

### Core Technologies

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| **tModLoader (Terraria 1.4.4.x)** | Latest stable `1.4.4` release (GitHub `tModLoader/tModLoader` releases) | Mod loader runtime, MSBuild targets, and canonical game hooks | Standard host runtime for Terraria 1.4.4 mods; exposes `Mod`, `GlobalItem`, `GlobalProjectile`, `GlobalNPC`, `ModPlayer`, `ModSystem`, `ModConfig`, `TagCompound`, and `ModPacket`. |
| **.NET SDK** | `8.0.x` (`<TargetFramework>net8.0</TargetFramework>`) | Compiler & runtime for tModLoader 1.4.4 | tModLoader 1.4.4 runs on .NET 8. Use `LangVersion=latest` and `PlatformTarget=AnyCPU` in `Progression.csproj` so CI and desktop contributors share identical language semantics. |
| **tModLoader MSBuild Integration** | `..\tModLoader.targets` (via `<Import Project="..\tModLoader.targets" />`) | Resolves FNA, ReLogic, Terraria, and tModLoader assembly references + `.tmod` packaging | Canonical project file wiring expected by tModLoader's IDE and build pipeline. Avoid hardcoding DLL paths from a local Steam directory. |
| **Mod Metadata (`build.txt`)** | tModLoader 1.4.4 format | Defines `displayName`, `author`, `version`, `hideCode`, `hideResources`, `includeSource`, `buildIgnore` | Single source of truth for mod identity (`Progression`, author `ggxrc`). Keep `buildIgnore = *.csproj.*, *.user, .planning/*, .github/*, docs/*, ENVIRONMENT.md` so non-mod files are never packed into `.tmod`. |
| **Persistence (`Terraria.ModLoader.IO.TagCompound`)** | Built-in (`tModLoader 1.4.4`) | NBT-like key-value serialization for `GlobalItem`, `ModPlayer`, and `ModSystem` | Zero-dependency, save-safe persistence wired directly into Terraria's `.plr` and `.wld` save lifecycle (`SaveData`/`LoadData`, `SaveWorldData`/`LoadWorldData`). Write only non-default values to keep save files compact. |
| **Configuration (`Terraria.ModLoader.Config.ModConfig`)** | Built-in (`tModLoader 1.4.4`) | Modular player/server tuning with automatic UI generation & multiplayer sync | Split cleanly into two classes: `ServerSide` (`ConfigScope.ServerSide`) for XP/scaling/overcharge/radiation/anti-farm rules and `ClientSide` (`ConfigScope.ClientSide`) for particle density, screen shake, audio volume, and HUD/glow toggles. |
| **Networking (`ModPacket` + `NetSend`/`NetReceive`)** | Built-in (`tModLoader 1.4.4`) | Client↔Server authoritative sync and entity/world replication | Built directly into `Mod`, `GlobalItem`, `GlobalNPC`, `GlobalProjectile`, and `ModSystem`. Use a `byte` message-type enum in `Mod.HandlePacket(BinaryReader, int)` with strict read/write ordering and `!Main.dedServ` guards around all visuals/audio/UI. |
| **UI & Tooltips (`Terraria.UI` + `ModifyTooltips`)** | Built-in (`UIState`, `UserInterface`, `UIElement`, `LegacyGameInterfaceLayer`) | Custom energy HUD, extraction/infusion panel, and dynamic item tooltip lines | No third-party UI library needed. Hook `ModSystem.UpdateUI` and `ModSystem.ModifyInterfaceLayers` (initialized only when `!Main.dedServ`), and add dynamic energy/level/overcharge lines via `GlobalItem.ModifyTooltips`. |
| **Sensory Juice APIs (FNA / Terraria Built-ins)** | Built-in (`tModLoader 1.4.4`) | Particles, audio, screen shake, inventory glow | `Dust.NewDust*` (or custom lightweight particle pool drawn in `SpriteBatch`), `SoundEngine.PlaySound(SoundStyle, Vector2?)`, `Main.instance.CameraModifiers.Add(new PunchCameraModifier(...))` with `uniqueIdentity`, and `GlobalItem.PostDrawInInventory` / `PreDrawInInventory`. |
| **Localization (`HJSON`)** | Built-in (`Localization/en-US_Mods.Progression.hjson` & `pt-BR_Mods.Progression.hjson`) | All display text, tooltips, config labels, HUD strings, and status messages | Required tModLoader 1.4.4 localization format. With the `_Mods.Progression` filename prefix, do **not** wrap keys in `Mods: { Progression: { ... } }`. |

### Supporting Libraries

| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| **`tModLoader.CodeAssist`** (NuGet) | `0.1.5` | Roslyn analyzers & code fixes for common tModLoader 1.4.4 mistakes | Include in `Progression.csproj` (`<PackageReference Include="tModLoader.CodeAssist" Version="0.1.5" />`) — catches missing `InstancePerEntity`, obsolete hooks, and analyzer issues during CI builds with zero runtime cost. |
| **Additive `SpriteBatch` Textures (PNG)** | N/A (mod assets) | Glows, energy orbs, auras, and projectile trails | **Default choice** over custom HLSL shaders for v1: works identically on Windows/Linux/macOS, needs no shader compiler in CI, and never hits MojoShader errors. |
| **MGCB (`dotnet-mgcb`)** | Optional (only if custom `.fx` shaders are added later) | Compiles HLSL `.fx` → uncompressed `.xnb` compatible with FNA/MojoShader | Defer until a specific visual effect cannot be achieved with additive textures. When used, compile with **Platform: Windows**, **Graphics Profile: Reach**, **Compress Content: false**. |

### Development Tools

| Tool | Purpose | Notes |
|------|---------|-------|
| **GitHub Actions (`windows-latest` runner)** | Headless CI build & compile validation of `Progression.tmod` | Essential because the local Termux/`proot` environment has no `.NET SDK` or tModLoader. Use `actions/setup-dotnet@v4` (`8.0.x`), download the official `tModLoader.zip` release from GitHub, run `dotnet ./tModLoader/tModLoader.dll -build <modSourceDir>`, and upload the `.tmod` artifact. |
| **Roslyn Compiler Warnings as Checks** | Catch nullable/type/obsolete hook errors in CI | Enable `<Nullable>disable</Nullable>` or explicit annotations consistently across the codebase; keep `<TreatWarningsAsErrors>false</TreatWarningsAsErrors>` initially or restrict to critical warnings so tModLoader analyzer info notes don't break CI. |
| **Single-Project Repository Layout** | Prevent duplicate `.csproj` drift | Keep **only** `Progression.csproj`, `Progression.sln`, and `build.txt`. Delete legacy `SignatureEquipmentDeluxe.csproj`, `.disabled` files, and retired `Common/` code as the rewrite replaces them. |

## Standard Project Files (Copy-Ready Reference)

### `Progression.csproj`

### `build.txt`

### GitHub Actions CI Skeleton (`.github/workflows/build.yml`)

## Core tModLoader 1.4.4 API Stack Mapping

| Subsystem | Canonical Hooks / Types | Key Rules |
|-----------|-------------------------|-----------|
| **Equipment Data & Combat** | `GlobalItem` (`InstancePerEntity => true`, `Clone`, `SaveData`, `LoadData`, `NetSend`, `NetReceive`, `ModifyWeaponDamage`, `ModifyWeaponCrit`, `UseSpeedMultiplier`, `ModifyTooltips`, `PostDrawInInventory`) | Always override `Clone(Item from, Item to)` — without it, stacking, crafting, and shift-clicking silently wipe energy/level data. Guard `InstancePerEntity` data carefully for stackable items. |
| **Projectiles** | `GlobalProjectile` (`InstancePerEntity => true`, `OnSpawn`, `AI`, `OnHitNPC`, `PostDraw`, `SendExtraAI`, `ReceiveExtraAI`) | Snapshot source weapon/item energy stats in `OnSpawn` using `IEntitySource` (`EntitySource_ItemUse` / `EntitySource_ItemUse_WithAmmo`) so switching weapons mid-flight never corrupts damage or trail visuals. |
| **Enemies & Leveled Scaling** | `GlobalNPC` (`InstancePerEntity => true`, `OnSpawn`, `SetDefaults`, `AI`, `OnKill`, `HitEffect`, `SendExtraAI`, `ReceiveExtraAI`) | Apply radioactive zone & world progression scaling server-side in `OnSpawn` (or via `NetSend`/`SendExtraAI` flags) so clients see matching HP/auras/labels. |
| **Player State & Streaks** | `ModPlayer` (`SaveData`, `LoadData`, `CopyClientState`, `SendClientChanges`, `SyncPlayer`, `ResetEffects`, `PostUpdate`, `OnHurt`, `Kill`, `OnRespawn`) | Store kill streaks, active energy buffer, instability state, and HUD preferences per player. Use `Kill` / `PreKill` cleanly for overcharge death consequences and radioactive zone spawning on the server. |
| **World State, Zones & UI** | `ModSystem` (`ClearWorld`, `SaveWorldData`, `LoadWorldData`, `NetSend`, `NetReceive`, `PostUpdateWorld`, `UpdateUI`, `ModifyInterfaceLayers`) | Track active radioactive energy zones, boss/event kill flags, and world difficulty tier in `ModSystem`. Reset static state in `ClearWorld()` and clear UI/asset refs in `Unload()` to prevent cross-world leaks. |
| **Config & Live Updates** | `ModConfig` (`Mode => ConfigScope.ServerSide` / `ClientSide`, `[DefaultValue]`, `[Range]`, `[ReloadRequired]`, `NeedsReload`, `OnChanged`, `AcceptClientChanges`) | Never mark balance sliders `[ReloadRequired]` — let them live-update via `OnChanged()`. Reserve `[ReloadRequired]` strictly for hooks that alter content registration. In `ServerSide` configs, enforce server/admin policy in `AcceptClientChanges`. |
| **Visuals & Juice** | `Dust`, `SoundEngine.PlaySound(SoundStyle, Vector2?)`, `PunchCameraModifier` via `Main.instance.CameraModifiers.Add(...)`, `PreDrawInInventory` / `PostDrawInInventory` | Always check `if (Main.dedServ) return;` (and client config toggle) before spawning dust, particles, sounds, camera shake, or drawing. Use `uniqueIdentity` on `PunchCameraModifier` so rapid hits don't stack nauseating shake infinitely. |
| **Localization** | `Language.GetTextValue("Mods.Progression.<Key>")` backed by `Localization/en-US_Mods.Progression.hjson` and `Localization/pt-BR_Mods.Progression.hjson` | Never hardcode player-facing strings in C#. Keep exact key parity between `en-US` and `pt-BR`. |

## Alternatives Considered

| Recommended | Alternative | When to Use Alternative |
|-------------|-------------|-------------------------|
| **Additive `SpriteBatch` glow textures (PNG)** | Custom HLSL shaders (`.fx` → `.xnb` via MGCB) | Only if you need screen-space distortion, chromatic aberration, or complex UV-scrolling radioactive domes that cannot be approximated with layered additive sprites. |
| **`windows-latest` GitHub Actions runner** | `ubuntu-latest` GitHub Actions runner | Only after verifying a specific tModLoader release builds cleanly headless on Linux; `windows-latest` avoids FNA/native library and asset-packaging edge cases on CI. |
| **Built-in `ModPacket` + `NetSend`/`NetReceive`** | Third-party networking library (e.g., `NetEasy`) | Never needed for `Progression` — a compact `byte` packet enum + typed `ModPacket` helpers is simpler, zero-dependency, and easier to audit for dedicated-server safety. |
| **Built-in `Terraria.UI` (`UIState`/`UIElement`)** | External UI frameworks | Only for massive desktop-style inventory editors; `Progression`'s energy HUD and infusion/extraction panel fit cleanly in lightweight native `UIState` / `UIPanel` / `UIText` elements. |
| **Direct `dotnet tModLoader.dll -build`** | Third-party MSBuild SDKs (e.g., `tml-build`) | Only if you need advanced multi-mod workspace builds outside tModLoader's standard release tarball; official `tModLoader.dll -build` matches what players run. |

## What NOT to Use

| Avoid | Why | Use Instead |
|-------|-----|-------------|
| **`.NET 6.0` target framework (`net6.0`)** | Outdated — tModLoader 1.4.4 migrated to `.NET 8.0`. Building against `net6.0` breaks compatibility with current tModLoader releases. | `<TargetFramework>net8.0</TargetFramework>` and `dotnet-version: '8.0.x'` in CI. |
| **Legacy `Common/` `Signature*` architecture & duplicate `.csproj` files** | Repository currently has both `Progression.csproj` and `SignatureEquipmentDeluxe.csproj`, plus `.disabled` files. Inheriting them drags in dead references and naming conflicts. | Single clean `Progression.csproj`, `Progression.sln`, and `build.txt`. |
| **Repeating `Mods: { Progression: { ... } }` inside `*_Mods.Progression.hjson`** | When the filename already contains `_Mods.Progression`, tModLoader automatically scopes keys under `Mods.Progression`. Nesting it again silently breaks localization lookups and displays raw keys in-game. | Place top-level categories (`Configs:`, `UI:`, `Tooltips:`, `Status:`, `Items:`) directly inside `en-US_Mods.Progression.hjson` and `pt-BR_Mods.Progression.hjson`. |
| **Raw `.fxc` shader binaries or compressed `.xnb` shaders** | FNA's MojoShader backend throws `MOJOSHADER_compileEffect Error: Not an Effects Framework binary` on raw `.fxc` blobs and `NotImplementedException` (`DeflateStream`) on compressed `.xnb` files on Linux/macOS. | Additive PNG glow textures first; if a shader is strictly needed, compile via MGCB with `Platform: Windows`, `Profile: Reach`, `Compress Content: false`. |
| **Unconditional `Main.LocalPlayer`, `Main.spriteBatch`, `SoundEngine`, or `UIState` access** | Crashes dedicated servers (`Main.dedServ == true`) with `NullReferenceException` because servers have no graphics device, audio backend, UI, or local player. | Guard every client-side call with `!Main.dedServ` and isolate server state mutation from visual/audio dispatch. |
| **Un-cloned `InstancePerEntity` fields on `GlobalItem`** | Terraria clones items constantly (crafting, splitting stacks, shift-click, chest transfers). Omitting `Clone()` silently resets energy/level/overcharge data to zero. | Override `Clone(Item from, Item to)` and explicitly copy every persisted/synced field. |
| **Direct `Main.screenPosition` manipulation for screen shake** | Fights Terraria's camera lerping, zoom, and other mods' camera effects, causing jitter or permanent offset. | `Main.instance.CameraModifiers.Add(new PunchCameraModifier(...))` with a consistent `uniqueIdentity`. |
| **Hardcoded local Steam paths inside `.csproj`** | Breaks portability across machines and fails immediately in GitHub Actions CI. | `<Import Project="..\tModLoader.targets" />` (and standard `tModLoader.dll -build` in CI). |
| **Separate Rune item/slot system or legacy save compatibility** | Explicitly out of scope per `PROJECT.md` — bloats data model and fractures the XP-as-energy theme. | Unified XP-as-energy, overcharge, and instability model on `GlobalItem` / `ModPlayer` / `ModSystem`. |

## Stack Patterns by Variant

- Use **server-authoritative mutation**: clients request active energy actions (extract, transfer, infuse, overcharge) via `ModPacket`; the server validates costs/caps, mutates authoritative state, and broadcasts sync packets back.
- Never trust client-computed damage/XP deltas in `HandlePacket` without server-side bounds/rate checks.
- End/Begin `SpriteBatch` **only** when switching blend mode (e.g., `BlendState.Additive`) or shader, and always restore the default `SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.SamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.UIScaleMatrix` before returning so subsequent inventory slots don't render corrupted.
- Never assume vanilla-only `DamageClass` or fixed item IDs. Use `ModLoader.TryGetMod` (soft dependency) only if adding optional cross-mod presets, and expose configurable item/projectile blacklists and stat-scaling overrides in `ModConfig` using `ItemDefinition` (or `modName/itemName` strings).

## Version Compatibility

| Package / Component | Compatible With | Notes |
|---------------------|-----------------|-------|
| `tModLoader 1.4.4.x` (current stable) | `.NET 8.0` (`net8.0`) | Requires .NET 8 SDK for build/CI. Earlier 1.4.3 / early 1.4.4 used .NET 6 — do not mix. |
| `tModLoader.CodeAssist 0.1.5` | `tModLoader 1.4.4` / `.NET 8.0` | Latest verified NuGet version; analyzer-only dependency (not bundled into runtime). |
| `MGCB` (`Windows`, `Reach`, uncompressed `.xnb`) | Windows, Linux, macOS (`FNA` / `MojoShader`) | Cross-platform only when compression is `false` and profile is `Reach` (Shader Model 2.0). |
| `HJSON` `*_Mods.Progression.hjson` | `tModLoader 1.4.4+` | Hot-reloads in-game without full mod reload when edited locally. |

## Sources

- [Official tModLoader API Documentation (tModLoader.net)](https://docs.tmodloader.net/) — `GlobalItem`, `ModConfig`, `ModSystem`, `ModPacket`, `TagCompound`, `PunchCameraModifier`, `PostDrawInInventory`, Localization (HIGH confidence)
- [tModLoader GitHub Releases & Build Docs](https://github.com/tModLoader/tModLoader/releases) — `.csproj` / `tModLoader.targets` / `net8.0` / `-build` CLI behavior (HIGH for project format; MEDIUM for headless CI runner specifics until first GitHub Actions run passes)
- [NuGet: `tModLoader.CodeAssist` 0.1.5](https://www.nuget.org/packages/tModLoader.CodeAssist/) — package version verified (HIGH confidence)
- [Terraria Community Forums — tModLoader 1.4.4 Shader/FNA Cross-Platform Compilation](https://forums.terraria.org/) — MojoShader / `DeflateStream` uncompressed `.xnb` findings (MEDIUM confidence)

<!-- GSD:stack-end -->

<!-- GSD:conventions-start source:CONVENTIONS.md -->

## Conventions

Conventions not yet established. Will populate as patterns emerge during development.
<!-- GSD:conventions-end -->

<!-- GSD:architecture-start source:ARCHITECTURE.md -->

## Architecture

Architecture not yet mapped. Follow existing patterns found in the codebase.
<!-- GSD:architecture-end -->

<!-- GSD:skills-start source:skills/ -->

## Project Skills

No project skills found. Add skills to any of: `.agents/skills/`, `.agents/skills/`, `.cursor/skills/`, `.github/skills/`, or `.codex/skills/` with a `SKILL.md` index file.
<!-- GSD:skills-end -->

<!-- GSD:workflow-start source:GSD defaults -->

## GSD Workflow Enforcement

Before using Edit, Write, or other file-changing tools, start work through a GSD command so planning artifacts and execution context stay in sync.

Use these entry points:
- `/gsd-fast` for a trivial task inline, with no subagents and no PLAN.md
- `/gsd-quick` for small fixes, doc updates, and ad-hoc tasks
- `/gsd-debug` for investigation and bug fixing
- `/gsd-execute-phase` for planned phase work

Do not make direct repo edits outside a GSD workflow unless the user explicitly asks to bypass it.
<!-- GSD:workflow-end -->

<!-- GSD:profile-start -->

## Developer Profile

> Profile not yet configured. Run `/gsd-profile-user` to generate your developer profile.
> This section is managed by `generate-claude-profile` -- do not edit manually.
<!-- GSD:profile-end -->

## Project Git Rules

- Direct commits on the repository's default `origin` branch (`main` / `master`) are explicitly permitted in this project without asking for permission.
- Always verify the current branch is the default branch before committing, and never stage/commit local `ENVIRONMENT.md`.
- Do not run `git push` unless explicitly requested.
