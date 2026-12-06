using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class AllyMapReveal : MonoBehaviour
{
    private const string MarkerName = "RPG_AllyReveal";

    private static readonly Color MapMarkerColor = new Color(0.2f, 0.5f, 1f);

    [PunRPC]
    public void RevealRPC(float duration)
    {
        PlayerAvatar avatar = GetComponent<PlayerAvatar>();

        if (avatar == null || avatar == PlayerAvatar.instance)
            return;

        MapMarker.Place(avatar.transform, MarkerName, MapMarkerColor, Mathf.Clamp(duration, 0f, 120f));
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class AllyMapRevealPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<AllyMapReveal>() == null)
            __instance.gameObject.AddComponent<AllyMapReveal>();
    }
}
