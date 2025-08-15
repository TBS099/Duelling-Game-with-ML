using TMPro;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    //Initialise variables
    public GameObject player;
    private Vector3 offset = new Vector3(0, 3, -4);
    private float smoothSpeed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void LateUpdate()
    {
        // Get the player's transform
        Transform playerTransform = player.transform;

        // Rotate the offset based on the player's Y rotation
        Vector3 rotatedOffset = Quaternion.Euler(0, playerTransform.eulerAngles.y, 0) * offset;

        // Calculate target position behind player
        Vector3 targetPosition = playerTransform.position + rotatedOffset;

        // Smooth follow
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

        // Look at the player’s upper body
        transform.LookAt(playerTransform.position + Vector3.up * 1.5f);
    }
}
