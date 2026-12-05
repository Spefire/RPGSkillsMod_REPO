using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class RangerSkill : Skill
{
    private readonly float Radius = SkillConfig.Radius("Ranger", 30f);
    private readonly float Duration = SkillConfig.Duration("Ranger", 20f);

    public RangerSkill()
    {
        Name = "Predator Sense";
        Description = "Marks enemies and allies on the map.";
        Cooldown = SkillConfig.Cooldown("Ranger", 60f);
        ActiveDuration = Duration;

        Properties.Add($"Radius: {Radius}m");
        Properties.Add($"Duration: {Duration}s");
    }

    public override bool Execute()
    {
        int revealed = RevealNearbyEnemies();
        int allies = RevealAllies();

        Plugin.Log.LogInfo($"Ranger skill used, revealed {revealed} enemies and {allies} allies.");

        return true;
    }

    private int RevealAllies()
    {
        if (GameDirector.instance == null)
            return 0;

        int revealed = 0;

        foreach (PlayerAvatar ally in GameDirector.instance.PlayerList)
        {
            if (ally == null)
                continue;

            if (Traverse.Create(ally).Field("isDisabled").GetValue<bool>() || Traverse.Create(ally).Field("deadSet").GetValue<bool>())
                continue;

            if (!SemiFunc.IsMultiplayer())
            {
                ally.GetComponent<AllyMapReveal>().RevealRPC(Duration);
            }
            else
            {
                ModNetwork.RpcToModdedPlayers(ally.photonView, nameof(AllyMapReveal.RevealRPC), Duration);
            }

            revealed++;
        }

        return revealed;
    }

    private int RevealNearbyEnemies()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        int revealed = 0;

        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            if (enemy == null || enemy.CenterTransform == null)
                continue;

            EnemyParent enemyParent = enemy.GetComponentInParent<EnemyParent>();

            if (enemyParent == null)
                continue;

            float distance = Vector3.Distance(
                enemy.CenterTransform.position,
                caster.transform.position);

            if (distance > Radius)
                continue;

            RevealEnemy(enemyParent);
            revealed++;
        }

        return revealed;
    }

    private void RevealEnemy(EnemyParent enemyParent)
    {
        if (!SemiFunc.IsMultiplayer())
        {
            enemyParent.GetComponent<EnemyMapReveal>().RevealRPC(Duration);
        }
        else
        {
            ModNetwork.RpcToModdedPlayers(enemyParent.GetComponent<PhotonView>(), nameof(EnemyMapReveal.RevealRPC), Duration);
        }
    }
}
