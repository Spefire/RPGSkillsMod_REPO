using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class PlayerScaleRelay : MonoBehaviour
{
    private const float MinScale = 0.1f;
    private const float MaxScale = 2f;

    // Collision size is synced by the game, but the avatar model isn't, so each modded client rescales it.
    [PunRPC]
    public void SetVisualScaleRPC(float scale, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        PlayerAvatar avatar = GetComponent<PlayerAvatar>();

        if (avatar == null || info.Sender != avatar.photonView.Owner)
            return;

        ApplyScale(avatar, scale);
    }

    public static void Broadcast(float scale)
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (caster == null)
            return;

        if (!SemiFunc.IsMultiplayer())
        {
            ApplyScale(caster, scale);
            return;
        }

        ModNetwork.RpcToModdedPlayers(caster.photonView, nameof(SetVisualScaleRPC), scale);
    }

    private static void ApplyScale(PlayerAvatar avatar, float scale)
    {
        if (avatar.playerAvatarVisuals != null)
            avatar.playerAvatarVisuals.transform.localScale = Vector3.one * Mathf.Clamp(scale, MinScale, MaxScale);
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class PlayerScaleRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<PlayerScaleRelay>() == null)
            __instance.gameObject.AddComponent<PlayerScaleRelay>();
    }
}
