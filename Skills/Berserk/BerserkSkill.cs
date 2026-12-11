using UnityEngine;

internal class BerserkSkill : Skill
{
    private bool active;
    private float timer;

    private readonly PlayerScale scale = new PlayerScale();
    private readonly int StrengthLevels = SkillConfig.Int("Berserk", "StrengthLevels", 20, 1, 100, "Grab and throw strength levels granted.");
    private readonly float SizeMultiplier = SkillConfig.Float("Berserk", "SizeMultiplier", 1.5f, 1f, 2f, "Size multiplier while berserk.");
    private readonly float Duration = SkillConfig.Duration("Berserk", 15f);

    public BerserkSkill()
    {
        Name = "Berserk";
        Description = "Grow bigger, boost your strength and never overcharge.";
        Cooldown = SkillConfig.Cooldown("Berserk", 60f);
        ActiveDuration = Duration;

        AddProperty("Strength levels: +{0}", StrengthLevels);
        AddProperty("Size: x{0:0.##}", SizeMultiplier);
        AddProperty("Duration: {0}s", Duration);
    }

    public override bool Execute()
    {
        if (!ActivateBerserk())
            return false;

        Plugin.Log.LogInfo("Berserk skill activated.");

        return true;
    }

    public override void Update()
    {
        if (!active)
            return;

        timer -= Time.deltaTime;

        if (PhysGrabber.instance != null)
            PhysGrabber.instance.OverrideOverchargeDisable(0.2f);

        if (timer <= 0f)
            DeactivateBerserk();
    }

    private bool ActivateBerserk()
    {
        if (active)
            return Fail("already active");

        if (SemiFunc.IsMultiplayer() && !ModNetwork.EnsureHostHasMod())
            return Fail("host doesn't have the mod");

        if (!scale.Apply(SizeMultiplier))
            return Fail("player collision not found");

        active = true;
        timer = Duration;

        BerserkRelay.Broadcast(StrengthLevels);

        return true;
    }

    public override void Cancel()
    {
        if (active)
            DeactivateBerserk();
    }

    private void DeactivateBerserk()
    {
        active = false;

        scale.Restore();

        BerserkRelay.Broadcast(0);

        Plugin.Log.LogInfo("Berserk skill ended.");
    }
}