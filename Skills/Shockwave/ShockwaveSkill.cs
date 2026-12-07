using Photon.Pun;
using UnityEngine;

internal class ShockwaveSkill : Skill
{
    private readonly float Radius = SkillConfig.Radius("Shockwave", 10f);
    private readonly float StunDuration = SkillConfig.Duration("Shockwave", 10f);
    private const float ExplosionForce = 70f;
    private const float UpwardsModifier = 5f;

    public ShockwaveSkill()
    {
        Name = "Shockwave";
        Description = "Stuns all nearby enemies.";
        Cooldown = SkillConfig.Cooldown("Shockwave", 60f);
        ActiveDuration = StunDuration;

        AddProperty("Radius: {0}m", Radius);
        AddProperty("Stun duration: {0}s", StunDuration);
    }

    public override bool Execute()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (!PushBackNearbyEnemies(caster))
            return false;

        try
        {
            SkillVfx.PlayShockwaveEffect(caster.transform.position, Plugin.SelectedClass, Radius);
        }
        catch (System.Exception ex)
        {
            Plugin.Log.LogWarning($"Shockwave VFX failed: {ex}");
        }

        Plugin.Log.LogInfo("Shockwave skill used.");

        return true;
    }

    private bool PushBackNearbyEnemies(PlayerAvatar caster)
    {
        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            Vector3 offset = enemy.CenterTransform.position - caster.transform.position;
            float distance = offset.magnitude;

            if (distance > Radius)
                continue;

            if (!SemiFunc.IsMultiplayer())
            {
                EnemyStateStunned stunned = enemy.GetComponent<EnemyStateStunned>();

                if (stunned != null)
                    stunned.Set(StunDuration);

                Rigidbody rb = enemy.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.AddExplosionForce(ExplosionForce, caster.transform.position, Radius, UpwardsModifier, ForceMode.Impulse);
                }
            }
            else
            {
                PhotonView photonView = enemy.GetComponentInParent<EnemyParent>().GetComponent<PhotonView>();

                if (!ModNetwork.TryRpcToMaster(photonView, nameof(EnemyMapReveal.StunAndPushRPC), caster.transform.position, StunDuration, ExplosionForce, Radius, UpwardsModifier))
                    return false;
            }
        }

        return true;
    }
}
