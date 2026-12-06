using Photon.Pun;
using UnityEngine;

internal class KaboumSkill : Skill
{
    private readonly int GrenadeCount = SkillConfig.Int("Kaboum", "Grenades", 3, 1, KaboumRelay.MaxGrenades, "Number of grenades thrown by Kaboum.");

    public KaboumSkill()
    {
        Name = "Kaboum";
        Description = "Launches a grenade volley. Hurts allies too.";
        Cooldown = SkillConfig.Cooldown("Kaboum", 60f);

        Properties.Add($"Grenades: {GrenadeCount}");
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
            caster.GetComponent<KaboumRelay>().Launch(origin, direction, GrenadeCount);
        }
        else if (!ModNetwork.TryRpcToMaster(caster.photonView, nameof(KaboumRelay.RequestSalvoRPC), origin, direction, GrenadeCount))
        {
            return false;
        }

        Plugin.Log.LogInfo("Kaboum skill used.");

        return true;
    }
}
