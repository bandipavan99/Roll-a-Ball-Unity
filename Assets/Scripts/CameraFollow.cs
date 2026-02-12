using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;       // Assign the Player sphere here
    public Vector3 offset = new Vector3(0, 5, -10); // Camera offset from player
    public float smoothSpeed = 5f; // How smooth the camera follows

    void LateUpdate()
    {
        if (player != null)
        {
            // Calculate desired camera position
            Vector3 desiredPosition = player.position + offset;

            // Smoothly move camera towards desired position
            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            // Look at the player if you want (optional)
            transform.LookAt(player);
        }
    }
}
