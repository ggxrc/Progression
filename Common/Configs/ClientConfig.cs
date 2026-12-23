using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace Progression.Common.Configs;

// Local presentation preferences only; dedicated-server logic must not read this config.
// Every field needs [DefaultValue]: tModLoader omits default values from the JSON and repopulates them on load.
public class ClientConfig : ModConfig
{
	public override ConfigScope Mode => ConfigScope.ClientSide;

	[Header("TooltipsHud")]
	[DefaultValue(true)]
	public bool ShowItemLevel = true;

	[DefaultValue(true)]
	public bool ShowItemExp = true;

	[DefaultValue(true)]
	public bool ShowDetailedStats = true;

	[DefaultValue(true)]
	public bool ShowKillStreakHud = true;

	[DefaultValue(true)]
	public bool ShowWorldLevelNotifications = true;

	[Header("VisualJuice")]
	[DefaultValue(true)]
	public bool EnableAuras = true;

	[DefaultValue(true)]
	public bool EnableProjectileTrails = true;

	[DefaultValue(true)]
	public bool EnableInventoryGlow = true;

	[DefaultValue(true)]
	public bool EnableMilestoneAnimations = true;

	[DefaultValue(true)]
	public bool EnableExpSfx = true;

	[Range(0f, 2f)]
	[DefaultValue(1.0f)]
	public float ParticleDensity = 1.0f;

	[Range(0f, 1f)]
	[DefaultValue(0.5f)]
	public float ScreenShakeIntensity = 0.5f;

	// Optional companion mod; these have an effect only when Terraria Overhaul is loaded.
	[Header("TerrariaOverhaul")]
	[DefaultValue(true)]
	public bool EnableOverhaulCoexistence = true;

	[DefaultValue(true)]
	public bool ReduceShakeWithOverhaul = true;

	[DefaultValue(true)]
	public bool ReduceSfxWithOverhaul = true;

	[Header("Performance")]
	[Range(10, 300)]
	[DefaultValue(80)]
	public int MaxActiveParticles = 80;

	[DefaultValue(false)]
	public bool LowPerfMode;
}
