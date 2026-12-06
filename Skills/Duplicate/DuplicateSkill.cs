using Photon.Pun;
using UnityEngine;

internal class DuplicateSkill : Skill
{
    public DuplicateSkill()
    {
        Name = "Duplicate";
        Description = "Copies the valuable you're holding.";
        Cooldown = SkillConfig.Cooldown("Duplicate", 180f);
    }

    public override bool Execute()
    {
        if (!DuplicateHeldItem())
        {
            Plugin.Log.LogInfo("Duplicate skill failed: no valuable held, or the host can't relay it.");
            return false;
        }

        Plugin.Log.LogInfo("Duplicate skill used.");

        return true;
    }

    private bool DuplicateHeldItem()
    {
        Transform heldTransform = PlayerAvatar.instance.physGrabber.grabbedObjectTransform;

        if (heldTransform == null)
            return false;

        PhysGrabObjectRelay relay = heldTransform.GetComponent<PhysGrabObjectRelay>();

        if (relay == null || !relay.CanDuplicate())
            return false;

        if (!SemiFunc.IsMultiplayer())
            return relay.Duplicate();

        return ModNetwork.TryRpcToMaster(relay.GetComponent<PhotonView>(), nameof(PhysGrabObjectRelay.DuplicateRPC));
    }
}
