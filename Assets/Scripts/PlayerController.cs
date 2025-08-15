using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //Initialise variables
    private float speed = 5f; // Speed of the player
    private float jumpForce = 5f; // Force applied when the player jumps
    private float rotationSpeed = 2.5f; // Rotation speed of the player
    private float gravity = -9.81f; // Gravity applied to the player

    // Reference to the main camera and layer that the ray can hit
    private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;

    private CharacterController controller; // CharacterController component for movement
    private float verticalVelocity = 0f; // Vertical velocity for jumping and gravity


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();
        PlayerRotation();
    }

    // Handles player movement and jumping
    void PlayerMovement()
    {
        // Get input from the horizontal axis and vertical axis
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 move = transform.forward * moveVertical + transform.right * moveHorizontal;

        // Apply gravity and jumping
        if (controller.isGrounded)
        {
            verticalVelocity = -1f; // simulate pushing off ground, help avoid registering as floating
            if (Input.GetButtonDown("Jump"))
                verticalVelocity = jumpForce;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        move.y = verticalVelocity;

        // Move character
        controller.Move(move * speed * Time.deltaTime);
    }

    // Rotate the player to face the mouse cursor position
    void PlayerRotation()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition); // Cast a ray from the camera to the mouse position

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            Vector3 target = hit.point; // Get the point where the mouse hits the ground
            target.y = transform.position.y; // keep upright

            Vector3 direction = (target - transform.position).normalized; // Calculate the direction from the player to the target point

            if (direction.magnitude >= 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction); // Create a rotation that looks in the direction of the target point
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime); // Smoothly rotate from a to b with the specified speed
            }
        }
    }
}
