using System.Collections;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class PhantomRelay : MonoBehaviour
{
    private Coroutine wingsRoutine;
    private int grantedWings;

    [PunRPC]
    public void SetVisionFreezeRPC(float duration, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        PlayerAvatar target = GetComponent<PlayerAvatar>();

        if (target == null)
            return;

        if (SemiFunc.IsMultiplayer() && (!PhotonNetwork.IsMasterClient || info.Sender != target.photonView.Owner))
            return;

        target.EnemyVisionFreezeTimerSet(duration);
        HideFromEnemies(target);
    }

    public static void HideFromEnemies(PlayerAvatar target)
    {
        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            EnemyMapReveal.Forget(enemy, target);
    }

    [PunRPC]
    public void SetWingsRPC(float duration, int levels)
    {
        if (SemiFunc.IsMultiplayer() && !PhotonNetwork.IsMasterClient)
            return;

        PlayerAvatar target = GetComponent<PlayerAvatar>();

        if (target == null)
            return;

        RevertWings();

        wingsRoutine = StartCoroutine(WingsRoutine(target, Mathf.Clamp(duration, 0f, 120f), Mathf.Clamp(levels, 1, 30)));
    }

    private IEnumerator WingsRoutine(PlayerAvatar target, float duration, int levels)
    {
        Traverse<float> wings = Traverse.Create(target).Field<float>("upgradeTumbleWings");

        wings.Value += levels;
        grantedWings = levels;

        float timer = duration;

        while (timer > 0f && target != null && !Traverse.Create(target).Field("deadSet").GetValue<bool>())
        {
            // The game only shows the wings while tumbling; keep them displayed for the whole duration.
            target.OverrideTumbleWings(false, 0.2f);

            if (target.upgradeTumbleWingsLogic != null)
                Traverse.Create(target.upgradeTumbleWingsLogic).Field("tumbleWingTimer").SetValue(1f);

            timer -= Time.deltaTime;
            yield return null;
        }

        RevertWings();
    }

    private void RevertWings()
    {
        if (wingsRoutine != null)
        {
            StopCoroutine(wingsRoutine);
            wingsRoutine = null;
        }

        PlayerAvatar target = GetComponent<PlayerAvatar>();

        if (target != null && grantedWings > 0)
        {
            Traverse<float> wings = Traverse.Create(target).Field<float>("upgradeTumbleWings");
            wings.Value = Mathf.Max(0f, wings.Value - grantedWings);
        }

        grantedWings = 0;
    }

    private void OnDisable()
    {
        RevertWings();
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class PhantomRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<PhantomRelay>() == null)
            __instance.gameObject.AddComponent<PhantomRelay>();
    }
}
