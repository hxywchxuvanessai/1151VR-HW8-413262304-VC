using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float jumpForce = 12f;

    private readonly ContactPoint2D[] contacts = new ContactPoint2D[16];
    private readonly RaycastHit2D[] wallHits = new RaycastHit2D[8];
    private Rigidbody2D rb;
    private Collider2D body;
    private SpriteRenderer sr;
    private Animator animator;
    private ContactFilter2D wallFilter;
    private float move;
    private bool jumpRequested;
    private bool canDoubleJump;
    private float wallPushUntil;
    private float wallPushDirection;
    private float hitUntil;
    private string airState = "Jump";

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        body = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        wallFilter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
        wallFilter.useTriggers = false;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        move = 0f;
        if (keyboard == null) return;
        if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed) move += 1f;
        if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed) move -= 1f;
        if (keyboard.spaceKey.wasPressedThisFrame) jumpRequested = true;
    }

    public void PlayHit()
    {
        hitUntil = Time.fixedTime + 1f;
        animator.Play("Base Layer.Hit", 0, 0f);
    }

    void FixedUpdate()
    {
        if (rb.position.y < -10f)
        {
            rb.position = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            jumpRequested = false;
            canDoubleJump = false;
            wallPushUntil = 0f;
            airState = "Jump";
            PlayHit();
        }

        bool grounded = IsStanding() && rb.linearVelocity.y <= 0.1f;
        if (grounded)
        {
            canDoubleJump = true;
            airState = "Jump";
            wallPushUntil = 0f;
        }

        Vector2 velocity = rb.linearVelocity;
        if (jumpRequested)
        {
            float wall = grounded ? 0f : FindWall();
            if (grounded || wall != 0f || canDoubleJump)
            {
                velocity.y = jumpForce / rb.mass;
                if (wall != 0f)
                {
                    wallPushDirection = -wall;
                    wallPushUntil = Time.fixedTime + 0.2f;
                    airState = "Wall Jump";
                }
                else if (!grounded)
                {
                    canDoubleJump = false;
                    airState = "Double Jump";
                }
                grounded = false;
            }
            jumpRequested = false;
        }

        float direction = Time.fixedTime < wallPushUntil ? wallPushDirection : move;
        velocity.x = direction * moveSpeed;
        rb.linearVelocity = velocity;
        if (direction != 0f) sr.flipX = direction < 0f;

        bool moving = move != 0f;
        animator.SetBool("isMoving", moving);
        animator.SetBool("IsGrounded", grounded);
        string state = grounded ? (moving ? "Run" : "Idle") : airState;
        if (Time.fixedTime < hitUntil) state = "Hit";
        string path = "Base Layer." + state;
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(path))
            animator.Play(path, 0, 0f);
    }

    private bool IsStanding()
    {
        int count = rb.GetContacts(contacts);
        for (int i = 0; i < count; i++)
            if (contacts[i].normal.y > 0.5f) return true;
        return false;
    }

    private float FindWall()
    {
        float first = move != 0f ? move : (sr.flipX ? -1f : 1f);
        if (HasWall(first)) return first;
        return HasWall(-first) ? -first : 0f;
    }

    private bool HasWall(float direction)
    {
        // 平台可從下方穿越，從角色側面偵測可蹬跳的邊緣。
        Bounds bounds = body.bounds;
        int count = Physics2D.Raycast(bounds.center, Vector2.right * direction,
            wallFilter, wallHits, bounds.extents.x + 0.06f);
        for (int i = 0; i < count; i++)
        {
            var hit = wallHits[i];
            if (hit.rigidbody != rb && hit.fraction > 0f && hit.normal.x * direction < -0.7f)
                return true;
        }
        return false;
    }
}
