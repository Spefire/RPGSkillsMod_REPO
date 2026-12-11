using Photon.Pun;
using UnityEngine;

internal class EnemyMapReveal : MonoBehaviour
{
    private const string MarkerName = "RPG_EnemyReveal";

    private static readonly Color MapMarkerColor = new Color(1f, 0f, 0f);

    [PunRPC]
    public void SetChaseTargetRPC(int casterViewId)
    {
        PhotonView casterView = PhotonView.Find(casterViewId);
        PlayerAvatar caster = casterView != null ? casterView.GetComponent<PlayerAvatar>() : null;
        Enemy enemy = GetComponentInChildren<Enemy>();

        if (caster != null && enemy != null)
            enemy.SetChaseTarget(caster);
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
