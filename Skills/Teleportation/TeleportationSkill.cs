using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class TeleportationSkill : Skill
{
    private const string BaseName = "Teleportation";

    private readonly float RemoveCooldown = SkillConfig.Cooldown("Teleportation", 180f);
    private readonly float PlaceCooldown = SkillConfig.Float("Teleportation", "PlaceCooldown", 5f, 0f, 600f, "Cooldown in seconds after placing a beacon.");
    private readonly float TriggerRadius = TeleportationRelay.TriggerRadius;

    private int beaconsPlaced;

    public TeleportationSkill()
    {
        Name = BaseName;
        Description = "Link two beacons that teleport everyone.";
        Cooldown = RemoveCooldown;

        AddProperty("Place cooldown: {0:0}s", PlaceCooldown);
        AddProperty("Radius: {0}m", TriggerRadius);
    }

    public override bool Execute()
    {
        PlayerAvatar avatar = PlayerAvatar.instance;

        if (avatar == null || PlayerController.instance == null)
            return Fail("player not found");

        if (Traverse.Create(avatar).Field("deadSet").GetValue<bool>() || Traverse.Create(avatar).Field("isDisabled").GetValue<bool>())
            return Fail("player is dead or disabled");

        if (beaconsPlaced < 2)
            return PlaceBeacon();

        return RemoveBeacons();
    }

    // Name is refreshed after Execute so the chat announcement says what was just done.
    public override void Update()
    {
        Name = beaconsPlaced == 0 ? "Place first beacon" : beaconsPlaced == 1 ? "Place second beacon" : "Remove beacons";
    }

    public override void Cancel()
    {
        Name = BaseName;
        Cooldown = RemoveCooldown;

        if (beaconsPlaced == 0)
            return;

        beaconsPlaced = 0;
        TeleportationRelay.Broadcast(0, false, Vector3.zero);
        TeleportationRelay.Broadcast(1, false, Vector3.zero);
    }

    private bool PlaceBeacon()
    {
        TeleportationRelay.Broadcast(beaconsPlaced, true, PlayerController.instance.transform.position);

        beaconsPlaced++;
        Cooldown = PlaceCooldown;

        Plugin.Log.LogInfo($"Teleportation beacon {beaconsPlaced} placed.");

        return true;
    }

    private bool RemoveBeacons()
    {
        beaconsPlaced = 0;
        Cooldown = RemoveCooldown;

        TeleportationRelay.Broadcast(0, false, Vector3.zero);
        TeleportationRelay.Broadcast(1, false, Vector3.zero);

        Plugin.Log.LogInfo("Teleportation beacons removed.");

        return true;
    }

    internal static void ReleaseHeldObject(PlayerAvatar avatar)
    {
        Transform held = avatar.physGrabber.grabbedObjectTransform;

        if (held == null)
            return;

        PhotonView view = held.GetComponent<PhotonView>();

        if (view != null)
            avatar.physGrabber.ReleaseObject(view.ViewID, 1f);
    }

    // Same approach as the game's own debug teleport: the avatar follows the controller, or the tumble body while tumbling.
    internal static void TeleportPlayer(PlayerAvatar avatar, Vector3 position)
    {
        if (Traverse.Create(avatar).Field("isTumbling").GetValue<bool>())
        {
            PhysGrabObject tumbleBody = Traverse.Create(avatar).Field("tumble").Field("physGrabObject").GetValue<PhysGrabObject>();

            if (tumbleBody != null)
            {
                tumbleBody.Teleport(position + Vector3.up * 0.3f, tumbleBody.transform.rotation);
                return;
            }
        }

        PlayerController controller = PlayerController.instance;

        controller.transform.position = position;
        controller.rb.position = position;
        controller.rb.linearVelocity = Vector3.zero;
        controller.Velocity = Vector3.zero;
        controller.VelocityRelative = Vector3.zero;
        controller.CollisionController.ResetFalling();
    }
}
