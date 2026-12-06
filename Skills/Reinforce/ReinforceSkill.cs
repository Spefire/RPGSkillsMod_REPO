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
            return false;

        Plugin.Log.LogInfo("Reinforce skill used.");

        return true;
    }

    private bool ReinforceHeldItem()
    {
        Transform heldTransform = PlayerAvatar.instance.physGrabber.grabbedObjectTransform;

        if (heldTransform == null)
            return Fail("no item held");

        PhysGrabObject heldObject = heldTransform.GetComponent<PhysGrabObject>();

        if (heldObject == null)
            return Fail("held item can't be reinforced");

        if (!SemiFunc.IsMultiplayer())
        {
            heldObject.OverrideIndestructible(IndestructibleDuration);
            return true;
        }

        return ModNetwork.TryRpcToMaster(heldObject.GetComponent<PhotonView>(), nameof(PhysGrabObjectRelay.OverrideIndestructibleRPC), IndestructibleDuration);
    }
}
