using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using BepInEx.Configuration;

[BepInPlugin(ModGUID, ModName, ModVersion)]
public class Plugin : BaseUnityPlugin
{
    public const string ModGUID = "com.spefire.rpgskillsmod";
    public const string ModName = "RPGSkillsMod";
    public const string ModVersion = "3.1.2";
    public const string totallyNormalString = "Why would you want to cheat?... :o It's no fun. :') :'D";

    public static ConfigEntry<bool> EnableMod;
    public static ConfigEntry<bool> DebugMode;
    public static ConfigEntry<KeyCode> PreviousClassKey;
    public static ConfigEntry<KeyCode> NextClassKey;
    public static ConfigEntry<KeyCode> SkillKey;
    public static ConfigEntry<KeyCode> SkillKey2;
    public static ConfigEntry<KeyCode> ToggleSkillUIKey;

    internal static ManualLogSource Log;

    private static PlayerClass selectedClass = PlayerClass.None;

    public static PlayerClass SelectedClass
    {
        get { return selectedClass; }
        set
        {
            if (selectedClass == value)
                return;

            selectedClass = value;
            ClientClassStore.Save(value);
        }
    }

    public static bool DebugAllow
    {
        get { return DebugMode != null && DebugMode.Value; }
    }

    void Awake()
    {
        Log = Logger;

        selectedClass = ClientClassStore.Load();

        EnableMod = Config.Bind(
            "General",
            "EnableMod",
            true,
            "Enable or disable the mod."
        );

        DebugMode = Config.Bind(
            "General",
            "DebugMode",
            false,
            "Sets every skill cooldown to 20s and allows changing class inside levels. Requires a game restart."
        );

        PreviousClassKey = Config.Bind(
            "Controls",
            "PreviousClassKey",
            KeyCode.F6,
            "Key used to select the previous class."
        );

        NextClassKey = Config.Bind(
            "Controls",
            "NextClassKey",
            KeyCode.F8,
            "Key used to select the next class."
        );

        SkillKey = Config.Bind(
            "Controls",
            "SkillKey",
            KeyCode.F,
            "Key used to activate the primary skill."
        );

        SkillKey2 = Config.Bind(
            "Controls",
            "SkillKey2",
            KeyCode.R,
            "Key used to activate the secondary skill."
        );

        ToggleSkillUIKey = Config.Bind(
            "Controls",
            "ToggleSkillUIKey",
            KeyCode.H,
            "Key used to show or hide the skill UI."
        );

        Log.LogInfo($"{ModName} loaded...");

        var harmony = new Harmony(ModGUID);
        harmony.PatchAll();

        Log.LogInfo($"...with Harmony patched !");
    }
}
