using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class EnemyMapReveal : MonoBehaviour
{
    private const string MarkerName = "RPG_EnemyReveal";

    private static readonly Color MapMarkerColor = new Color(1f, 0f, 0f);

    [PunRPC]
    public void SetChaseTargetRPC(int casterViewId, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        PhotonView casterView = PhotonView.Find(casterViewId);
        PlayerAvatar caster = casterView != null ? casterView.GetComponent<PlayerAvatar>() : null;
        Enemy enemy = GetComponentInChildren<Enemy>();

        if (SemiFunc.IsMultiplayer() && (!PhotonNetwork.IsMasterClient || casterView == null || info.Sender != casterView.Owner))
            return;

        ForceChase(enemy, caster);
    }

    // Same effect as Enemy.SetChaseTarget, minus its guards: it ignores enemies that are already chasing or have chase/vision disabled.
    public static void ForceChase(Enemy enemy, PlayerAvatar target)
    {
        if (enemy == null || target == null || Traverse.Create(target).Field("isDisabled").GetValue<bool>())
            return;

        Traverse enemyTraverse = Traverse.Create(enemy);
        EnemyVision vision = enemyTraverse.Field("Vision").GetValue<EnemyVision>();
        EnemyState state = enemy.CurrentState;

        if (vision == null || !enemyTraverse.Field("HasStateChase").GetValue<bool>())
            return;

        if (state == EnemyState.None || state == EnemyState.Spawn || state == EnemyState.Stunned || state == EnemyState.Despawn)
            return;

        int targetId = target.photonView.ViewID;

        if (IsChasing(enemy, state, targetId))
            return;

        enemyTraverse.Field("DisableChaseTimer").SetValue(0f);
        Traverse.Create(vision).Field("DisableTimer").SetValue(0f);

        vision.VisionTrigger(targetId, target, false, false);

        enemy.CurrentState = EnemyState.ChaseBegin;
        enemyTraverse.Field("TargetPlayerViewID").SetValue(targetId);
        enemyTraverse.Field("TargetPlayerAvatar").SetValue(target);
    }

    // Makes the enemy lose sight of the player and, if it was hunting them, give up the chase.
    public static void Forget(Enemy enemy, PlayerAvatar target)
    {
        if (enemy == null || target == null)
            return;

        Traverse enemyTraverse = Traverse.Create(enemy);
        EnemyVision vision = enemyTraverse.Field("Vision").GetValue<EnemyVision>();
        int targetId = target.photonView.ViewID;

        if (vision != null)
        {
            vision.VisionTriggered[targetId] = false;
            vision.VisionsTriggered[targetId] = 0;
        }

        if (IsChasing(enemy, enemy.CurrentState, targetId))
            enemy.CurrentState = EnemyState.Roaming;
    }

    private static bool IsChasing(Enemy enemy, EnemyState state, int targetId)
    {
        bool chaseState = state == EnemyState.ChaseBegin || state == EnemyState.Chase || state == EnemyState.ChaseSlow;

        return chaseState && Traverse.Create(enemy).Field("TargetPlayerViewID").GetValue<int>() == targetId;
    }

    [PunRPC]
    public void StunAndPushRPC(Vector3 casterPosition, float stunDuration, float pushSpeed, float upwardSpeed)
    {
        StunAndPush(GetComponentInChildren<Enemy>(), casterPosition, stunDuration, pushSpeed, upwardSpeed);
    }

    // The enemy's rigidbody lives on a separate EnemyRigidbody object, not on the Enemy one.
    public static EnemyRigidbody GetBody(Enemy enemy)
    {
        EnemyParent parent = enemy != null ? enemy.GetComponentInParent<EnemyParent>() : null;

        return parent != null ? parent.GetComponentInChildren<EnemyRigidbody>() : null;
    }

    public static void StunAndPush(Enemy enemy, Vector3 casterPosition, float stunDuration, float pushSpeed, float upwardSpeed)
    {
        if (enemy == null)
            return;

        EnemyStateStunned stunned = enemy.GetComponent<EnemyStateStunned>();

        if (stunned != null)
            stunned.Set(stunDuration);

        EnemyRigidbody enemyBody = GetBody(enemy);
        Rigidbody rb = enemyBody != null ? enemyBody.GetComponent<Rigidbody>() : null;

        if (rb == null || rb.isKinematic)
            return;

        Vector3 away = rb.worldCenterOfMass - casterPosition;
        away.y = 0f;

        if (away.sqrMagnitude < 0.01f)
            away = Random.insideUnitSphere;

        away.y = 0f;

        enemyBody.DisableFollowPosition(0.25f, enemyBody.stunResetSpeed);
        rb.AddForce(away.normalized * pushSpeed + Vector3.up * upwardSpeed, ForceMode.VelocityChange);
    }

    [PunRPC]
    public void RevealRPC(float duration)
    {
        Enemy enemy = GetComponentInChildren<Enemy>();

        if (enemy == null || enemy.CenterTransform == null)
            return;

        MapMarker.Place(enemy.CenterTransform, MarkerName, MapMarkerColor, duration);
    }
}
