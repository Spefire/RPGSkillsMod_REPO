using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class BerserkRelay : MonoBehaviour
{
    private const float GrabPerLevel = 0.2f;
    private const float ThrowPerLevel = 0.3f;

    private int appliedLevels;

    // Grab and throw forces are computed by the host from its own copy of each player's PhysGrabber, so every client must apply the bonus.
    [PunRPC]
    public void SetStrengthLevelsRPC(int levels, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        PlayerAvatar avatar = GetComponent<PlayerAvatar>();

        if (avatar == null || info.Sender != avatar.photonView.Owner)
            return;

        SetLevels(avatar, levels);
    }

    public static void Broadcast(int levels)
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (caster == null)
            return;

        if (!SemiFunc.IsMultiplayer())
        {
            SetLevels(caster, levels);
            return;
        }

        ModNetwork.RpcToModdedPlayers(caster.photonView, nameof(SetStrengthLevelsRPC), levels);
    }

    private static void SetLevels(PlayerAvatar avatar, int levels)
    {
        BerserkRelay relay = avatar.GetComponent<BerserkRelay>();

        if (relay == null || avatar.physGrabber == null)
            return;

        int delta = Mathf.Clamp(levels, 0, 100) - relay.appliedLevels;

        avatar.physGrabber.grabStrength += GrabPerLevel * delta;
        avatar.physGrabber.throwStrength += ThrowPerLevel * delta;
        relay.appliedLevels += delta;
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class BerserkRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<BerserkRelay>() == null)
            __instance.gameObject.AddComponent<BerserkRelay>();
    }
}
