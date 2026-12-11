using HarmonyLib;
using Photon.Pun;
using System.Collections.Generic;
using UnityEngine;

internal class PhysGrabObjectRelay : MonoBehaviour
{
    private const float DuplicateSpawnHeight = 0.6f;

    private bool shrunk;

    public bool IsShrunk
    {
        get { return shrunk; }
    }

    [PunRPC]
    public void OverrideIndestructibleRPC(float duration)
    {
        PhysGrabObject physGrabObject = GetComponent<PhysGrabObject>();

        if (physGrabObject != null)
            physGrabObject.OverrideIndestructible(duration);
    }

    // Object scale isn't synchronized by the game, so every modded client applies it.
    [PunRPC]
    public void ShrinkRPC(float multiplier)
    {
        Shrink(multiplier);
    }

    public void Shrink(float multiplier)
    {
        if (shrunk || GetComponent<ValuableObject>() == null)
            return;

        shrunk = true;
        transform.localScale *= Mathf.Clamp(multiplier, 0.1f, 0.9f);
    }

    public bool CanRecharge()
    {
        ItemBattery battery = GetComponent<ItemBattery>();

        return battery != null && !battery.isUnchargable && battery.batteryLife < 100f;
    }

    public bool CanDuplicate()
    {
        return GetComponent<ValuableObject>() != null;
    }

    // Battery and item spawning are host-authoritative, so remote callers go through these RPCs.
    [PunRPC]
    public void RechargeRPC(int bars, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!PhotonNetwork.IsMasterClient || !ModNetwork.HasMod(info.Sender))
            return;

        Recharge(bars);
    }

    [PunRPC]
    public void DuplicateRPC(PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!PhotonNetwork.IsMasterClient || !ModNetwork.HasMod(info.Sender))
            return;

        Duplicate();
    }

    public void Recharge(int bars)
    {
        if (!CanRecharge())
            return;

        ItemBattery battery = GetComponent<ItemBattery>();
        float barSize = 100f / Mathf.Max(1, battery.batteryBars);

        battery.SetBatteryLife(Mathf.Min(100, Mathf.CeilToInt(battery.batteryLife + barSize * Mathf.Clamp(bars, 1, 20))));
    }

    public bool Duplicate()
    {
        if (!CanDuplicate())
            return false;

        string resourcePath = FindValuableResourcePath(out GameObject prefab);

        if (prefab == null)
        {
            Plugin.Log.LogWarning($"Duplicate failed: no prefab found for '{name}'.");
            return false;
        }

        Vector3 position = transform.position + Vector3.up * SpawnHeight();
        GameObject copy = SemiFunc.IsMultiplayer()
            ? PhotonNetwork.InstantiateRoomObject(resourcePath, position, transform.rotation, 0)
            : Instantiate(prefab, position, transform.rotation);

        if (copy == null)
            return false;

        // Keeps the copy worth the original's current (damaged) value instead of re-rolling its value.
        ValuableObject original = GetComponent<ValuableObject>();
        ValuableObject duplicate = copy.GetComponent<ValuableObject>();

        if (duplicate != null)
            Traverse.Create(duplicate).Field("dollarValueOverride").SetValue(Mathf.RoundToInt(Traverse.Create(original).Field("dollarValueCurrent").GetValue<float>()));

        return true;
    }

    private float SpawnHeight()
    {
        Collider[] colliders = GetComponentsInChildren<Collider>();

        if (colliders.Length == 0)
            return DuplicateSpawnHeight;

        Bounds bounds = colliders[0].bounds;

        foreach (Collider collider in colliders)
            bounds.Encapsulate(collider.bounds);

        return Mathf.Max(DuplicateSpawnHeight, bounds.size.y);
    }

    // Spawned valuables are plain clones of a pooled prefab, so the prefab is found back by name.
    private string FindValuableResourcePath(out GameObject prefab)
    {
        string prefabName = name.Replace("(Clone)", "").Trim();
        RunManager run = RunManager.instance;

        prefab = null;

        if (run == null)
            return null;

        Dictionary<string, GameObject> cache = Traverse.Create(run).Field("multiplayerPool").GetValue<MultiplayerPool>()?.ResourceCache;

        if (cache != null)
        {
            foreach (KeyValuePair<string, GameObject> entry in cache)
            {
                if (entry.Value != null && entry.Value.name == prefabName && entry.Value.GetComponent<ValuableObject>() != null)
                {
                    prefab = entry.Value;
                    return entry.Key;
                }
            }
        }

        Dictionary<string, Object> singleplayerPool = Traverse.Create(run).Field("singleplayerPool").GetValue<Dictionary<string, Object>>();

        if (singleplayerPool != null)
        {
            foreach (KeyValuePair<string, Object> entry in singleplayerPool)
            {
                GameObject candidate = entry.Value as GameObject;

                if (candidate != null && candidate.name == prefabName && candidate.GetComponent<ValuableObject>() != null)
                {
                    prefab = candidate;
                    return entry.Key;
                }
            }
        }

        return null;
    }
}
