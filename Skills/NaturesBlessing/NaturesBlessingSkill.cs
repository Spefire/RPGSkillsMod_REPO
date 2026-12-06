using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class NaturesBlessingSkill : Skill
{
    private readonly int Health = SkillConfig.Int("NaturesBlessing", "Health", 50, 1, 1000, "Total health shared between healed players.");
    private readonly float Radius = SkillConfig.Radius("NaturesBlessing", 10f);

    public NaturesBlessingSkill()
    {
        Name = "Nature's Blessing";
        Description = "Heals nearby allies.";
        Cooldown = SkillConfig.Cooldown("NaturesBlessing", 30f);

        Properties.Add($"Radius: {Radius}m");
        Properties.Add($"Total health: {Health}");
    }

    public override bool Execute()
    {
        bool healed = HealNearbyPlayers();

        if (healed)
            Plugin.Log.LogInfo("Nature's Blessing skill used.");

        return healed;
    }

    private bool HealNearbyPlayers()
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        List<PlayerAvatar> recipients = new List<PlayerAvatar> { caster };

        foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
        {
            if (player == caster)
                continue;

            float distance = Vector3.Distance(player.transform.position, caster.transform.position);
            if (distance <= Radius)
                recipients.Add(player);
        }

        List<PlayerAvatar> needsHeal = new List<PlayerAvatar>();
        Dictionary<PlayerAvatar, int> missingHealth = new Dictionary<PlayerAvatar, int>();

        foreach (PlayerAvatar player in recipients)
        {
            int missing = GetMissingHealth(player);
            if (missing > 0)
            {
                needsHeal.Add(player);
                missingHealth[player] = missing;
            }
        }

        if (needsHeal.Count == 0)
            return Fail("nobody nearby needs healing");

        int pool = Health;
        Dictionary<PlayerAvatar, int> healAmounts = new Dictionary<PlayerAvatar, int>();

        while (pool > 0 && needsHeal.Count > 0)
        {
            int share = pool / needsHeal.Count;
            if (share <= 0)
                break;

            List<PlayerAvatar> capped = new List<PlayerAvatar>();

            foreach (PlayerAvatar player in needsHeal)
            {
                int give = Mathf.Min(share, missingHealth[player]);
                healAmounts[player] = healAmounts.TryGetValue(player, out int existing) ? existing + give : give;
                pool -= give;

                missingHealth[player] -= give;
                if (missingHealth[player] <= 0)
                    capped.Add(player);
            }

            foreach (PlayerAvatar player in capped)
                needsHeal.Remove(player);
        }

        if (healAmounts.Count == 0)
            return Fail("nobody nearby needs healing");

        bool needsRelay = SemiFunc.IsMultiplayer() && !PhotonNetwork.IsMasterClient;

        if (needsRelay && healAmounts.Keys.Any(player => player != caster) && !ModNetwork.EnsureHostHasMod())
            return false;

        foreach (KeyValuePair<PlayerAvatar, int> entry in healAmounts)
        {
            if (entry.Key == caster)
                caster.playerHealth.Heal(entry.Value, true);
            else if (needsRelay)
                ModNetwork.TryRpcToMaster(entry.Key.photonView, nameof(NaturesBlessingRelay.RequestHealRPC), entry.Value);
            else
                entry.Key.playerHealth.HealOther(entry.Value, true);
        }

        return true;
    }

    private static int GetMissingHealth(PlayerAvatar player)
    {
        Traverse healthTraverse = Traverse.Create(player.playerHealth);
        int currentHealth = healthTraverse.Field("health").GetValue<int>();
        int maxHealth = healthTraverse.Field("maxHealth").GetValue<int>();
        return Mathf.Max(0, maxHealth - currentHealth);
    }
}