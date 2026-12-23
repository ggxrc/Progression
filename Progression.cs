using Terraria.ModLoader;

namespace Progression;

public sealed class Progression : Mod
{
	public const string TerrariaOverhaulModName = "TerrariaOverhaul";

	// Optional companion: detected at runtime only, never referenced at compile time.
	public static bool IsTerrariaOverhaulLoaded => ModLoader.TryGetMod(TerrariaOverhaulModName, out _);

	public static bool TryGetTerrariaOverhaulVersion(out string version)
	{
		if (ModLoader.TryGetMod(TerrariaOverhaulModName, out Mod overhaul))
		{
			version = overhaul.Version.ToString();
			return true;
		}

		version = string.Empty;
		return false;
	}
}
