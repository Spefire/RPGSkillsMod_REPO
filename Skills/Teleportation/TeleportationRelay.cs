using System.Collections.Generic;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

internal class TeleportationRelay : MonoBehaviour
{
    public static readonly float TriggerRadius = SkillConfig.Radius("Teleportation", 1.5f);

    private const float RearmMargin = 1f;

    private static readonly List<TeleportationRelay> Instances = new List<TeleportationRelay>();
    private static bool armed;

    private readonly ParticleSystem[] beacons = new ParticleSystem[2];
    private readonly bool[] placed = new bool[2];
    private readonly Vector3[] positions = new Vector3[2];

    private PlayerAvatar avatar;

    private void Awake()
    {
        avatar = GetComponent<PlayerAvatar>();
        Instances.Add(this);
    }

    [PunRPC]
    public void SetBeaconRPC(int index, bool active, Vector3 position, PhotonMessageInfo info = default(PhotonMessageInfo))
    {
        if (avatar == null || info.Sender != avatar.photonView.Owner)
            return;

        Apply(index, active, position);
    }

    public static void Broadcast(int index, bool active, Vector3 position)
    {
        PlayerAvatar caster = PlayerAvatar.instance;

        if (caster == null)
            return;

        if (!SemiFunc.IsMultiplayer())
        {
            TeleportationRelay relay = caster.GetComponent<TeleportationRelay>();

            if (relay != null)
                relay.Apply(index, active, position);

            return;
        }

        ModNetwork.RpcToModdedPlayers(caster.photonView, nameof(SetBeaconRPC), index, active, position);
    }

    private void Apply(int index, bool active, Vector3 position)
    {
        if (index < 0 || index > 1)
            return;

        Clear(index);

        placed[index] = active;
        positions[index] = position;

        if (!active)
            return;

        beacons[index] = SkillVfx.CreateBeaconEffect(position, PlayerClass.Enchanter);
        armed = false;
    }

    private void Update()
    {
        if (avatar == null || avatar != PlayerAvatar.instance || PlayerController.instance == null)
            return;

        if (!Instances.Exists(r => r.placed[0] && r.placed[1]))
        {
            armed = true;
            return;
        }

        if (Traverse.Create(avatar).Field("deadSet").GetValue<bool>() || Traverse.Create(avatar).Field("isDisabled").GetValue<bool>())
            return;

        Vector3 position = PlayerController.instance.transform.position;
        bool near = false;

        foreach (TeleportationRelay relay in Instances)
        {
            if (!relay.placed[0] || !relay.placed[1])
                continue;

            for (int i = 0; i < 2; i++)
            {
                float distance = Vector3.Distance(position, relay.positions[i]);

                if (distance > TriggerRadius + RearmMargin)
                    continue;

                near = true;

                if (distance <= TriggerRadius && armed)
                {
                    TeleportationSkill.ReleaseHeldObject(avatar);
                    TeleportationSkill.TeleportPlayer(avatar, relay.positions[1 - i]);
                    armed = false;

                    return;
                }
            }
        }

        if (!near)
            armed = true;
    }

    private void Clear(int index)
    {
        if (beacons[index] != null)
            Destroy(beacons[index].gameObject);

        beacons[index] = null;
    }

    private void OnDestroy()
    {
        Clear(0);
        Clear(1);
        Instances.Remove(this);
    }
}

[HarmonyPatch(typeof(PlayerAvatar), "Awake")]
internal static class TeleportationRelayPatch
{
    private static void Postfix(PlayerAvatar __instance)
    {
        if (__instance.GetComponent<TeleportationRelay>() == null)
            __instance.gameObject.AddComponent<TeleportationRelay>();
    }
}
