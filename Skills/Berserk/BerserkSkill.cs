using System.Collections.Generic;
using UnityEngine;

internal class BerserkSkill : Skill
{
    private bool active;
    private float timer;

    private readonly PlayerScale scale = new PlayerScale();
    private readonly int MinStrengthLevel = SkillConfig.Int("Berserk", "MinStrengthLevel", 12, 1, 100, "Minimum grab and throw strength level while berserk.");
    private readonly float SizeMultiplier = SkillConfig.Float("Berserk", "SizeMultiplier", 1.5f, 1f, 2f, "Size multiplier while berserk.");
    private readonly float Duration = SkillConfig.Duration("Berserk", 15f);

    public BerserkSkill()
    {
        Name = "Berserk";
        Description = "Grow bigger, raise your strength to a minimum and never overcharge.";
        Cooldown = SkillConfig.Cooldown("Berserk", 60f);
        ActiveDuration = Duration;

        AddProperty("Min. strength level: {0}", MinStrengthLevel);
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

        BerserkRelay.Broadcast(MissingLevels(StatsManager.instance.playerUpgradeStrength), MissingLevels(StatsManager.instance.playerUpgradeThrow));

        return true;
    }

    // Only tops up to the minimum: players who bought more upgrades keep their own level.
    private int MissingLevels(Dictionary<string, int> upgrades)
    {
        string steamId = SemiFunc.PlayerGetSteamID(PlayerAvatar.instance);

        upgrades.TryGetValue(steamId, out int level);

        return Mathf.Max(0, MinStrengthLevel - level);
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

        BerserkRelay.Broadcast(0, 0);

        Plugin.Log.LogInfo("Berserk skill ended.");
    }
}