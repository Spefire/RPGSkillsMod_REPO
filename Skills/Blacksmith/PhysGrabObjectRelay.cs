using Photon.Pun;
using UnityEngine;

internal class PhysGrabObjectRelay : MonoBehaviour
{
    private const float DuplicateSpawnHeight = 0.6f;

    [PunRPC]
    public void OverrideIndestructibleRPC(float duration)
    {
        PhysGrabObject physGrabObject = GetComponent<PhysGrabObject>();

        if (physGrabObject != null)
            physGrabObject.OverrideIndestructible(duration);
    }

    public bool CanRecharge()
    {
        ItemBattery battery = GetComponent<ItemBattery>();

        return battery != null && !battery.isUnchargable && battery.batteryLife < 100f;
    }

    public bool CanDuplicate()
    {
        ItemAttributes attributes = GetComponent<ItemAttributes>();

        if (attributes == null || attributes.item == null || !attributes.item.prefab.IsValid())
            return false;

        switch (attributes.item.itemType)
        {
            case SemiFunc.itemType.item_upgrade:
            case SemiFunc.itemType.player_upgrade:
            case SemiFunc.itemType.power_crystal:
                return false;
            default:
                return true;
        }
    }

    // Battery and item spawning are host-authoritative, so remote callers go through these RPCs.
    [PunRPC]
    public void RechargeRPC(PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!PhotonNetwork.IsMasterClient || !ModNetwork.HasMod(info.Sender))
            return;

        Recharge();
    }

    [PunRPC]
    public void DuplicateRPC(PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!PhotonNetwork.IsMasterClient || !ModNetwork.HasMod(info.Sender))
            return;

        Duplicate();
    }

    public void Recharge()
    {
        if (CanRecharge())
            GetComponent<ItemBattery>().SetBatteryLife(100);
    }

    public void Duplicate()
    {
        if (!CanDuplicate())
            return;

        PrefabRef prefab = GetComponent<ItemAttributes>().item.prefab;
        Vector3 position = transform.position + Vector3.up * DuplicateSpawnHeight;

        if (SemiFunc.IsMultiplayer())
        {
            PhotonNetwork.InstantiateRoomObject(prefab.ResourcePath, position, transform.rotation, 0);
        }
        else if (prefab.Prefab != null)
        {
            Instantiate(prefab.Prefab, position, transform.rotation);
        }
    }
}
