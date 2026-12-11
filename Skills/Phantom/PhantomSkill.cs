using Photon.Pun;
using UnityEngine;

internal class PhantomSkill : Skill
{
    private readonly float Duration = SkillConfig.Duration("Phantom", 15f);
    private readonly int WingsLevel = SkillConfig.Int("Phantom", "WingsLevel", 10, 1, 30, "Tumble wings level granted. 10 or more lets you fly freely while tumbling.");

    public PhantomSkill()
    {
        Name = "Phantom";
        Description = "Invisible to enemies, with wings to fly.";
        Cooldown = SkillConfig.Cooldown("Phantom", 60f);
        ActiveDuration = Duration;

        AddProperty("Duration: {0}s", Duration);
        AddProperty("Wings level: {0}", WingsLevel);
    }

    public override bool Execute()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (!FreezeEnemyVision(caster))
            return false;

        GrantWings(caster);

        PlayerController.instance.AntiGravity(Duration);

        Plugin.Log.LogInfo("Phantom skill used.");

        return true;
    }

    private void GrantWings(PlayerAvatar caster)
    {
        if (!SemiFunc.IsMultiplayer())
        {
            caster.GetComponent<PhantomRelay>().SetWingsRPC(Duration, WingsLevel);
            return;
        }

        ModNetwork.TryRpcToMaster(caster.photonView, nameof(PhantomRelay.SetWingsRPC), Duration, WingsLevel);
    }

    private bool FreezeEnemyVision(PlayerAvatar caster)
    {
        if (!SemiFunc.IsMultiplayer())
        {
            caster.EnemyVisionFreezeTimerSet(Duration);
            PhantomRelay.HideFromEnemies(caster);
            return true;
        }

        return ModNetwork.TryRpcToMaster(caster.photonView, nameof(PhantomRelay.SetVisionFreezeRPC), Duration);
    }
}
