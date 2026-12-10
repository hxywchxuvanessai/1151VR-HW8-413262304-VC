using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public float offsetY = 1.5f;
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition = new Vector3(
            0f,
            player.position.y + offsetY,
            -10f
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}