using Photon.Pun;
using UnityEngine;

internal class DuplicatorSkill : Skill
{
    public DuplicatorSkill()
    {
        Name = "Duplicate";
        Description = "Creates a copy of the item you're currently holding.";
        Cooldown = SkillConfig.Cooldown("Duplicator", 120f);
    }

    public override bool Execute()
    {
        if (!DuplicateHeldItem())
        {
            Plugin.Log.LogInfo("Enchanter skill failed: no duplicable item held, or the host can't relay it.");
            return false;
        }

        Plugin.Log.LogInfo("Enchanter duplicate skill used.");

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
        {
            relay.Duplicate();
            return true;
        }

        return ModNetwork.TryRpcToMaster(relay.GetComponent<PhotonView>(), nameof(PhysGrabObjectRelay.DuplicateRPC));
    }
}
