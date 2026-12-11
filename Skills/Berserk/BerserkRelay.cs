using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class BerserkRelay : MonoBehaviour
{
    private const float GrabPerLevel = 0.2f;
    private const float ThrowPerLevel = 0.3f;

    private int appliedGrabLevels;
    private int appliedThrowLevels;

    // Grab and throw forces are computed by the host from its own copy of each player's PhysGrabber, so every client must apply the bonus.
    [PunRPC]
    public void SetStrengthLevelsRPC(int grabLevels, int throwLevels, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        PlayerAvatar avatar = GetComponent<PlayerAvatar>();

        if (avatar == null || info.Sender != avatar.photonView.Owner)
            return;

        SetLevels(avatar, grabLevels, throwLevels);
    }

    public static void Broadcast(int grabLevels, int throwLevels)
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (caster == null)
            return;

        if (!SemiFunc.IsMultiplayer())
        {
            SetLevels(caster, grabLevels, throwLevels);
            return;
        }

        ModNetwork.RpcToModdedPlayers(caster.photonView, nameof(SetStrengthLevelsRPC), grabLevels, throwLevels);
    }

    private static void SetLevels(PlayerAvatar avatar, int grabLevels, int throwLevels)
    {
        BerserkRelay relay = avatar.GetComponent<BerserkRelay>();

        if (relay == null || avatar.physGrabber == null)
            return;

        int grabDelta = Mathf.Clamp(grabLevels, 0, 100) - relay.appliedGrabLevels;
        int throwDelta = Mathf.Clamp(throwLevels, 0, 100) - relay.appliedThrowLevels;

        avatar.physGrabber.grabStrength += GrabPerLevel * grabDelta;
        avatar.physGrabber.throwStrength += ThrowPerLevel * throwDelta;
        relay.appliedGrabLevels += grabDelta;
        relay.appliedThrowLevels += throwDelta;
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
