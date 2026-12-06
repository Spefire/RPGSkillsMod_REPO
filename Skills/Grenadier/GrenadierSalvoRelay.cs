using HarmonyLib;
using Photon.Pun;
using System.Collections;
using UnityEngine;

internal class GrenadierSalvoRelay : MonoBehaviour
{
    public const int MaxGrenades = 12;

    private const string GrenadePath = "Items/Item Grenade Explosive";
    private const float MaxOriginDistance = 8f;
    private const float DelayBetweenGrenades = 0.12f;
    private const float SpawnForwardOffset = 1f;
    private const float UpwardArc = 0.35f;
    private const float MaxYawSpread = 12f;
    private const float SpawnTimeout = 3f;

    // Grenades are spawned by the host, so remote casters ask it to do so on their behalf.
    [PunRPC]
    public void RequestSalvoRPC(Vector3 origin, Vector3 direction, int count, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (!PhotonNetwork.IsMasterClient || !ModNetwork.HasMod(info.Sender))
            return;

        PlayerAvatar caster = GetComponent<PlayerAvatar>();

        if (caster == null || info.Sender != caster.photonView.Owner)
            return;

        if (Vector3.Distance(origin, caster.transform.position) > MaxOriginDistance)
            return;

        Launch(origin, direction, count);
    }

    public void Launch(Vector3 origin, Vector3 direction, int count)
    {
        if (direction.sqrMagnitude < 0.01f)
            return;

        StartCoroutine(LaunchSalvo(origin, direction.normalized, Mathf.Clamp(count, 1, MaxGrenades)));
    }

    private IEnumerator LaunchSalvo(Vector3 origin, Vector3 direction, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 throwDirection = Quaternion.AngleAxis(Random.Range(-MaxYawSpread, MaxYawSpread), Vector3.up) * (direction + Vector3.up * UpwardArc).normalized;

            GameObject grenade = SpawnGrenade(origin + direction * SpawnForwardOffset, throwDirection);

            if (grenade != null)
                StartCoroutine(ArmAndThrow(grenade, throwDirection));

            yield return new WaitForSeconds(DelayBetweenGrenades);
        }
    }

    private GameObject SpawnGrenade(Vector3 position, Vector3 direction)
    {
        Quaternion rotation = Quaternion.LookRotation(direction);

        if (SemiFunc.IsMultiplayer())
            return PhotonNetwork.InstantiateRoomObject(GrenadePath, position, rotation, 0);

        GameObject prefab = Resources.Load<GameObject>(GrenadePath);

        return prefab != null ? Instantiate(prefab, position, rotation) : null;
    }

    private IEnumerator ArmAndThrow(GameObject grenadeObject, Vector3 direction)
    {
        PhysGrabObject physGrabObject = grenadeObject.GetComponent<PhysGrabObject>();
        Rigidbody body = grenadeObject.GetComponent<Rigidbody>();
        ItemGrenade grenade = grenadeObject.GetComponent<ItemGrenade>();
        ItemToggle toggle = grenadeObject.GetComponent<ItemToggle>();
        PlayerAvatar caster = GetComponent<PlayerAvatar>();

        float timeout = SpawnTimeout;

        while (grenadeObject != null && (!physGrabObject.spawned || body.isKinematic) && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        if (grenadeObject == null || timeout <= 0f)
            yield break;

        grenade.SetActivator(caster);
        grenade.tickTime = Random.Range(1f, 2f);
        toggle.ToggleItem(true, caster.photonView.ViewID);

        body.AddForce(direction * Random.Range(5f, 8f), ForceMode.Impulse);

        grenadeObject.AddComponent<GrenadeImpactDetonator>().Init(grenade);
    }
}

// Detonates a thrown grenade on its first impact instead of waiting for the fuse.
internal class GrenadeImpactDetonator : MonoBehaviour
{
    private const float ArmDelay = 0.15f;

    private ItemGrenade grenade;
    private float armTime;

    public void Init(ItemGrenade itemGrenade)
    {
        grenade = itemGrenade;
        armTime = Time.time + ArmDelay;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (grenade == null || Time.time < armTime || collision.collider.GetComponentInParent<ItemGrenade>() != null)
            return;

        // The grenade's own Update ends the tick on the next frame once tickTime is elapsed.
        grenade.tickTime = 0f;
        Destroy(this);
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class GrenadierSalvoRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<GrenadierSalvoRelay>() == null)
            __instance.gameObject.AddComponent<GrenadierSalvoRelay>();
    }
}
