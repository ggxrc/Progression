using Microsoft.Xna.Framework;
using Progression.Common.Configs;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Progression.Common.Commands;

// The one command hub: later features add their subcommands to the switch in Action.
// World means it runs on the server in multiplayer, so replies use the server's language.
// Chat takes "/prog"; the dedicated server console takes "prog", without the slash.
public sealed class ProgCommand : ModCommand
{
	public override string Command => "prog";

	public override CommandType Type => CommandType.World | CommandType.Console;

	public override string Usage => Language.GetTextValue("Mods.Progression.Commands.Prog.Usage");

	public override string Description => Language.GetTextValue("Mods.Progression.Commands.Prog.Description");

	public override void Action(CommandCaller caller, string input, string[] args)
	{
		string subcommand = args.Length > 0 ? args[0].ToLowerInvariant() : "help";

		switch (subcommand)
		{
			case "help":
				HandleHelp(caller);
				break;
			case "status":
				HandleStatus(caller);
				break;
			case "preset":
				HandlePreset(caller, args);
				break;
			default:
				Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.ErrorUnknownSubcommand", subcommand), Color.OrangeRed);
				break;
		}
	}

	private static void HandleHelp(CommandCaller caller)
	{
		Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.HelpHeader"), Color.Gold);
		Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.HelpEntryHelp"), Color.White);
		Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.HelpEntryStatus"), Color.White);
		Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.HelpEntryPreset"), Color.White);
	}

	private void HandleStatus(CommandCaller caller)
	{
		var server = ModContent.GetInstance<ServerConfig>();

		string mode = Main.netMode == NetmodeID.SinglePlayer
			? Language.GetTextValue("Mods.Progression.Commands.Prog.ModeSingleplayer")
			: Language.GetTextValue("Mods.Progression.Commands.Prog.ModeServer");

		string overhaul = Progression.TryGetTerrariaOverhaulVersion(out string overhaulVersion)
			? Language.GetTextValue("Mods.Progression.Commands.Prog.Detected", overhaulVersion)
			: Language.GetTextValue("Mods.Progression.Commands.Prog.NotDetected");

		Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.StatusLine",
			Mod.Version, PresetName(server.Preset), mode, overhaul), Color.LightSkyBlue);
	}

	private static void HandlePreset(CommandCaller caller, string[] args)
	{
		if (!CanMutate(caller))
			return;

		DifficultyPreset? requested = (args.Length > 1 ? args[1].ToLowerInvariant() : null) switch
		{
			"casual" => DifficultyPreset.Casual,
			"balanced" => DifficultyPreset.Balanced,
			"hardcore" => DifficultyPreset.Hardcore,
			_ => null
		};

		if (requested is not DifficultyPreset preset)
		{
			Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.PresetUsage"), Color.OrangeRed);
			return;
		}

		var server = ModContent.GetInstance<ServerConfig>();
		server.ApplyPreset(preset);
		// Writes the file and, on a server, sends the config to every client.
		server.SaveChanges();

		Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.PresetApplied", PresetName(preset)), Color.LightGreen);
	}

	// Every subcommand that changes state must pass this first.
	private static bool CanMutate(CommandCaller caller)
	{
		var server = ModContent.GetInstance<ServerConfig>();
		if (!server.DebugMode)
		{
			Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.ErrorDebugRequired"), Color.OrangeRed);
			return false;
		}

		// The dedicated server console has no Player.
		bool isConsole = caller.Player == null;
		bool isAllowedPlayer = Main.netMode == NetmodeID.SinglePlayer
			|| (caller.Player != null && caller.Player.whoAmI >= 0 && caller.Player.whoAmI < Main.maxPlayers
				&& NetMessage.DoesPlayerSlotCountAsAHost(caller.Player.whoAmI));

		if (!isConsole && !isAllowedPlayer)
		{
			Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.ErrorHostRequired"), Color.OrangeRed);
			return false;
		}

		return true;
	}

	private static string PresetName(DifficultyPreset preset) =>
		Language.GetTextValue($"Mods.Progression.Configs.DifficultyPreset.{preset}.Label");

	private static void Reply(CommandCaller caller, string text, Color color) =>
		caller.Reply($"{Language.GetTextValue("Mods.Progression.Commands.Prog.Prefix")} {text}", color);
}
