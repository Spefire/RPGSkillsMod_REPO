using UnityEngine;

internal class MinimoysSkill : Skill
{
    private bool active;
    private float timer;

    private Vector3 originalStandScale;
    private Vector3 originalCrouchScale;
    private Vector3 originalCameraOffset;
    private float originalCrouchCameraPosition;

    private readonly float Duration = SkillConfig.Duration("Minimoys", 15f);
    private readonly float SpeedMultiplier = SkillConfig.Float("Minimoys", "SpeedMultiplier", 3f, 1f, 10f, "Movement speed multiplier while shrunk.");
    private readonly float SizeMultiplier = SkillConfig.Float("Minimoys", "SizeMultiplier", 1f / 3f, 0.1f, 1f, "Size multiplier while shrunk.");

    public MinimoysSkill()
    {
        Name = "Minimoys";
        Description = "Shrink down and run much faster.";
        Cooldown = SkillConfig.Cooldown("Minimoys", 60f);
        ActiveDuration = Duration;

        Properties.Add($"Speed: x{SpeedMultiplier}");
        Properties.Add($"Size: x{SizeMultiplier:0.##}");
        Properties.Add($"Duration: {Duration}s");
    }

    public override bool Execute()
    {
        if (!Activate())
            return false;

        Plugin.Log.LogInfo("Enchanter Minimoys skill activated.");

        return true;
    }

    public override void Update()
    {
        if (!active)
            return;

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

        MinimoysScaleRelay.Broadcast(SizeMultiplier);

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

        MinimoysScaleRelay.Broadcast(1f);

        Plugin.Log.LogInfo("Enchanter Minimoys skill ended.");
    }
}
