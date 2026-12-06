using Photon.Pun;
using UnityEngine;

internal class ReinforceSkill : Skill
{
    private const float IndestructibleDuration = 999999f;

    public ReinforceSkill()
    {
        Name = "Reinforce";
        Description = "Makes your held item unbreakable.";
        Cooldown = SkillConfig.Cooldown("Reinforce", 60f);
    }

    public override bool Execute()
    {
        if (!ReinforceHeldItem())
        {
            Plugin.Log.LogInfo("Reinforce skill failed: no item held, or the host can't relay it.");
            return false;
        }

        Plugin.Log.LogInfo("Reinforce skill used.");

        return true;
    }

    private bool ReinforceHeldItem()
    {
        Transform heldTransform = PlayerAvatar.instance.physGrabber.grabbedObjectTransform;

        if (heldTransform == null)
            return false;

        PhysGrabObject heldObject = heldTransform.GetComponent<PhysGrabObject>();

        if (heldObject == null)
            return false;

        if (!SemiFunc.IsMultiplayer())
        {
            heldObject.OverrideIndestructible(IndestructibleDuration);
            return true;
        }

        return ModNetwork.TryRpcToMaster(heldObject.GetComponent<PhotonView>(), nameof(PhysGrabObjectRelay.OverrideIndestructibleRPC), IndestructibleDuration);
    }
}
