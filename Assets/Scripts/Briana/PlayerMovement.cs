using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
// Mueve al jugador y reduce su collider al deslizarse por túneles. Responsable: Briana Chang.
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpSpeed = 7f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;

    private static readonly int Jump = Animator.StringToHash("isJumping");
    private static readonly int Moving = Animator.StringToHash("isMoving");

    private static readonly int Sliding = Animator.StringToHash("isSliding");
    private static readonly int FacingBack = Animator.StringToHash("isFacingBack");

    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private Animator animator;
    private float moveInput;
    private bool jumpPressed;
    private bool downHeld;
    private bool crouched;
    private BoxCollider2D hitbox;
    private Vector2 standingSize;
    private Vector2 standingOffset;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
        standingSize = hitbox.size;
        standingOffset = hitbox.offset;
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        jumpPressed |= Input.GetButtonDown("Jump") ||
            Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

        if (moveInput != 0f)
            sprite.flipX = moveInput < 0f;

        animator.SetBool(Moving, moveInput != 0f && Mathf.Abs(body.linearVelocity.x) > 0.05f);
        bool grounded = IsGrounded();
        animator.SetBool(Jump, !grounded);
        downHeld = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool groundedPose = grounded && crouched;
        animator.SetBool(FacingBack, groundedPose && moveInput == 0f);
        animator.SetBool(Sliding, groundedPose && moveInput != 0f &&
            Mathf.Abs(body.linearVelocity.x) > 0.05f);
    }

    private void FixedUpdate()
    {
        UpdateCollider();
        float verticalSpeed = body.linearVelocity.y;
        if (jumpPressed && !crouched && IsGrounded())
        {
            verticalSpeed = jumpSpeed;
            if (audioSource && jumpSound)
                audioSource.PlayOneShot(jumpSound);
        }

        jumpPressed = false;
        body.linearVelocity = new Vector2(moveInput * speed, verticalSpeed);
    }

    private void UpdateCollider()
    {
        bool wantsCrouch = downHeld;
        if (crouched && !wantsCrouch)
        {
            float extraHeight = standingSize.y - hitbox.size.y;
            Vector2 clearanceCenter = body.position + standingOffset + Vector2.up * (hitbox.size.y / 2f);
            wantsCrouch = Physics2D.OverlapBox(clearanceCenter,
                new Vector2(standingSize.x - 0.04f, extraHeight), 0f, groundLayer);
        }

        if (wantsCrouch == crouched)
            return;

        crouched = wantsCrouch;
        hitbox.size = new Vector2(standingSize.x, crouched ? standingSize.y * 0.48f : standingSize.y);
        hitbox.offset = standingOffset - Vector2.up * ((standingSize.y - hitbox.size.y) / 2f);
    }

    private bool IsGrounded()
    {
        return body.linearVelocity.y <= 0.05f && groundCheck &&
            Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    }
}
