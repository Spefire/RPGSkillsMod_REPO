using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class RaiseDeadSkill : Skill
{
    public RaiseDeadSkill()
    {
        Name = "Raise Dead";
        Description = "Revive yourself or an ally.";
        Cooldown = SkillConfig.Cooldown("RaiseDead", 180f);

        AddProperty("Invincibility: {0}s", RaiseDeadRelay.InvincibilitySeconds);
    }

    public override bool Execute()
    {
        bool revived = ReviveSelfOrHeldAlly();

        if (revived)
            Plugin.Log.LogInfo("Raise Dead skill used.");

        return revived;
    }

    private bool ReviveSelfOrHeldAlly()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        PlayerAvatar target = FindReviveTarget(caster);

        if (target == null)
            return Fail("not downed and not holding a dead ally's head");

        if (SemiFunc.IsMultiplayer() && !ModNetwork.EnsureHostHasMod())
            return false;

        ReviveTarget(target);

        return true;
    }

    private void ReviveTarget(PlayerAvatar target)
    {
        if (!SemiFunc.IsMultiplayer())
        {
            RaiseDeadRelay.ReviveWithCorrectPosition(target, false);
            return;
        }

        ModNetwork.TryRpcToMaster(target.photonView, nameof(RaiseDeadRelay.RequestReviveRPC), false);
    }

    private PlayerAvatar FindReviveTarget(PlayerAvatar caster)
    {
        bool casterDisabled = Traverse.Create(caster).Field("isDisabled").GetValue<bool>();

        if (casterDisabled)
            return caster;

        Transform heldTransform = caster.physGrabber.grabbedObjectTransform;

        if (heldTransform == null)
            return null;

        PlayerDeathHead deathHead = heldTransform.GetComponent<PlayerDeathHead>();

        return deathHead != null ? deathHead.playerAvatar : null;
    }
}
