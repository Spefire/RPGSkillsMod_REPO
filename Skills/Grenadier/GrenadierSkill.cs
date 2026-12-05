using Photon.Pun;
using UnityEngine;

internal class GrenadierSkill : Skill
{
    private readonly int GrenadeCount = SkillConfig.Int("Grenadier", "Grenades", 5, 1, GrenadierSalvoRelay.MaxGrenades, "Number of grenades thrown by KABOUM.");

    public GrenadierSkill()
    {
        Name = "KABOUM";
        Description = "Launches a volley of explosive grenades in front of you. Explosions hurt everyone, you included.";
        Cooldown = SkillConfig.Cooldown("Grenadier", 90f);

        Properties.Add($"Grenades: {GrenadeCount}");
    }

    public override bool Execute()
    {
        PlayerAvatar caster = PlayerAvatar.instance;
        Camera view = Camera.main;

        if (caster == null || view == null)
            return false;

        Vector3 origin = view.transform.position;
        Vector3 direction = view.transform.forward;

        if (!SemiFunc.IsMultiplayer())
        {
            caster.GetComponent<GrenadierSalvoRelay>().Launch(origin, direction, GrenadeCount);
        }
        else if (!ModNetwork.TryRpcToMaster(caster.photonView, nameof(GrenadierSalvoRelay.RequestSalvoRPC), origin, direction, GrenadeCount))
        {
            return false;
        }

        Plugin.Log.LogInfo("Soldier KABOUM skill used.");

        return true;
    }
}
