using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float jumpForce = 12f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;

    private float move;
    private bool jumpRequested;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        move = 0f;

        // 向右移動
        if (Keyboard.current.rightArrowKey.isPressed ||
            Keyboard.current.dKey.isPressed)
        {
            move = 1f;
            sr.flipX = false;
        }

        // 向左移動
        if (Keyboard.current.leftArrowKey.isPressed ||
            Keyboard.current.aKey.isPressed)
        {
            move = -1f;
            sr.flipX = true;
        }

        // 空白鍵跳躍
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }

        // 更新動畫參數
        animator.SetBool("isMoving", move != 0f);
        animator.SetBool("IsGrounded", isGrounded);
    }

    void FixedUpdate()
    {
        // 左右移動
        rb.linearVelocity = new Vector2(
            move * moveSpeed,
            rb.linearVelocity.y
        );

        // 確認是否站在平台上
        isGrounded = rb.IsTouchingLayers()
            && IsStanding();

        // 跳躍
        if (jumpRequested && isGrounded)
        {
            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            isGrounded = false;
        }

        jumpRequested = false;

        // 掉落後回到起點
        if (rb.position.y < -10f)
        {
            rb.position = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            isGrounded = false;
        }
    }

    bool IsStanding()
    {
        ContactPoint2D[] contacts =
            new ContactPoint2D[16];

        int count = rb.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f)
            {
                return true;
            }
        }

        return false;
    }
}