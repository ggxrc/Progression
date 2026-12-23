using System.Collections.Generic;
using System.ComponentModel;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace Progression.Common.Configs;

// Every field needs [DefaultValue]: tModLoader omits default values from the JSON and repopulates them on load.
public class ServerConfig : ModConfig
{
	public override ConfigScope Mode => ConfigScope.ServerSide;

	[Header("Presets")]
	[DefaultValue(DifficultyPreset.Balanced)]
	public DifficultyPreset Preset = DifficultyPreset.Balanced;

	[Header("ExpProgression")]
	[Range(0.1f, 10f)]
	[DefaultValue(1.0f)]
	public float GlobalExpMultiplier = 1.0f;

	[Range(0f, 5f)]
	[DefaultValue(0.2f)]
	public float ExpOnHitFactor = 0.2f;

	[Range(0f, 5f)]
	[DefaultValue(1.0f)]
	public float ExpOnKillBonus = 1.0f;

	[Range(10, 5000)]
	[DefaultValue(100)]
	public int BaseExpPerLevel = 100;

	[Range(1.0f, 2.5f)]
	[DefaultValue(1.35f)]
	public float ExpCurveExponent = 1.35f;

	[Range(0f, 1f)]
	[DefaultValue(0.5f)]
	public float CoopSharedExpPercent = 0.5f;

	[Header("EquipmentScaling")]
	[Range(1, 500)]
	[DefaultValue(100)]
	public int WeaponMaxLevel = 100;

	[Range(1, 500)]
	[DefaultValue(100)]
	public int ArmorMaxLevel = 100;

	[Range(1, 500)]
	[DefaultValue(50)]
	public int AccessoryMaxLevel = 50;

	[Range(0f, 10f)]
	[DefaultValue(1.5f)]
	public float DamagePerLevelPercent = 1.5f;

	[Range(0f, 10f)]
	[DefaultValue(1.0f)]
	public float CritPer10Levels = 1.0f;

	[Range(0.25f, 1f)]
	[DefaultValue(0.5f)]
	public float UseSpeedCapMultiplier = 0.5f;

	[DefaultValue(true)]
	public bool EnableArmorScaling = true;

	[DefaultValue(true)]
	public bool EnableAccessoryScaling = true;

	[Header("WorldEnemies")]
	[DefaultValue(true)]
	public bool EnableWorldProgression = true;

	[DefaultValue(true)]
	public bool EnableLeveledEnemies = true;

	[Range(0.1f, 5f)]
	[DefaultValue(1.0f)]
	public float EnemyLevelScaleMultiplier = 1.0f;

	[Range(0f, 1f)]
	[DefaultValue(0.05f)]
	public float EnemyBonusExpPerLevel = 0.05f;

	[Range(0f, 2f)]
	[DefaultValue(0.5f)]
	public float BossLevelScaleClamp = 0.5f;

	[Header("EventsStreaksAntiFarm")]
	[DefaultValue(true)]
	public bool EnableEventMultipliers = true;

	[Range(1f, 10f)]
	[DefaultValue(4.0f)]
	public float MaxEventExpMultiplier = 4.0f;

	[DefaultValue(true)]
	public bool EnableKillStreaks = true;

	[Range(3, 30)]
	[DefaultValue(8)]
	public int KillStreakWindowSeconds = 8;

	[DefaultValue(true)]
	public bool EnableAntiFarm = true;

	[DefaultValue(true)]
	public bool BlockStatueExp = true;

	// Blacklists: an empty list excludes nothing. Entries are "ModName/InternalName" ("Vanilla/..." for
	// vanilla content), or a mod's internal name in ModBlacklist, compared ordinally (case-sensitive).
	[Header("Compatibility")]
	public List<string> ItemBlacklist = new();

	public List<string> NpcBlacklist = new();

	public List<string> ModBlacklist = new();

	[Header("Debug")]
	[DefaultValue(false)]
	public bool DebugMode;

	[DefaultValue(false)]
	public bool VerboseLogging;

	// The config UI edits a clone, so the lists must not be shared with the live instance.
	public override ModConfig Clone()
	{
		var clone = (ServerConfig)base.Clone();
		clone.ItemBlacklist = new List<string>(ItemBlacklist);
		clone.NpcBlacklist = new List<string>(NpcBlacklist);
		clone.ModBlacklist = new List<string>(ModBlacklist);
		return clone;
	}

	public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)
	{
		if (Main.netMode == NetmodeID.Server
			&& (whoAmI < 0 || whoAmI >= Main.maxPlayers || !NetMessage.DoesPlayerSlotCountAsAHost(whoAmI)))
		{
			message = NetworkText.FromKey("Mods.Progression.Configs.ServerConfig.Errors.NotHost");
			return false;
		}

		return true;
	}
}
