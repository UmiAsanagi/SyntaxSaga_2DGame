using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Movement speed
    public float moveSpeed = 5f;
    // Jump force
    public float jumpForce = 7f;

    // Components
    private Rigidbody2D rb;
    private Animator animator;

    // Ground check
    private bool isGrounded;
    private readonly HashSet<Collider2D> groundColliders = new HashSet<Collider2D>();

    void Start()
    {
        // Get Rigidbody2D and Animator from the GameObject
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public Transform carryPoint;   // assign in Inspector
    private GameObject carriedBlock;
    public Vector2 boxSize = new Vector2(1f, 1f); // width/height of detection zone
    public float pickupDistance = 1f;             // how far in front of player
    public LayerMask boxLayer;                    // assign "Block" layer in Inspector



    void Update()
    {
        // --- Movement ---
        float moveInput = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right arrows
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // Flip sprite depending on direction
        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        // --- Jump ---
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            animator.SetTrigger("jumpTrigger"); // fire jump animation
        }


        // --- Animator parameters ---
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(moveInput));
            animator.SetBool("isGrounded", isGrounded);
        }

        // --- Pickup / Drop ---
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (carriedBlock == null)
            {
                // Facing direction
                bool facingRight = transform.localScale.x > 0;
                Vector2 direction = facingRight ? Vector2.right : Vector2.left;

                // Detection zone origin: move the center of the box in front of the player.
                // Add half the box width so the detection zone begins at the player's front instead of its center.
                Vector2 origin = (Vector2)transform.position + direction * (pickupDistance + boxSize.x * 0.5f);

                // Check for box in front (use OverlapBoxAll so we can still detect the first block
                // even if multiple colliders are inside the area).
                Collider2D[] hits = Physics2D.OverlapBoxAll(origin, boxSize, 0f, boxLayer);
                Collider2D hit = null;
                foreach (Collider2D candidate in hits)
                {
                    if (candidate != null && candidate.CompareTag("Block"))
                    {
                        hit = candidate;
                        break;
                    }
                }

                if (hit != null)
                {
                    carriedBlock = hit.gameObject;
                    carriedBlock.transform.SetParent(carryPoint);
                    carriedBlock.transform.localPosition = Vector3.zero;
                    Rigidbody2D blockRb = carriedBlock.GetComponent<Rigidbody2D>();
                    if (blockRb != null) blockRb.isKinematic = true;

                    // Notify BlockPickup script
                    BlockPickup bp = carriedBlock.GetComponent<BlockPickup>();
                    if (bp != null) bp.OnPickedUp();

                }
                else
                {
                    Debug.Log("No block detected in front");
                }
            }
            else
            {
                // Drop
                if (carriedBlock != null)
                {
                    carriedBlock.transform.SetParent(null);
                    Rigidbody2D blockRb = carriedBlock.GetComponent<Rigidbody2D>();
                    if (blockRb != null) blockRb.isKinematic = false;

                    // Notify BlockPickup script
                    BlockPickup bp = carriedBlock.GetComponent<BlockPickup>();
                    if (bp != null) bp.OnDropped();

                    carriedBlock = null;
                }
                
            }
        }


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        groundColliders.Remove(collision.collider);
        isGrounded = groundColliders.Count > 0;
    }

    private void UpdateGroundContact(Collision2D collision)
    {
        bool isTouchingFloor = false;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                isTouchingFloor = true;
                break;
            }
        }

        if (isTouchingFloor)
            groundColliders.Add(collision.collider);
        else
            groundColliders.Remove(collision.collider);

        isGrounded = groundColliders.Count > 0;
    }

    void OnDrawGizmosSelected()
    {
        bool facingRight = transform.localScale.x > 0;
        Vector2 direction = facingRight ? Vector2.right : Vector2.left;
        Vector2 origin = (Vector2)transform.position + direction * pickupDistance;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(origin, boxSize);
    }


}
