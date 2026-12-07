using UnityEngine;

internal class BerserkSkill : Skill
{
    private bool active;
    private float timer;
    private string grantedSteamId;

    private readonly PlayerScale scale = new PlayerScale();
    private readonly int StrengthLevels = SkillConfig.Int("Berserk", "StrengthLevels", 20, 1, 100, "Grab and throw strength levels granted.");
    private readonly float SizeMultiplier = SkillConfig.Float("Berserk", "SizeMultiplier", 1.5f, 1f, 2f, "Size multiplier while berserk.");
    private readonly float Duration = SkillConfig.Duration("Berserk", 15f);

    public BerserkSkill()
    {
        Name = "Berserk";
        Description = "Grow bigger, boost your strength and never overcharge.";
        Cooldown = SkillConfig.Cooldown("Berserk", 30f);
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

        if (!scale.Apply(SizeMultiplier))
            return Fail("player collision not found");

        active = true;
        timer = Duration;
        grantedSteamId = SemiFunc.PlayerGetSteamID(PlayerAvatar.instance);

        PunManager.instance.UpgradePlayerGrabStrength(grantedSteamId, StrengthLevels);
        PunManager.instance.UpgradePlayerThrowStrength(grantedSteamId, StrengthLevels);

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

        if (PunManager.instance != null && grantedSteamId != null)
        {
            PunManager.instance.UpgradePlayerGrabStrength(grantedSteamId, -StrengthLevels);
            PunManager.instance.UpgradePlayerThrowStrength(grantedSteamId, -StrengthLevels);
        }
        else
        {
            Plugin.Log.LogWarning("Berserk skill ended but the strength bonus could not be reverted.");
        }

        grantedSteamId = null;

        Plugin.Log.LogInfo("Berserk skill ended.");
    }
}