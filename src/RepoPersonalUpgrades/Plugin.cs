using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Linq;
using System.Reflection;

namespace RepoPersonalUpgrades;

[BepInPlugin("local.repoper.upgrades", "REPO Personal Upgrades", "0.1.0")]
public sealed class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log = null!;
    private Harmony? _harmony;

    private void Awake()
    {
        Log = Logger;
        _harmony = new Harmony("local.repoper.upgrades");
        Logger.LogInfo("REPO Personal Upgrades loaded. Diagnostic build: checking upgrade-related game types.");

        // Diagnostic only for the first build. We will target the game's actual local-player
        // upgrade storage after confirming the installed game API, rather than guessing fields.
        try
        {
            var matches = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(SafeTypes)
                .Where(t => t.Name.Contains("StatsManager", StringComparison.OrdinalIgnoreCase)
                         || t.Name.Contains("Upgrade", StringComparison.OrdinalIgnoreCase))
                .Select(t => t.FullName)
                .Distinct()
                .Take(100);

            foreach (var name in matches)
                Logger.LogInfo("[API scan] " + name);
        }
        catch (Exception ex)
        {
            Logger.LogWarning("API scan did not complete: " + ex.Message);
        }

        Logger.LogInfo("Diagnostic build ready. No stats have been changed yet.");
    }

    private static Type[] SafeTypes(Assembly assembly)
    {
        try { return assembly.GetTypes(); }
        catch (ReflectionTypeLoadException ex) { return ex.Types.Where(t => t != null).Cast<Type>().ToArray(); }
        catch { return Array.Empty<Type>(); }
    }

    private void OnDestroy() => _harmony?.UnpatchSelf();
}
