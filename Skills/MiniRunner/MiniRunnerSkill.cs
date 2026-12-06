using UnityEngine;

internal class MiniRunnerSkill : Skill
{
    private bool active;
    private float timer;

    private readonly PlayerScale scale = new PlayerScale();
    private string grantedSteamId;

    private readonly float Duration = SkillConfig.Duration("MiniRunner", 15f);
    private readonly int SpeedLevels = SkillConfig.Int("MiniRunner", "SpeedLevels", 3, 1, 20, "Sprint speed levels granted while shrunk.");
    private readonly float SizeMultiplier = SkillConfig.Float("MiniRunner", "SizeMultiplier", 0.25f, 0.1f, 1f, "Size multiplier while shrunk.");

    public MiniRunnerSkill()
    {
        Name = "Mini Runner";
        Description = "Infinite stamina, shrink and run faster.";
        Cooldown = SkillConfig.Cooldown("MiniRunner", 60f);
        ActiveDuration = Duration;

        Properties.Add($"Speed levels: +{SpeedLevels}");
        Properties.Add($"Size: x{SizeMultiplier:0.##}");
        Properties.Add($"Duration: {Duration}s");
    }

    public override bool Execute()
    {
        if (!Activate())
            return false;

        Plugin.Log.LogInfo("Mini Runner skill activated.");

        return true;
    }

    public override void Update()
    {
        if (!active)
            return;

        PlayerController.instance.EnergyCurrent = PlayerController.instance.EnergyStart;

        timer -= Time.deltaTime;

        if (timer <= 0f)
            Deactivate();
    }

    public override void Cancel()
    {
        if (active)
            Deactivate();
    }

    private bool Activate()
    {
        if (active)
            return Fail("already active");

        if (!scale.Apply(SizeMultiplier))
            return Fail("player collision not found");

        active = true;
        timer = Duration;

        grantedSteamId = SemiFunc.PlayerGetSteamID(PlayerAvatar.instance);
        PunManager.instance.UpgradePlayerSprintSpeed(grantedSteamId, SpeedLevels);

        return true;
    }

    private void Deactivate()
    {
        active = false;

        scale.Restore();

        if (PunManager.instance != null && grantedSteamId != null)
            PunManager.instance.UpgradePlayerSprintSpeed(grantedSteamId, -SpeedLevels);
        else
            Plugin.Log.LogWarning("Mini Runner skill ended but the speed bonus could not be reverted.");

        grantedSteamId = null;

        Plugin.Log.LogInfo("Mini Runner skill ended.");
    }
}
