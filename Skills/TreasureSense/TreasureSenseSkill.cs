using UnityEngine;

internal class TreasureSenseSkill : Skill
{
    private readonly float Radius = SkillConfig.Radius("TreasureSense", 15f);

    public TreasureSenseSkill()
    {
        Name = "Treasure Sense";
        Description = "Reveals nearby valuables.";
        Cooldown = SkillConfig.Cooldown("TreasureSense", 60f);

        Properties.Add($"Radius: {Radius}m");
    }

    public override bool Execute()
    {
        RevealNearbyValuables();

        Plugin.Log.LogInfo("Treasure Sense skill used.");

        return true;
    }

    private void RevealNearbyValuables()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        foreach (ValuableObject valuable in Object.FindObjectsByType<ValuableObject>(FindObjectsSortMode.None))
        {
            float distance = Vector3.Distance(
                valuable.transform.position,
                caster.transform.position);

            if (distance > Radius)
                continue;

            valuable.Discover(ValuableDiscoverGraphic.State.Discover);
        }
    }
}
