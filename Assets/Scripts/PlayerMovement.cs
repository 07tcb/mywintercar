using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;

    [Header("Jump Settings")]
    public float jumpHeight = 0.95f;
    public float timeToApex = 0.38f;
    public float fallGravityMultiplier = 1.0f;

    private CharacterController controller;
    private Vector3 velocity;
    private float gravity;
    private float jumpVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        gravity = (-2f * jumpHeight) / (timeToApex * timeToApex);
        jumpVelocity = (2f * jumpHeight) / timeToApex;
    }

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        bool isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        if (isGrounded && Input.GetButtonDown("Jump"))
            velocity.y = jumpVelocity;

        float g = (velocity.y > 0f) ? gravity : gravity * fallGravityMultiplier;
        velocity.y += g * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
