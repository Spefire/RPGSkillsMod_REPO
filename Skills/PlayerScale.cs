using UnityEngine;

internal class PlayerScale
{
    private Vector3 originalStandScale;
    private Vector3 originalCrouchScale;
    private Vector3 originalCameraOffset;
    private float originalCrouchCameraPosition;

    public bool Apply(float multiplier)
    {
        PlayerCollision collision = PlayerCollision.instance;

        if (collision == null)
            return false;

        originalStandScale = collision.StandCollision.localScale;
        originalCrouchScale = collision.CrouchCollision.localScale;
        collision.StandCollision.localScale = originalStandScale * multiplier;
        collision.CrouchCollision.localScale = originalCrouchScale * multiplier;

        if (CameraPosition.instance != null)
        {
            originalCameraOffset = CameraPosition.instance.playerOffset;
            CameraPosition.instance.playerOffset = originalCameraOffset * multiplier;
        }

        if (CameraCrouchPosition.instance != null)
        {
            originalCrouchCameraPosition = CameraCrouchPosition.instance.Position;
            CameraCrouchPosition.instance.Position = originalCrouchCameraPosition * multiplier;
        }

        PlayerScaleRelay.Broadcast(multiplier);

        return true;
    }

    public void Restore()
    {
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

        PlayerScaleRelay.Broadcast(1f);
    }
}
