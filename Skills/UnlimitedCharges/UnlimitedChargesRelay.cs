using System.Collections.Generic;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class UnlimitedChargesRelay : MonoBehaviour
{
    private static readonly HashSet<UnlimitedChargesRelay> Active = new HashSet<UnlimitedChargesRelay>();
    private static readonly Dictionary<ItemBattery, float> LastLife = new Dictionary<ItemBattery, float>();

    private float endTime;

    [PunRPC]
    public void StartUnlimitedChargesRPC(float duration, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        PlayerAvatar target = GetComponent<PlayerAvatar>();

        if (target == null)
            return;

        if (SemiFunc.IsMultiplayer() && (!PhotonNetwork.IsMasterClient || info.Sender != target.photonView.Owner))
            return;

        endTime = Time.time + Mathf.Clamp(duration, 0f, 120f);
        Active.Add(this);
    }

    private void Update()
    {
        if (Active.Contains(this) && Time.time >= endTime)
            Stop();
    }

    private void OnDisable()
    {
        Stop();
    }

    private void Stop()
    {
        Active.Remove(this);

        if (Active.Count == 0)
            LastLife.Clear();
    }

    internal static bool IsProtected(ItemBattery battery)
    {
        if (Active.Count == 0 || !SemiFunc.IsMasterClientOrSingleplayer())
            return false;

        PhysGrabObject grabObject = battery.GetComponentInChildren<PhysGrabObject>();

        if (grabObject == null)
            return false;

        foreach (UnlimitedChargesRelay relay in Active)
        {
            PlayerAvatar avatar = relay.GetComponent<PlayerAvatar>();

            if (Time.time < relay.endTime && avatar != null && grabObject.playerGrabbing.Contains(avatar.physGrabber))
                return true;
        }

        return false;
    }

    // Some items lower batteryLife directly, so the loss is cancelled at the start of the next update.
    internal static void RestoreLife(ItemBattery battery)
    {
        if (!IsProtected(battery))
        {
            LastLife.Remove(battery);
            return;
        }

        if (LastLife.TryGetValue(battery, out float last))
            battery.batteryLife = Mathf.Max(battery.batteryLife, last);

        LastLife[battery] = battery.batteryLife;
    }
}

[HarmonyPatch(typeof(ItemBattery), "Update")]
internal static class UnlimitedChargesUpdatePatch
{
    private static void Prefix(ItemBattery __instance)
    {
        UnlimitedChargesRelay.RestoreLife(__instance);
    }
}

[HarmonyPatch(typeof(ItemBattery), "DrainContinuous")]
internal static class UnlimitedChargesDrainPatch
{
    private static bool Prefix(ItemBattery __instance)
    {
        return !UnlimitedChargesRelay.IsProtected(__instance);
    }
}

[HarmonyPatch(typeof(ItemBattery), "RemoveFullBar")]
internal static class UnlimitedChargesRemoveBarPatch
{
    private static bool Prefix(ItemBattery __instance)
    {
        return !UnlimitedChargesRelay.IsProtected(__instance);
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class UnlimitedChargesRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<UnlimitedChargesRelay>() == null)
            __instance.gameObject.AddComponent<UnlimitedChargesRelay>();
    }
}
