using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    private Rigidbody rb;
    private Vector2 movementInput;
    private bool canJump = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // 处理输入（由Input System调用）
    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    // 处理跳跃（由Input System调用）
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && canJump)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        // 水平移动
        Vector3 moveDirection = new Vector3(movementInput.x, 0, movementInput.y) * movementSpeed;
        rb.AddForce(moveDirection, ForceMode.Acceleration);

        // 自动向前移动
        rb.AddForce(Vector3.forward * movementSpeed, ForceMode.Acceleration);
    }

    private void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        canJump = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            canJump = true;
        }
    }
}