using Photon.Pun;
using UnityEngine;

internal class ReloaderSkill : Skill
{
    public ReloaderSkill()
    {
        Name = "Reload";
        Description = "Fully recharges the item you're currently holding.";
        Cooldown = SkillConfig.Cooldown("Reloader", 45f);
    }

    public override bool Execute()
    {
        if (!ReloadHeldItem())
        {
            Plugin.Log.LogInfo("Soldier skill failed: no rechargeable item held, or the host can't relay it.");
            return false;
        }

        Plugin.Log.LogInfo("Soldier reload skill used.");

        return true;
    }

    private bool ReloadHeldItem()
    {
        Transform heldTransform = PlayerAvatar.instance.physGrabber.grabbedObjectTransform;

        if (heldTransform == null)
            return false;

        PhysGrabObjectRelay relay = heldTransform.GetComponent<PhysGrabObjectRelay>();

        if (relay == null || !relay.CanRecharge())
            return false;

        if (!SemiFunc.IsMultiplayer())
        {
            relay.Recharge();
            return true;
        }

        return ModNetwork.TryRpcToMaster(relay.GetComponent<PhotonView>(), nameof(PhysGrabObjectRelay.RechargeRPC));
    }
}
