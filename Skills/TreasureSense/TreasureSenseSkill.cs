using HarmonyLib;
using UnityEngine;

internal class TreasureSenseSkill : Skill
{
    public TreasureSenseSkill()
    {
        Name = "Treasure Sense";
        Description = "Reveals valuables in your room.";
        Cooldown = SkillConfig.Cooldown("TreasureSense", 30f);
    }

    public override bool Execute()
    {
        RevealRoomValuables();

        Plugin.Log.LogInfo("Treasure Sense skill used.");

        return true;
    }

    private void RevealRoomValuables()
    {
        RoomVolumeCheck casterRooms = PlayerAvatar.instance.RoomVolumeCheck;

        foreach (ValuableObject valuable in Object.FindObjectsByType<ValuableObject>(FindObjectsSortMode.None))
        {
            RoomVolumeCheck valuableRooms = Traverse.Create(valuable).Field("roomVolumeCheck").GetValue<RoomVolumeCheck>();

            if (SharesRoom(casterRooms, valuableRooms))
                valuable.Discover(ValuableDiscoverGraphic.State.Discover);
        }
    }

    private static bool SharesRoom(RoomVolumeCheck a, RoomVolumeCheck b)
    {
        if (a == null || b == null)
            return false;

        foreach (RoomVolume room in a.CurrentRooms)
        {
            if (b.CurrentRooms.Contains(room))
                return true;
        }

        return false;
    }
}
