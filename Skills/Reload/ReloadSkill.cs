using Photon.Pun;
using UnityEngine;

internal class ReloadSkill : Skill
{
    public ReloadSkill()
    {
        Name = "Reload";
        Description = "Recharges one battery bar of your held item.";
        Cooldown = SkillConfig.Cooldown("Reload", 30f);
    }

    public override bool Execute()
    {
        if (!ReloadHeldItem())
            return false;

        Plugin.Log.LogInfo("Reload skill used.");

        return true;
    }

    private bool ReloadHeldItem()
    {
        Transform heldTransform = PlayerAvatar.instance.physGrabber.grabbedObjectTransform;

        if (heldTransform == null)
            return Fail("no item held");

        PhysGrabObjectRelay relay = heldTransform.GetComponent<PhysGrabObjectRelay>();

        if (relay == null || !relay.CanRecharge())
            return Fail("held item can't be recharged or is already full");

        if (!SemiFunc.IsMultiplayer())
        {
            relay.Recharge();
            return true;
        }

        return ModNetwork.TryRpcToMaster(relay.GetComponent<PhotonView>(), nameof(PhysGrabObjectRelay.RechargeRPC));
    }
}
