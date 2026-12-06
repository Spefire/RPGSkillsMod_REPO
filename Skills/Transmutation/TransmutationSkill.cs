using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class TransmutationSkill : Skill
{
    private readonly int DollarsPerHealth = SkillConfig.Int("Transmutation", "DollarsPerHealth", 500, 1, 1000000, "Dollars of value per health point sacrificed.");
    private readonly int MinHealthCost = SkillConfig.Int("Transmutation", "MinHealthCost", 5, 0, 1000, "Minimum health sacrificed.");
    private readonly int MaxHealthCost = SkillConfig.Int("Transmutation", "MaxHealthCost", 75, 0, 1000, "Maximum health sacrificed.");

    public TransmutationSkill()
    {
        Name = "Transmutation";
        Description = "Sacrifice health to copy the valuable you're holding.";
        Cooldown = SkillConfig.Cooldown("Transmutation", 180f);

        Properties.Add($"Health cost: 1 per ${DollarsPerHealth} ({MinHealthCost}-{MaxHealthCost})");
    }

    public override bool Execute()
    {
        if (!TransmuteHeldItem())
        {
            Plugin.Log.LogInfo("Transmutation skill failed: no valuable held, not enough health, or the host can't relay it.");
            return false;
        }

        Plugin.Log.LogInfo("Transmutation skill used.");

        return true;
    }

    private bool TransmuteHeldItem()
    {
        PlayerAvatar caster = PlayerAvatar.instance;
        Transform heldTransform = caster.physGrabber.grabbedObjectTransform;

        if (heldTransform == null)
            return false;

        PhysGrabObjectRelay relay = heldTransform.GetComponent<PhysGrabObjectRelay>();

        if (relay == null || !relay.CanDuplicate())
            return false;

        float value = Traverse.Create(heldTransform.GetComponent<ValuableObject>()).Field("dollarValueOriginal").GetValue<float>();
        int cost = Mathf.Clamp(Mathf.CeilToInt(value / DollarsPerHealth), MinHealthCost, MaxHealthCost);

        if (Traverse.Create(caster.playerHealth).Field("health").GetValue<int>() <= cost)
            return false;

        bool duplicated = SemiFunc.IsMultiplayer()
            ? ModNetwork.TryRpcToMaster(relay.GetComponent<PhotonView>(), nameof(PhysGrabObjectRelay.DuplicateRPC))
            : relay.Duplicate();

        if (!duplicated)
            return false;

        caster.playerHealth.Hurt(cost, false, -1, false);

        return true;
    }
}
