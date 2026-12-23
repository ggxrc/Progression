using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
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

	// Baseline: the preset and governed values as last loaded or applied. Comparing against it tells a new
	// preset selection apart from a manual edit of a governed field.
	// Private, so neither saved nor shown in the config UI. They carry no Newtonsoft ignore attribute because
	// that makes tModLoader's mod compiler emit CS1701 warnings, which a pragma does not suppress.
	private DifficultyPreset _lastPreset;
	private bool _applyingPreset;
	private string _lastGovernedSnapshot;

	public ServerConfig() => CaptureBaseline();

	// Applies a named profile to every governed field. Custom, and any unknown value, changes nothing.
	// Does not save: a caller outside the config UI must follow up with SaveChanges().
	public void ApplyPreset(DifficultyPreset preset)
	{
		if (preset is not (DifficultyPreset.Balanced or DifficultyPreset.Casual or DifficultyPreset.Hardcore))
			return;

		T Pick<T>(T balanced, T casual, T hardcore) => preset switch
		{
			DifficultyPreset.Casual => casual,
			DifficultyPreset.Hardcore => hardcore,
			_ => balanced
		};

		_applyingPreset = true;
		try
		{
			Preset = preset;
			GlobalExpMultiplier = Pick(1.0f, 1.5f, 0.75f);
			ExpOnHitFactor = Pick(0.2f, 0.3f, 0.1f);
			ExpOnKillBonus = Pick(1.0f, 1.35f, 0.8f);
			BaseExpPerLevel = Pick(100, 75, 140);
			ExpCurveExponent = Pick(1.35f, 1.2f, 1.55f);
			CoopSharedExpPercent = Pick(0.5f, 0.75f, 0.25f);
			WeaponMaxLevel = Pick(100, 120, 80);
			ArmorMaxLevel = Pick(100, 120, 80);
			AccessoryMaxLevel = Pick(50, 60, 40);
			DamagePerLevelPercent = Pick(1.5f, 2.0f, 1.0f);
			CritPer10Levels = Pick(1.0f, 1.5f, 0.5f);
			UseSpeedCapMultiplier = Pick(0.5f, 0.4f, 0.65f);
			EnemyLevelScaleMultiplier = Pick(1.0f, 0.75f, 1.35f);
			EnemyBonusExpPerLevel = Pick(0.05f, 0.07f, 0.04f);
			BossLevelScaleClamp = Pick(0.5f, 0.35f, 0.75f);
			MaxEventExpMultiplier = Pick(4.0f, 5.0f, 3.0f);
			KillStreakWindowSeconds = Pick(8, 12, 6);
			EnableAntiFarm = Pick(true, false, true);
			BlockStatueExp = Pick(true, false, true);
			CaptureBaseline();
		}
		finally
		{
			_applyingPreset = false;
		}
	}

	// Records the baseline only, so a saved Custom config is never overwritten on load.
	public override void OnLoaded() => CaptureBaseline();

	public override void OnChanged()
	{
		if (_applyingPreset)
			return;

		if (Preset != _lastPreset)
			ApplyPreset(Preset);
		else if (Preset != DifficultyPreset.Custom && CaptureGovernedSnapshot() != _lastGovernedSnapshot)
			Preset = DifficultyPreset.Custom;

		CaptureBaseline();
	}

	// tModLoader writes the JSON (and, from a multiplayer client, sends it) before it calls OnChanged, and
	// does not call OnChanged at all for a save from the main menu. Reconcile the edited copy here so the
	// file and the server receive the applied preset or the flip to Custom.
	[OnSerializing]
	private void ReconcileBeforeSerializing(StreamingContext context) => OnChanged();

	// Whatever was just loaded is the new baseline: tModLoader re-reads the file into the live instance.
	[OnDeserialized]
	private void RebaseAfterDeserializing(StreamingContext context) => CaptureBaseline();

	private void CaptureBaseline()
	{
		_lastPreset = Preset;
		_lastGovernedSnapshot = CaptureGovernedSnapshot();
	}

	// Every field ApplyPreset writes, except Preset itself.
	private string CaptureGovernedSnapshot() => string.Create(CultureInfo.InvariantCulture,
		$"{GlobalExpMultiplier}|{ExpOnHitFactor}|{ExpOnKillBonus}|{BaseExpPerLevel}|{ExpCurveExponent}|{CoopSharedExpPercent}|{WeaponMaxLevel}|{ArmorMaxLevel}|{AccessoryMaxLevel}|{DamagePerLevelPercent}|{CritPer10Levels}|{UseSpeedCapMultiplier}|{EnemyLevelScaleMultiplier}|{EnemyBonusExpPerLevel}|{BossLevelScaleClamp}|{MaxEventExpMultiplier}|{KillStreakWindowSeconds}|{EnableAntiFarm}|{BlockStatueExp}");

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
