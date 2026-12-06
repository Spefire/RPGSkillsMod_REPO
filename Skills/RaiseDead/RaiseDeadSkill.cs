using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class RaiseDeadSkill : Skill
{
    private readonly int HealthSacrifice = SkillConfig.Int("RaiseDead", "HealthSacrifice", 25, 0, 1000, "Health sacrificed by the caster.");

    public RaiseDeadSkill()
    {
        Name = "Raise Dead";
        Description = "Sacrifice health to revive yourself or an ally.";
        Cooldown = SkillConfig.Cooldown("RaiseDead", 120f);

        Properties.Add($"Health sacrificed: {HealthSacrifice}");
    }

    public override bool Execute()
    {
        bool revived = ReviveSelfOrHeldAlly();

        Plugin.Log.LogInfo(revived
            ? "Raise Dead skill used."
            : "Raise Dead skill failed: not downed and not holding a dead ally's head.");

        return revived;
    }

    private bool ReviveSelfOrHeldAlly()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        PlayerAvatar target = FindReviveTarget(caster);

        if (target == null)
            return false;

        if (SemiFunc.IsMultiplayer() && !ModNetwork.EnsureHostHasMod())
            return false;

        caster.playerHealth.Hurt(HealthSacrifice, false, -1, false);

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
