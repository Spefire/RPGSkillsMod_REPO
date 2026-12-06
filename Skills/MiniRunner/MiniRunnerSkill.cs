using UnityEngine;

internal class MiniRunnerSkill : Skill
{
    private bool active;
    private float timer;

    private Vector3 originalStandScale;
    private Vector3 originalCrouchScale;
    private Vector3 originalCameraOffset;
    private float originalCrouchCameraPosition;
    private string grantedSteamId;

    private readonly float Duration = SkillConfig.Duration("MiniRunner", 15f);
    private readonly int SpeedLevels = SkillConfig.Int("MiniRunner", "SpeedLevels", 4, 1, 20, "Sprint speed levels granted while shrunk.");
    private readonly float SizeMultiplier = SkillConfig.Float("MiniRunner", "SizeMultiplier", 0.25f, 0.1f, 1f, "Size multiplier while shrunk.");

    public MiniRunnerSkill()
    {
        Name = "Mini Runner";
        Description = "Infinite stamina, shrink and run faster.";
        Cooldown = SkillConfig.Cooldown("MiniRunner", 60f);
        ActiveDuration = Duration;

        Properties.Add($"Speed levels: +{SpeedLevels}");
        Properties.Add($"Size: x{SizeMultiplier:0.##}");
        Properties.Add($"Duration: {Duration}s");
    }

    public override bool Execute()
    {
        if (!Activate())
            return false;

        Plugin.Log.LogInfo("Mini Runner skill activated.");

        return true;
    }

    public override void Update()
    {
        if (!active)
            return;

        PlayerController.instance.EnergyCurrent = PlayerController.instance.EnergyStart;

        timer -= Time.deltaTime;

        if (timer <= 0f)
            Deactivate();
    }

    public override void Cancel()
    {
        if (active)
            Deactivate();
    }

    private bool Activate()
    {
        PlayerCollision collision = PlayerCollision.instance;

        if (active || collision == null)
            return false;

        active = true;
        timer = Duration;

        originalStandScale = collision.StandCollision.localScale;
        originalCrouchScale = collision.CrouchCollision.localScale;
        collision.StandCollision.localScale = originalStandScale * SizeMultiplier;
        collision.CrouchCollision.localScale = originalCrouchScale * SizeMultiplier;

        if (CameraPosition.instance != null)
        {
            originalCameraOffset = CameraPosition.instance.playerOffset;
            CameraPosition.instance.playerOffset = originalCameraOffset * SizeMultiplier;
        }

        if (CameraCrouchPosition.instance != null)
        {
            originalCrouchCameraPosition = CameraCrouchPosition.instance.Position;
            CameraCrouchPosition.instance.Position = originalCrouchCameraPosition * SizeMultiplier;
        }

        grantedSteamId = SemiFunc.PlayerGetSteamID(PlayerAvatar.instance);
        PunManager.instance.UpgradePlayerSprintSpeed(grantedSteamId, SpeedLevels);

        MiniRunnerRelay.Broadcast(SizeMultiplier);

        return true;
    }

    private void Deactivate()
    {
        active = false;

        PlayerCollision collision = PlayerCollision.instance;

        if (collision != null)
        {
            collision.StandCollision.localScale = originalStandScale;
            collision.CrouchCollision.localScale = originalCrouchScale;
        }

        if (CameraPosition.instance != null)
            CameraPosition.instance.playerOffset = originalCameraOffset;

        if (CameraCrouchPosition.instance != null)
            CameraCrouchPosition.instance.Position = originalCrouchCameraPosition;

        if (PunManager.instance != null && grantedSteamId != null)
            PunManager.instance.UpgradePlayerSprintSpeed(grantedSteamId, -SpeedLevels);
        else
            Plugin.Log.LogWarning("Mini Runner skill ended but the speed bonus could not be reverted.");

        grantedSteamId = null;

        MiniRunnerRelay.Broadcast(1f);

        Plugin.Log.LogInfo("Mini Runner skill ended.");
    }
}
