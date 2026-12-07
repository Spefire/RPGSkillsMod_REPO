using HarmonyLib;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

internal class DoomRelay : MonoBehaviour
{
    private const string StaffPath = "Items/Item Staff Void";
    private const float MaxOriginDistance = 8f;
    private const float SpawnForwardOffset = 1f;
    private const float ProjectileTimeout = 10f;
    private const float NativeVortexDuration = 5f;
    private const float VortexSearchRadius = 3f;
    private const float RefreshInterval = 0.2f;
    private const float ObjectPull = 25f;
    private const float EnemyPull = 20f;
    private const float EnemyStun = 0.5f;
    private const float DampingRadius = 2f;

    private ItemStaffVoid staff;

    // The projectile and vortex are the Void Staff's own, spawned by the host, so remote casters ask it to do so on their behalf.
    [PunRPC]
    public void RequestDoomRPC(Vector3 origin, Vector3 direction, float duration, float radius, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!PhotonNetwork.IsMasterClient || !ModNetwork.HasMod(info.Sender))
            return;

        PlayerAvatar caster = GetComponent<PlayerAvatar>();

        if (caster == null || info.Sender != caster.photonView.Owner)
            return;

        if (Vector3.Distance(origin, caster.transform.position) > MaxOriginDistance)
            return;

        Launch(origin, direction, duration, radius);
    }

    public void Launch(Vector3 origin, Vector3 direction, float duration, float radius)
    {
        if (direction.sqrMagnitude < 0.01f || float.IsNaN(duration) || float.IsInfinity(duration) || float.IsNaN(radius) || float.IsInfinity(radius))
            return;

        StartCoroutine(Cast(origin, direction.normalized, Mathf.Clamp(duration, 0.5f, 600f), Mathf.Clamp(radius, 0.5f, 200f)));
    }

    private IEnumerator Cast(Vector3 origin, Vector3 direction, float duration, float radius)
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

        yield return StartCoroutine(PullAround(center, duration, radius));
    }

    // The native vortex lasts a few seconds only, so it is respawned in place to cover the whole duration.
    private IEnumerator PullAround(Vector3 center, float duration, float radius)
    {
        int vortexCount = Mathf.CeilToInt(duration / NativeVortexDuration);
        int spawned = 1;
        float elapsed = 0f;
        float refresh = 0f;

        List<Rigidbody> bodies = new List<Rigidbody>();
        List<Enemy> enemies = new List<Enemy>();

        while (elapsed < duration)
        {
            if (spawned < vortexCount && elapsed >= spawned * NativeVortexDuration)
            {
                Spawn(staff.prefabToInstantiateOnHit, center, Quaternion.identity);
                spawned++;
            }

            refresh -= Time.fixedDeltaTime;

            if (refresh <= 0f)
            {
                refresh = RefreshInterval;
                Collect(center, radius, bodies, enemies);
            }

            Pull(center, bodies, ObjectPull);
            PullEnemies(center, enemies);

            yield return new WaitForFixedUpdate();

            elapsed += Time.fixedDeltaTime;
        }
    }

    private static void Collect(Vector3 center, float radius, List<Rigidbody> bodies, List<Enemy> enemies)
    {
        bodies.Clear();
        enemies.Clear();

        foreach (PhysGrabObject physGrabObject in SemiFunc.PhysGrabObjectGetAllWithinRange(radius, center))
        {
            if (physGrabObject == null)
                continue;

            Traverse traverse = Traverse.Create(physGrabObject);

            if (traverse.Field("isPlayer").GetValue<bool>() || traverse.Field("isEnemy").GetValue<bool>())
                continue;

            Rigidbody body = physGrabObject.GetComponent<Rigidbody>();

            if (body != null && !body.isKinematic)
                bodies.Add(body);
        }

        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            if (enemy != null && enemy.CenterTransform != null && Vector3.Distance(enemy.CenterTransform.position, center) <= radius)
                enemies.Add(enemy);
        }
    }

    private static void Pull(Vector3 center, List<Rigidbody> bodies, float acceleration)
    {
        foreach (Rigidbody body in bodies)
        {
            if (body == null)
                continue;

            Vector3 offset = center - body.worldCenterOfMass;

            body.AddForce(offset.normalized * acceleration, ForceMode.Acceleration);

            if (offset.magnitude < DampingRadius)
                body.linearVelocity = Vector3.Lerp(body.linearVelocity, Vector3.zero, 0.1f);
        }
    }

    private static void PullEnemies(Vector3 center, List<Enemy> enemies)
    {
        foreach (Enemy enemy in enemies)
        {
            if (enemy == null)
                continue;

            EnemyStateStunned stunned = enemy.GetComponent<EnemyStateStunned>();

            if (stunned != null)
                stunned.Set(EnemyStun);

            Rigidbody body = enemy.GetComponent<Rigidbody>();

            if (body == null || body.isKinematic)
                continue;

            body.AddForce((center - body.worldCenterOfMass).normalized * EnemyPull, ForceMode.Acceleration);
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
