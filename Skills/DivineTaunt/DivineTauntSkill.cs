using Photon.Pun;
using UnityEngine;

internal class DivineTauntSkill : Skill
{
    private readonly float Radius = SkillConfig.Radius("DivineTaunt", 15f);
    private readonly float Duration = SkillConfig.Duration("DivineTaunt", 10f);

    public DivineTauntSkill()
    {
        Name = "Divine Taunt";
        Description = "Invulnerable, but enemies target you.";
        Cooldown = SkillConfig.Cooldown("DivineTaunt", 60f);
        ActiveDuration = Duration;

        Properties.Add($"Duration: {Duration}s");
        Properties.Add($"Radius: {Radius}m");
    }

    public override bool Execute()
    {
        if (!TauntNearbyEnemies())
            return false;

        PlayerAvatar.instance.playerHealth.InvincibleSet(Duration);

        Plugin.Log.LogInfo("Divine Taunt skill used.");

        return true;
    }

    private bool TauntNearbyEnemies()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            float distance = Vector3.Distance(
                enemy.CenterTransform.position,
                caster.transform.position);

            if (distance > Radius)
                continue;

            if (!SemiFunc.IsMultiplayer())
            {
                enemy.SetChaseTarget(caster);
            }
            else
            {
                PhotonView photonView = enemy.GetComponentInParent<EnemyParent>().GetComponent<PhotonView>();

                if (!ModNetwork.TryRpcToMaster(photonView, nameof(EnemyMapReveal.SetChaseTargetRPC), caster.photonView.ViewID))
                    return false;
            }
        }

        return true;
    }
}
