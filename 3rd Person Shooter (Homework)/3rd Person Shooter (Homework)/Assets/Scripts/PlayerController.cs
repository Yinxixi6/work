using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float playerSpeed = 2.0f;
    [SerializeField]
    private float jumpHeight = 1.0f;
    [SerializeField]
    private float gravityValue = -9.81f;
    [SerializeField]
    private float rotationSpeed = 0.8f;
    [SerializeField]
    private GameObject bulletPrefab;
    [SerializeField]
    private Transform bulletParent;
    [SerializeField]
    private float bulletHitMissDistance = 25f;

    private CharacterController controller;
    private PlayerInput playerInput;
    private Vector3 playerVelocity;
    private bool groundedPlayer;
    private Transform cameraTransform;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction shootAction;
    private InputAction aimAction; // Added aim action

    private Animator anim;
    private float animX;
    private float animY;

    public LineRenderer gunLaser;
    private bool isAiming; // Track aiming state

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        cameraTransform = Camera.main.transform;
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
        shootAction = playerInput.actions["Shoot"];
        aimAction = playerInput.actions["Aim"]; // Initialize aim action
        anim = GetComponent<Animator>();

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Configure the LineRenderer settings
        gunLaser.startWidth = 0.01f;
        gunLaser.endWidth = 0.01f;
        gunLaser.material = new Material(Shader.Find("Sprites/Default"));
        gunLaser.startColor = Color.red;
        gunLaser.endColor = Color.red;

        gunLaser.positionCount = 2; // We need two points for the line
        gunLaser.enabled = false; // Disable laser initially
    }

    private void OnEnable()
    {
        shootAction.performed += _ => ShootGun();
        aimAction.performed += _ => SetAiming(true);
        aimAction.canceled += _ => SetAiming(false);
    }

    private void OnDisable()
    {
        shootAction.performed -= _ => ShootGun();
        aimAction.performed -= _ => SetAiming(true);
        aimAction.canceled -= _ => SetAiming(false);
    }

    private void UpdateLaser()
    {
        if (!isAiming) // Only update laser if aiming
        {
            gunLaser.enabled = false; // Disable laser if not aiming
            return;
        }

        gunLaser.enabled = true; // Enable laser when aiming
        RaycastHit hit;
        Vector3 rayDirection = cameraTransform.forward;

        // Use the position of the LineRenderer as the start position for the laser
        Vector3 laserStartPosition = gunLaser.transform.position;

        // Perform the raycast
        if (Physics.Raycast(laserStartPosition, rayDirection, out hit, Mathf.Infinity))
        {
            // Update the LineRenderer to the hit point
            gunLaser.SetPosition(0, laserStartPosition); // Start from the LineRenderer's position
            gunLaser.SetPosition(1, hit.point); // End at the hit point
        }
        else
        {
            // Update the LineRenderer to a distance point (e.g., 25 units ahead)
            Vector3 farthestPoint = laserStartPosition + rayDirection * bulletHitMissDistance;
            gunLaser.SetPosition(0, laserStartPosition);
            gunLaser.SetPosition(1, farthestPoint);
        }
    }


    private void ShootGun()
    {
        RaycastHit hit;
        Vector3 rayDirection = cameraTransform.forward;

        if (Physics.Raycast(cameraTransform.position, rayDirection, out hit, Mathf.Infinity))
        {
            // Log what happens when the gun "hits"
            Debug.Log("Shot hit: " + hit.point);

            // Check if the hit object has the AIController component
            AIController enemy = hit.collider.GetComponent<AIController>();
            if (enemy != null)
            {
                enemy.Die(); // Call the Die method on the enemy
            }
        }
        else
        {
            Debug.Log("Shot missed, firing into empty space.");
        }
    }

    // Call this method to set aiming state
    public void SetAiming(bool aiming)
    {
        isAiming = aiming;
    }

    void Update()
    {
        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }

        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 move = new Vector3(input.x, 0, input.y);

        // Calculate direction based on camera direction but keep Y at 0
        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0; // Ignore vertical component
        cameraForward.Normalize(); // Normalize to maintain direction

        Vector3 cameraRight = cameraTransform.right;
        cameraRight.y = 0; // Ignore vertical component
        cameraRight.Normalize(); // Normalize to maintain direction

        // Combine input with camera direction
        move = (move.x * cameraRight + move.z * cameraForward).normalized;

        // Move the player
        controller.Move(move * Time.deltaTime * playerSpeed);

        // Use input values for animation parameters
        float forwardInput = input.y; // Forward/backward input
        float strafeInput = input.x; // Sideways input

        // Smoothing parameters
        float smoothTime = 0.1f;
        animX = Mathf.Lerp(animX, strafeInput, smoothTime);
        animY = Mathf.Lerp(animY, forwardInput, smoothTime);

        // Update animator parameters
        anim.SetFloat("X", animX);
        anim.SetFloat("Y", animY);

        // Manage aiming animation state
        anim.SetBool("Aiming", isAiming);

        // Rotate the player to face the camera direction if moving and not aiming
        if (move.magnitude > 0 && !isAiming) // Check if moving and not aiming
        {
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Rotate the player to face the camera direction if aiming
        if (isAiming)
        {
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        UpdateLaser(); // Call UpdateLaser to continuously update the line
    }
}
