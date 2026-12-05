using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class TeleportBeaconRelay : MonoBehaviour
{
    private ParticleSystem beacon;

    [PunRPC]
    public void SetBeaconRPC(bool active, Vector3 position, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        PlayerAvatar avatar = GetComponent<PlayerAvatar>();

        if (avatar == null || info.Sender != avatar.photonView.Owner)
            return;

        Apply(active, position);
    }

    public static void Broadcast(bool active, Vector3 position)
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (caster == null)
            return;

        if (!SemiFunc.IsMultiplayer())
        {
            TeleportBeaconRelay relay = caster.GetComponent<TeleportBeaconRelay>();

            if (relay != null)
                relay.Apply(active, position);

            return;
        }

        ModNetwork.RpcToModdedPlayers(caster.photonView, nameof(SetBeaconRPC), active, position);
    }

    private void Apply(bool active, Vector3 position)
    {
        Clear();

        if (active)
            beacon = SkillVfx.CreateBeaconEffect(position, PlayerClass.Enchanter);
    }

    private void Clear()
    {
        if (beacon != null)
            Destroy(beacon.gameObject);

        beacon = null;
    }

    private void OnDestroy()
    {
        Clear();
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class TeleportBeaconRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<TeleportBeaconRelay>() == null)
            __instance.gameObject.AddComponent<TeleportBeaconRelay>();
    }
}
