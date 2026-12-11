// Skill balance is fixed in code (not user-configurable), so a balance change always reaches every player.
internal static class SkillConfig
{
    public static float Cooldown(string skill, float defaultValue)
    {
        return Plugin.DebugAllow ? 20f : defaultValue;
    }

    public static float Duration(string skill, float defaultValue)
    {
        return defaultValue;
    }

    public static float Radius(string skill, float defaultValue)
    {
        return defaultValue;
    }

    public static float Float(string skill, string key, float defaultValue, float min, float max, string description)
    {
        return defaultValue;
    }

    public static int Int(string skill, string key, int defaultValue, int min, int max, string description)
    {
        return defaultValue;
    }
}
