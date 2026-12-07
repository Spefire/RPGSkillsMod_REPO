using UnityEngine;

internal class DoomSkill : Skill
{
    private readonly float Radius = SkillConfig.Radius("Doom", 10f);
    private readonly float Duration = SkillConfig.Duration("Doom", 5f);

    public DoomSkill()
    {
        Name = "Doom";
        Description = "Launches a vortex that pulls everything in.";
        Cooldown = SkillConfig.Cooldown("Doom", 180f);

        AddProperty("Radius: {0}m", Radius);
        AddProperty("Duration: {0}s", Duration);
    }

    public override bool Execute()
    {
        PlayerAvatar caster = PlayerAvatar.instance;
        Camera view = Camera.main;

        if (caster == null || view == null)
            return Fail("player or camera not found");

        Vector3 origin = view.transform.position;
        Vector3 direction = view.transform.forward;

        if (!SemiFunc.IsMultiplayer())
        {
            caster.GetComponent<DoomRelay>().Launch(origin, direction, Duration, Radius);
        }
        else if (!ModNetwork.TryRpcToMaster(caster.photonView, nameof(DoomRelay.RequestDoomRPC), origin, direction, Duration, Radius))
        {
            return false;
        }

        Plugin.Log.LogInfo("Doom skill used.");

        return true;
    }
}
