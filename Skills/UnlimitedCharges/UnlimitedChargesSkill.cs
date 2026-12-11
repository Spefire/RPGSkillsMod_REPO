internal class UnlimitedChargesSkill : Skill
{
    private readonly float Duration = SkillConfig.Duration("UnlimitedCharges", 15f);

    public UnlimitedChargesSkill()
    {
        Name = "Unlimited Charges";
        Description = "Items you hold use no battery.";
        Cooldown = SkillConfig.Cooldown("UnlimitedCharges", 60f);
        ActiveDuration = Duration;

        AddProperty("Duration: {0}s", Duration);
    }

    public override bool Execute()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (caster == null)
            return Fail("player not found");

        if (!SemiFunc.IsMultiplayer())
            caster.GetComponent<UnlimitedChargesRelay>().StartUnlimitedChargesRPC(Duration);
        else if (!ModNetwork.TryRpcToMaster(caster.photonView, nameof(UnlimitedChargesRelay.StartUnlimitedChargesRPC), Duration))
            return false;

        Plugin.Log.LogInfo("Unlimited Charges skill used.");

        return true;
    }
}
