using Photon.Pun;
using UnityEngine;

internal class AssassinSkill : Skill
{
    private readonly float Duration = SkillConfig.Duration("Assassin", 15f);
    private readonly int WingsLevel = SkillConfig.Int("Assassin", "WingsLevel", 10, 1, 30, "Tumble wings level granted. 10 or more lets you fly freely while tumbling.");

    public AssassinSkill()
    {
        Name = "Phantom";
        Description = "Invisible to enemies, with wings to fly.";
        Cooldown = SkillConfig.Cooldown("Assassin", 60f);
        ActiveDuration = Duration;

        Properties.Add($"Duration: {Duration}s");
        Properties.Add($"Wings level: {WingsLevel}");
    }

    public override bool Execute()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (!FreezeEnemyVision(caster))
            return false;

        GrantWings(caster);

        PlayerController.instance.AntiGravity(Duration);

        Plugin.Log.LogInfo("Assassin skill used.");

        return true;
    }

    private void GrantWings(PlayerAvatar caster)
    {
        if (!SemiFunc.IsMultiplayer())
        {
            caster.GetComponent<AssassinVisionRelay>().SetWingsRPC(Duration, WingsLevel);
            return;
        }

        ModNetwork.TryRpcToMaster(caster.photonView, nameof(AssassinVisionRelay.SetWingsRPC), Duration, WingsLevel);
    }

    private bool FreezeEnemyVision(PlayerAvatar caster)
    {
        if (!SemiFunc.IsMultiplayer())
        {
            caster.EnemyVisionFreezeTimerSet(Duration);
            return true;
        }

        return ModNetwork.TryRpcToMaster(caster.photonView, nameof(AssassinVisionRelay.SetVisionFreezeRPC), Duration);
    }
}
