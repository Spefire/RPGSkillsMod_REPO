using System.Collections.Generic;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class RaiseDeadRelay : MonoBehaviour
{
    public const float InvincibilitySeconds = 5f;

    internal static readonly Dictionary<PlayerAvatar, Vector3> LastDeathPosition = new Dictionary<PlayerAvatar, Vector3>();

    [PunRPC]
    public void RequestReviveRPC(bool revivedByTruck)
    {
        PlayerAvatar target = GetComponent<PlayerAvatar>();

        if (target != null)
            ReviveWithCorrectPosition(target, revivedByTruck);
    }

    // Invincibility is decided by the revived player's own client, and the game only grants 1s on revive.
    [PunRPC]
    public void GrantInvincibilityRPC(float duration, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        PlayerAvatar avatar = GetComponent<PlayerAvatar>();

        if (avatar == null || info.Sender == null || !info.Sender.IsMasterClient || !avatar.photonView.IsMine)
            return;

        avatar.playerHealth.InvincibleSet(Mathf.Clamp(duration, 0f, InvincibilitySeconds));
    }

    internal static void ReviveWithCorrectPosition(PlayerAvatar target, bool revivedByTruck)
    {
        if (LastDeathPosition.TryGetValue(target, out Vector3 deathPosition))
        {
            PlayerDeathHead deathHead = Traverse.Create(target).Field("playerDeathHead").GetValue<PlayerDeathHead>();
            PhysGrabObject physGrabObject = deathHead != null
                ? Traverse.Create(deathHead).Field("physGrabObject").GetValue<PhysGrabObject>()
                : null;

            if (physGrabObject != null)
                physGrabObject.Teleport(deathPosition, physGrabObject.transform.rotation);
        }

        target.Revive(revivedByTruck);

        GrantInvincibility(target);

        LastDeathPosition.Remove(target);
    }

    // Sent right after the revive so it lands after the game's own 1s invincibility.
    private static void GrantInvincibility(PlayerAvatar target)
    {
        if (!SemiFunc.IsMultiplayer())
        {
            target.playerHealth.InvincibleSet(InvincibilitySeconds);
            return;
        }

        if (ModNetwork.HasMod(target.photonView.Owner))
            target.photonView.RPC(nameof(GrantInvincibilityRPC), target.photonView.Owner, InvincibilitySeconds);
    }

    internal static void RememberDeathPosition(PlayerAvatar avatar)
    {
        List<PlayerAvatar> destroyed = new List<PlayerAvatar>();

        foreach (PlayerAvatar known in LastDeathPosition.Keys)
        {
            if (known == null)
                destroyed.Add(known);
        }

        foreach (PlayerAvatar known in destroyed)
            LastDeathPosition.Remove(known);

        LastDeathPosition[avatar] = avatar.transform.position;
    }

    internal static void ClearDeathPositions()
    {
        LastDeathPosition.Clear();
    }
}
