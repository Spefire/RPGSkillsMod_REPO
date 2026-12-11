using UnityEngine;

internal class MiniRunnerSkill : Skill
{
    private bool active;
    private float timer;

    private readonly PlayerScale scale = new PlayerScale();

    private readonly float Duration = SkillConfig.Duration("MiniRunner", 15f);
    private readonly float SizeMultiplier = SkillConfig.Float("MiniRunner", "SizeMultiplier", 0.33f, 0.1f, 1f, "Size multiplier while shrunk.");

    public MiniRunnerSkill()
    {
        Name = "Mini Runner";
        Description = "Infinite stamina and shrink.";
        Cooldown = SkillConfig.Cooldown("MiniRunner", 60f);
        ActiveDuration = Duration;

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

        return true;
    }

    private void Deactivate()
    {
        active = false;

        scale.Restore();

        Plugin.Log.LogInfo("Mini Runner skill ended.");
    }
}
