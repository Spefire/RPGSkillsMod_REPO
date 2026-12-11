using HarmonyLib;
using Photon.Pun;
using System.Collections;
using UnityEngine;

internal class DoomRelay : MonoBehaviour
{
    private const string StaffPath = "Items/Item Staff Void";
    private const float MaxOriginDistance = 8f;
    private const float SpawnForwardOffset = 1f;
    private const float ProjectileTimeout = 10f;
    private const float NativeVortexDuration = 5f;
    private const float VortexSearchRadius = 3f;

    private ItemStaffVoid staff;

    // The projectile and vortex are the Void Staff's own, spawned by the host, so remote casters ask it to do so on their behalf.
    [PunRPC]
    public void RequestDoomRPC(Vector3 origin, Vector3 direction, float duration, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!PhotonNetwork.IsMasterClient || !ModNetwork.HasMod(info.Sender))
            return;

        PlayerAvatar caster = GetComponent<PlayerAvatar>();

        if (caster == null || info.Sender != caster.photonView.Owner)
            return;

        if (Vector3.Distance(origin, caster.transform.position) > MaxOriginDistance)
            return;

        Launch(origin, direction, duration);
    }

    public void Launch(Vector3 origin, Vector3 direction, float duration)
    {
        if (direction.sqrMagnitude < 0.01f || float.IsNaN(duration) || float.IsInfinity(duration))
            return;

        StartCoroutine(Cast(origin, direction.normalized, Mathf.Clamp(duration, 0.5f, 600f)));
    }

    private IEnumerator Cast(Vector3 origin, Vector3 direction, float duration)
    {
        if (!LoadStaff())
            yield break;

        PlayerAvatar caster = GetComponent<PlayerAvatar>();
        GameObject projectileObject = Spawn(staff.projectilePrefab, origin + direction * SpawnForwardOffset, Quaternion.LookRotation(direction));
        SlowProjectile projectile = projectileObject != null ? projectileObject.GetComponent<SlowProjectile>() : null;

        if (projectile == null)
        {
            Plugin.Log.LogWarning("Doom failed: projectile could not be spawned.");
            yield break;
        }

        projectile.SetSpawner(caster.gameObject);
        Traverse.Create(projectile).Field("playerCausingHurt").SetValue(caster);
        projectile.investigateRadiusOnHit = 24f;
        projectile.prefabToInstantiateOnHit = staff.prefabToInstantiateOnHit;
        projectile.Launch(direction);

        Vector3 lastPosition = projectile.transform.position;
        float timeout = ProjectileTimeout;

        while (projectile != null && timeout > 0f)
        {
            lastPosition = projectile.transform.position;
            timeout -= Time.deltaTime;
            yield return null;
        }

        yield return null;

        Vector3 center = FindVortexCenter(lastPosition);

        yield return StartCoroutine(MaintainVortex(center, duration));
    }

    // The native vortex lasts a few seconds only, so it is respawned in place to cover the whole duration.
    private IEnumerator MaintainVortex(Vector3 center, float duration)
    {
        int vortexCount = Mathf.CeilToInt(duration / NativeVortexDuration);

        for (int spawned = 1; spawned < vortexCount; spawned++)
        {
            yield return new WaitForSeconds(NativeVortexDuration);

            Spawn(staff.prefabToInstantiateOnHit, center, Quaternion.identity);
        }
    }

    private static Vector3 FindVortexCenter(Vector3 fallback)
    {
        Vector3 center = fallback;
        float nearest = VortexSearchRadius;

        foreach (SlowWalkerAttack vortex in Object.FindObjectsByType<SlowWalkerAttack>(FindObjectsSortMode.None))
        {
            if (vortex.enemy != null)
                continue;

            float distance = Vector3.Distance(vortex.transform.position, fallback);

            if (distance < nearest)
            {
                nearest = distance;
                center = vortex.transform.position;
            }
        }

        return center;
    }

    private bool LoadStaff()
    {
        if (staff != null)
            return true;

        GameObject prefab = Resources.Load<GameObject>(StaffPath);
        staff = prefab != null ? prefab.GetComponent<ItemStaffVoid>() : null;

        if (staff == null)
            Plugin.Log.LogWarning("Doom failed: Void Staff prefab not found.");

        return staff != null;
    }

    private static GameObject Spawn(PrefabRef prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null || !prefab.IsValid())
            return null;

        return SemiFunc.IsMultiplayer()
            ? PhotonNetwork.Instantiate(prefab.ResourcePath, position, rotation, 0)
            : Instantiate(prefab.Prefab, position, rotation);
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class DoomRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<DoomRelay>() == null)
            __instance.gameObject.AddComponent<DoomRelay>();
    }
}
