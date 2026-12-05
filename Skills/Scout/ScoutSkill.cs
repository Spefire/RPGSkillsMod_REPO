using UnityEngine;

internal class ScoutSkill : Skill
{
    private bool active;
    private float timer;

    private Vector3 originalStandScale;
    private Vector3 originalCrouchScale;
    private Vector3 originalCameraOffset;
    private float originalCrouchCameraPosition;

    private readonly float Duration = SkillConfig.Duration("Scout", 15f);
    private readonly float SpeedMultiplier = SkillConfig.Float("Scout", "SpeedMultiplier", 2f, 1f, 10f, "Movement speed multiplier while shrunk.");
    private readonly float SizeMultiplier = SkillConfig.Float("Scout", "SizeMultiplier", 0.2f, 0.1f, 1f, "Size multiplier while shrunk.");

    public ScoutSkill()
    {
        Name = "Mini Runner";
        Description = "Infinite stamina, shrink and run faster.";
        Cooldown = SkillConfig.Cooldown("Scout", 60f);
        ActiveDuration = Duration;

        Properties.Add($"Speed: x{SpeedMultiplier}");
        Properties.Add($"Size: x{SizeMultiplier:0.##}");
        Properties.Add($"Duration: {Duration}s");
    }

    public override bool Execute()
    {
        if (!Activate())
            return false;

        Plugin.Log.LogInfo("Scout skill activated.");

        return true;
    }

    public override void Update()
    {
        if (!active)
            return;

        PlayerController.instance.EnergyCurrent = PlayerController.instance.EnergyStart;
        PlayerController.instance.OverrideSpeed(SpeedMultiplier);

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

        ScoutScaleRelay.Broadcast(SizeMultiplier);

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

        ScoutScaleRelay.Broadcast(1f);

        Plugin.Log.LogInfo("Scout skill ended.");
    }
}
