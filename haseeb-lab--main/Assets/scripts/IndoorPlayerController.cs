using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class IndoorPlayerController : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float runSpeed = 5.5f;
    public float gravity = -18f;
    public float turnSpeed = 12f;

    private CharacterController controller;
    private Animator animator;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0, vertical);
        direction = Vector3.ClampMagnitude(direction, 1f);

        bool isMoving = direction.magnitude > 0.1f;
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        float speed = isRunning ? runSpeed : walkSpeed;

        if (isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = direction * speed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);

        if (animator != null)
        {
            animator.SetFloat("Speed", isMoving ? (isRunning ? 1f : 0.5f) : 0f);
        }
    }
}