using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class TeleportationSkill : Skill
{
    private const string BaseName = "Teleportation";

    private readonly float TeleportCooldown = SkillConfig.Cooldown("Teleportation", 30f);
    private readonly float PlaceCooldown = SkillConfig.Float("Teleportation", "PlaceCooldown", 5f, 0f, 600f, "Cooldown in seconds after placing the beacon.");

    private bool beaconPlaced;
    private Vector3 beaconPosition;

    public TeleportationSkill()
    {
        Name = BaseName;
        Description = "Place a beacon, then teleport to it.";
        Cooldown = TeleportCooldown;

        Properties.Add($"Place cooldown: {PlaceCooldown:0}s");
    }

    public override bool Execute()
    {
        PlayerAvatar avatar = PlayerAvatar.instance;

        if (avatar == null || PlayerController.instance == null)
            return Fail("player not found");

        if (Traverse.Create(avatar).Field("deadSet").GetValue<bool>() || Traverse.Create(avatar).Field("isDisabled").GetValue<bool>())
            return Fail("player is dead or disabled");

        if (!beaconPlaced)
            return PlaceBeacon();

        return TeleportToBeacon(avatar);
    }

    // Name is refreshed after Execute so the chat announcement says what was just done.
    public override void Update()
    {
        Name = beaconPlaced ? "Teleport to beacon" : "Place beacon";
    }

    public override void Cancel()
    {
        Name = BaseName;
        Cooldown = TeleportCooldown;

        if (!beaconPlaced)
            return;

        beaconPlaced = false;
        TeleportationRelay.Broadcast(false, Vector3.zero);
    }

    private bool PlaceBeacon()
    {
        beaconPosition = PlayerController.instance.transform.position;
        beaconPlaced = true;
        Cooldown = PlaceCooldown;

        TeleportationRelay.Broadcast(true, beaconPosition);

        Plugin.Log.LogInfo("Teleportation beacon placed.");

        return true;
    }

    private bool TeleportToBeacon(PlayerAvatar avatar)
    {
        ReleaseHeldObject(avatar);
        TeleportPlayer(avatar, beaconPosition);

        beaconPlaced = false;
        Cooldown = TeleportCooldown;

        TeleportationRelay.Broadcast(false, Vector3.zero);

        Plugin.Log.LogInfo("Teleportation used: teleported to the beacon.");

        return true;
    }

    private static void ReleaseHeldObject(PlayerAvatar avatar)
    {
        Transform held = avatar.physGrabber.grabbedObjectTransform;

        if (held == null)
            return;

        PhotonView view = held.GetComponent<PhotonView>();

        if (view != null)
            avatar.physGrabber.ReleaseObject(view.ViewID, 1f);
    }

    // Same approach as the game's own debug teleport: the avatar follows the controller, or the tumble body while tumbling.
    private static void TeleportPlayer(PlayerAvatar avatar, Vector3 position)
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
