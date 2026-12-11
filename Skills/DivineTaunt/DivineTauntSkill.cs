using Photon.Pun;
using UnityEngine;

internal class DivineTauntSkill : Skill
{
    private readonly float Duration = SkillConfig.Duration("DivineTaunt", 15f);

    public DivineTauntSkill()
    {
        Name = "Divine Taunt";
        Description = "Invulnerable, but enemies target you.";
        Cooldown = SkillConfig.Cooldown("DivineTaunt", 60f);
        ActiveDuration = Duration;

        AddProperty("Duration: {0}s", Duration);
    }

    public override bool Execute()
    {
        if (!TauntEnemies())
            return false;

        PlayerAvatar.instance.playerHealth.InvincibleSet(Duration);

        Plugin.Log.LogInfo("Divine Taunt skill used.");

        return true;
    }

    private bool TauntEnemies()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            if (!SemiFunc.IsMultiplayer())
            {
                EnemyMapReveal.ForceChase(enemy, caster);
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
