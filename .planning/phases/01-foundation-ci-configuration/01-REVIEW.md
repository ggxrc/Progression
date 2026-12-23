---
phase: 01-foundation-ci-configuration
reviewed: 2026-12-23T23:26:25Z
depth: standard
files_reviewed: 11
files_reviewed_list:
  - Progression.cs
  - Progression.csproj
  - build.txt
  - Common/Commands/ProgCommand.cs
  - Common/Configs/ClientConfig.cs
  - Common/Configs/DifficultyPreset.cs
  - Common/Configs/ServerConfig.cs
  - Localization/en-US_Mods.Progression.hjson
  - Localization/pt-BR_Mods.Progression.hjson
  - scripts/check_localization.py
  - .github/workflows/build.yml
findings:
  critical: 0
  warning: 7
  info: 8
  total: 15
  necessity: 2
status: issues_found
---

# Phase 1: Code Review Report

**Reviewed:** 2026-12-23T23:26:25Z
**Depth:** standard
**Files Reviewed:** 11
**Status:** issues_found

## Summary

Reviewed the Phase 1 sources in range `88f57f0..HEAD`. API behavior was checked against the IL of tModLoader v2026.10.3.1.

No Critical issues were found. The main weaknesses are in the preset logic: a loaded config can show a preset that does not match its values (WR-01), saving can silently discard a manual edit (WR-02), and ranges are not enforced on load (WR-03). No gameplay code reads these settings yet, so the effect today is limited to what is shown and saved. Phases 2 to 5 will inherit it. WR-01 to WR-03 are already recorded as limitations in `01-02-SUMMARY.md`; they are listed here because they are still defects.

Checks run, all on scratch copies or read-only:

- A scratch copy compiled with `-p:BuildMod=false`: 0 warnings, 0 errors. No `.tmod` was packaged.
- `check_localization.py` passes (136 keys) and so does `--self-test`.
- A harness on the compiled `ServerConfig` reproduced WR-01, WR-02 and WR-03. It used Newtonsoft with the same default-value handling as tModLoader, not tModLoader's own `ConfigManager`.

Not verified: the GitHub Actions workflow has never run, and nothing was exercised in the graphical client or with a second player.

## Warnings

### WR-01: A loaded config can report a preset that does not match its values

**File:** `Common/Configs/ServerConfig.cs:188-189`
**Issue:** `OnLoaded()` only records a baseline. It never checks that the loaded values match `Preset`. Because tModLoader omits default values from the JSON, hand-editing is easy to get wrong, and editing the JSON is the normal way to administer a dedicated server:

- `{"Preset":"Hardcore"}` loads as `Preset=Hardcore` with Balanced values (multiplier 1.0, base EXP 100). `/prog status` then reports Hardcore.
- `{"GlobalExpMultiplier":3.0}` loads as `Preset=Balanced` with a 3x multiplier, not `Custom`.

Both cases were reproduced. The next save writes the mismatch back.

**Fix:** Reconcile once on load, leaving `Custom` untouched:
```csharp
public override void OnLoaded()
{
    if (Preset != DifficultyPreset.Custom)
    {
        var profile = new ServerConfig();
        profile.ApplyPreset(Preset);

        string current = CaptureGovernedSnapshot();
        if (current != profile.CaptureGovernedSnapshot())
        {
            // Only Preset was edited: apply it. Values were edited: say so.
            if (current == new ServerConfig().CaptureGovernedSnapshot())
                ApplyPreset(Preset);
            else
                Preset = DifficultyPreset.Custom;
        }
    }

    CaptureBaseline();
}
```

### WR-02: Choosing a preset silently discards governed edits made before the same save

**File:** `Common/Configs/ServerConfig.cs:196-197`
**Issue:** When `Preset` differs from the baseline, `ApplyPreset` overwrites all 19 governed fields, including any the user just typed. Setting `GlobalExpMultiplier = 7` and selecting Casual in one editing session saves 1.5, with no message. The config screen does not show the preset values until after Save, so the user has no cue that the edit will be lost. Reproduced.
**Fix:** Apply the profile only when no governed field was also edited; otherwise keep the typed values and mark the config `Custom`:
```csharp
if (Preset != _lastPreset)
{
    if (CaptureGovernedSnapshot() == _lastGovernedSnapshot)
        ApplyPreset(Preset);
    else
        Preset = DifficultyPreset.Custom;
}
```
If both intentions should be honored, merge per field instead: apply the profile, then restore the fields that differ from the baseline and set `Custom`.

