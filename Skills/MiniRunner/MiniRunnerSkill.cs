using UnityEngine;

internal class MiniRunnerSkill : Skill
{
    private bool active;
    private float timer;

    private readonly PlayerScale scale = new PlayerScale();
    private string grantedSteamId;
    private int grantedSpeedLevels;

    private readonly float Duration = SkillConfig.Duration("MiniRunner", 15f);
    private readonly int MinSpeedLevel = SkillConfig.Int("MiniRunner", "MinSpeedLevel", 4, 1, 20, "Minimum sprint speed level while shrunk.");
    private readonly float SizeMultiplier = SkillConfig.Float("MiniRunner", "SizeMultiplier", 0.33f, 0.1f, 1f, "Size multiplier while shrunk.");

    public MiniRunnerSkill()
    {
        Name = "Mini Runner";
        Description = "Infinite stamina, shrink and a minimum sprint speed.";
        Cooldown = SkillConfig.Cooldown("MiniRunner", 60f);
        ActiveDuration = Duration;

        AddProperty("Min. speed level: {0}", MinSpeedLevel);
        AddProperty("Size: x{0:0.##}", SizeMultiplier);
        AddProperty("Duration: {0}s", Duration);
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

        // Only tops up to the minimum: players who bought more upgrades keep their own level.
        grantedSteamId = SemiFunc.PlayerGetSteamID(PlayerAvatar.instance);
        StatsManager.instance.playerUpgradeSpeed.TryGetValue(grantedSteamId, out int currentLevel);
        grantedSpeedLevels = Mathf.Max(0, MinSpeedLevel - currentLevel);

        if (grantedSpeedLevels > 0)
            PunManager.instance.UpgradePlayerSprintSpeed(grantedSteamId, grantedSpeedLevels);

        return true;
    }

    private void Deactivate()
    {
        active = false;

        scale.Restore();

        if (grantedSpeedLevels > 0)
        {
            if (PunManager.instance != null)
                PunManager.instance.UpgradePlayerSprintSpeed(grantedSteamId, -grantedSpeedLevels);
            else
                Plugin.Log.LogWarning("Mini Runner skill ended but the speed bonus could not be reverted.");
        }

        grantedSteamId = null;
        grantedSpeedLevels = 0;

        Plugin.Log.LogInfo("Mini Runner skill ended.");
    }
}
