using Photon.Pun;
using UnityEngine;

internal class RikikiSkill : Skill
{
    private readonly float SizeMultiplier = SkillConfig.Float("Rikiki", "SizeMultiplier", 0.5f, 0.1f, 0.9f, "Size multiplier applied to the held valuable.");

    public RikikiSkill()
    {
        Name = "Rikiki";
        Description = "Halves the size of the valuable you're holding.";
        Cooldown = SkillConfig.Cooldown("Rikiki", 180f);

        AddProperty("Size: x{0:0.##}", SizeMultiplier);
    }

    public override bool Execute()
    {
        if (!ShrinkHeldItem())
            return false;

        Plugin.Log.LogInfo("Rikiki skill used.");

        return true;
    }

    private bool ShrinkHeldItem()
    {
        Transform heldTransform = PlayerAvatar.instance.physGrabber.grabbedObjectTransform;

        if (heldTransform == null)
            return Fail("no item held");

        PhysGrabObjectRelay relay = heldTransform.GetComponent<PhysGrabObjectRelay>();

        if (relay == null || !relay.CanDuplicate())
            return Fail("held item isn't a valuable");

        if (relay.IsShrunk)
            return Fail("held item is already shrunk");

        if (!SemiFunc.IsMultiplayer())
        {
            relay.Shrink(SizeMultiplier);
            return true;
        }

        if (ModNetwork.RpcToModdedPlayers(relay.GetComponent<PhotonView>(), nameof(PhysGrabObjectRelay.ShrinkRPC), SizeMultiplier) == 0)
            return Fail("no modded player to sync with");

        return true;
    }
}