### WR-03: `[Range]` is not enforced on load, so invalid values are accepted

**File:** `Common/Configs/ServerConfig.cs:22-110` (also `Common/Configs/ClientConfig.cs:44-66`)
**Issue:** `[Range]` only limits the UI sliders. A hand-edited `"BaseExpPerLevel": 0` loads as 0 (reproduced). The same applies to negative multipliers, a zero `WeaponMaxLevel` or an out-of-range `MaxActiveParticles`. Later EXP and level math will divide by or loop on these values.
**Fix:** Clamp in one place that every load path goes through, so consumers do not each have to remember:
```csharp
[OnDeserialized]
private void RebaseAfterDeserializing(StreamingContext context)
{
    BaseExpPerLevel = Math.Clamp(BaseExpPerLevel, 10, 5000);
    // ... one line per [Range] field, or a loop over the RangeAttribute fields
    CaptureBaseline();
}
```

### WR-04: A failed `/prog preset` is reported as a usage error and leaves the live config changed

**File:** `Common/Commands/ProgCommand.cs:87-92`
**Issue:** `ApplyPreset` mutates the live config, then `SaveChanges()` writes the file. If the write throws (read-only or locked JSON), the exception leaves `Action`. tModLoader's `CommandLoader.HandleCommand` catches every `System.Exception`, replies `Usage: /prog ...` and logs nothing. The server now runs the new preset, the file holds the old one, clients were not sent the change, and the admin is told the syntax was wrong.
**Fix:** Edit a clone, so the live config changes only after a successful write, and report the failure:
```csharp
var server = ModContent.GetInstance<ServerConfig>();
var pending = (ServerConfig)server.Clone();
pending.ApplyPreset(preset);

try
{
    server.SaveChanges(pending);
}
catch (Exception e)
{
    ModContent.GetInstance<Progression>().Logger.Error("Could not save the preset", e);
    Reply(caller, Language.GetTextValue("Mods.Progression.Commands.Prog.ErrorSaveFailed"), Color.OrangeRed);
    return;
}
```
Add `ErrorSaveFailed` to both HJSON files.

### WR-05: Repeated spaces break `/prog` argument parsing

**File:** `Common/Commands/ProgCommand.cs:25, 73`
**Issue:** tModLoader splits the input on a single space without removing empty entries. `/prog  status` gives `args = ["", "status"]` and answers `Unknown subcommand ''`. `/prog preset  casual` gives `args[1] = ""` and prints the preset usage.
**Fix:** Drop empty entries at the start of `Action`, and pass the filtered array on:
```csharp
args = args.Where(a => a.Length > 0).ToArray(); // using System.Linq;
```

### WR-06: CI builds against whatever tModLoader release is latest, without integrity check

**File:** `.github/workflows/build.yml:38-52`
**Issue:** `TML_TAG` is empty, so each run downloads and executes the newest stable release. The same commit can pass one day and fail the next, and the produced `.tmod` is not reproducible. No checksum is compared either. The comment defers pinning until the first green run, but the version already verified locally is known.
**Fix:** Pin the tested release, and optionally compare the archive hash:
```yaml
env:
  TML_TAG: 'v2026.10.3.1'
```
Confirm that the tag exists on the releases page before committing it.

### WR-07: The localization check does not compare format placeholders

**File:** `scripts/check_localization.py:217-225`
**Issue:** Only key sets are compared. `en-US: v{0} {1}` against `pt-BR: v{3}` passes (tried). At runtime `Language.GetTextValue` then throws `FormatException` for that language only, which in a command shows up as the misleading `Usage:` reply described in WR-04. A dropped placeholder silently omits information. The current 136 strings were not found to have this problem.
**Fix:**
```python
PLACEHOLDER = re.compile(r"\{(\d+)[^{}]*\}")

english = load(folder, EN_US)
portuguese = load(folder, PT_BR)
# ... existing key parity check on english.keys() / portuguese.keys() ...
for key in sorted(english):
    if set(PLACEHOLDER.findall(english[key])) != set(PLACEHOLDER.findall(portuguese[key])):
        raise LocalizationError(f"placeholder mismatch between en-US and pt-BR: {key}")
```
Add a matching rejected fixture to `INVALID_CASES`.

