using HarmonyLib;

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class RaiseDeadPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<RaiseDeadRelay>() == null)
            __instance.gameObject.AddComponent<RaiseDeadRelay>();
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "PlayerDeathDone")]
internal static class RaiseDeadDeathPositionPatch
{
    [HarmonyPrefix]
    private static void Prefix(PlayerAvatar __instance)
    {
        RaiseDeadRelay.RememberDeathPosition(__instance);
    }
}
