using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class NaturesBlessingRelay : MonoBehaviour
{
    private const int MaxHealAmount = 1000;

    // The game only accepts HealOtherRPC from the host or the target's owner,
    // so non-host casters ask the host to heal the ally on their behalf.
    [PunRPC]
    public void RequestHealRPC(int healAmount, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!PhotonNetwork.IsMasterClient || !ModNetwork.HasMod(info.Sender))
            return;

        PlayerAvatar target = GetComponent<PlayerAvatar>();

        if (target == null || healAmount <= 0)
            return;

        target.playerHealth.HealOther(Mathf.Min(healAmount, MaxHealAmount), true);
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class NaturesBlessingRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<NaturesBlessingRelay>() == null)
            __instance.gameObject.AddComponent<NaturesBlessingRelay>();
    }
}