## Info

### IN-01: `launchSettings.json` is packed into the released mod

**File:** `build.txt:8`
**Issue:** `buildIgnore` does not cover `Properties/`. The locally built `Progression.tmod` contains `Properties/launchSettings.json`. It holds no secrets, only IDE launch profiles. `docs/*` and `ENVIRONMENT.md` in the same list match nothing in the repository.
**Fix:** Add `Properties/*`.

### IN-02: "Host" means any connection from localhost

**File:** `Common/Commands/ProgCommand.cs:108-109`, `Common/Configs/ServerConfig.cs:236-237`
**Issue:** `NetMessage.DoesPlayerSlotCountAsAHost` checks only that the socket address is local. On a dedicated server behind a local proxy or tunnel that forwards from `127.0.0.1`, every player would pass, and could change the server config and, with Debug Mode on, run `/prog preset`. This is tModLoader's standard helper.
**Fix:** Document the limitation for server owners.

### IN-03: Command replies use the server's language

**File:** `Common/Commands/ProgCommand.cs:123-124`
**Issue:** `Language.GetTextValue` resolves on the server, so a pt-BR player on an en-US server gets English. This is a recorded decision in `01-03-SUMMARY.md`.
**Fix:** If per-player language matters, send `NetworkText.FromKey` through `ChatHelper.SendChatMessageToClient` for player callers.

### IN-04: Balanced values and the governed field list are duplicated

**File:** `Common/Configs/ServerConfig.cs:17-115, 160-179, 221-222`
**Issue:** Each Balanced value is written three times (`[DefaultValue]`, initializer, `Pick`), and the governed field names appear in both `ApplyPreset` and `CaptureGovernedSnapshot`. All currently agree. A field added to `ApplyPreset` but not to the snapshot would no longer flip the preset to `Custom`.
**Fix:** Have one place define the governed fields, or add a check that fails when the two lists differ.

### IN-05: Other gaps in the localization check

**File:** `scripts/check_localization.py:15-19, 217-225`; `.github/workflows/build.yml:29`
**Issue:**
- Empty values (`A: ""`) are accepted.
- `Xp` and `xp` are accepted, although the project term is `EXP`.
- Only the two hard-coded files are read, so a future split HJSON file would be skipped.
- CI never runs `--self-test`, so a parser regression would go unnoticed.

**Fix:** Reject empty values, make `FORBIDDEN_TERM` case-insensitive, and run `--self-test` in the workflow.

### IN-06: `IsTerrariaOverhaulLoaded` has no callers

**File:** `Progression.cs:10`
**Issue:** Only `TryGetTerrariaOverhaulVersion` is used. The property is presumably meant for Phase 5.
**Fix:** Remove it until a caller exists, or keep it knowingly.

### IN-07: Already-defended-elsewhere: arguments are lowercased twice

**File:** `Common/Commands/ProgCommand.cs:25, 73`
**Category:** necessity
**Issue:** `ProgCommand` does not override `IsCaseSensitive`, and tModLoader's `CommandLoader.HandleCommand` lowercases the whole input before splitting it for such commands. The `ToLowerInvariant()` calls cannot change anything. The evidence is in tModLoader's IL, not in the repository.
**Fix:** Use `args[0]` and `args[1]` directly.

### IN-08: Already-defended-elsewhere: tModLoader already supplies the code analyzer

**File:** `Progression.csproj:15-18`
**Category:** necessity
**Issue:** The imported `tMLMod.targets` adds tModLoader's bundled `tModCodeAssist` 1.0.0 analyzers. The `tModLoader.CodeAssist` 0.1.5 package adds an older copy. The compiler command line of the scratch build loads both. No conflict showed, but rules present in both could report twice.
**Fix:** Remove the `PackageReference`. `GEMINI.md` asks for it, so update that too.

---

_Reviewed: 2026-12-23T23:26:25Z_
_Reviewer: Claude (gsd-code-reviewer)_
_Depth: standard_
