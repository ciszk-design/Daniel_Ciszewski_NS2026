using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public bool useArrows = false;

    // Ruch gracza
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    // Ruch w powietrzu
    public float airSwingForce = 25f; 
    public float maxAirSpeed = 5f;

    // Sprawdzanie kolizji ze ścianami przy grabie
    public Transform wallCheckLeft;
    public Transform wallCheckRight;
    public float wallCheckRadius = 0.2f;
    public float maxWallGrabTime = 4f; 

    // Sprawdzanie kolizji z ziemią
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    // Komponenty
    private Rigidbody2D rb;
    private float moveInput;
    public bool isGrounded;
    private bool isAnchored;
    private SpriteRenderer spriteRenderer;
    private bool isTouchingWall;
    private bool isWallGrabbing;
    private float wallGrabTimer;
    public bool isPullingRope = false;
    private Animator animator;

    // Wygląd
    public Sprite normalSprite;
    public Sprite anchoredSprite;
    public Sprite wallGrabSprite;
    


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        wallGrabTimer = maxWallGrabTime;
    }

    // Update is called once per frame
    void Update()
    {
        //sprawdza czy player stoi na ziemi
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);


        if (isGrounded) // resetuje timer gdy stoi na ziemi
        {
            wallGrabTimer = maxWallGrabTime;
        }

        bool hitLeft = wallCheckLeft != null && Physics2D.OverlapCircle(wallCheckLeft.position, wallCheckRadius, groundLayer);
        bool hitRight = wallCheckRight != null && Physics2D.OverlapCircle(wallCheckRight.position, wallCheckRadius, groundLayer);
        isTouchingWall = hitLeft || hitRight;

        moveInput = 0f;
        // Zmienne do obsługi przycisków skoku
        bool holdDown = false;
        bool holdGrab = false;
        bool jumpPressed = false;
        bool jumpHeld = false;

        if (!useArrows) //sterowanie 1gracz
        {
            if (Input.GetKey(KeyCode.A)) moveInput = -1f;

            if (Input.GetKey(KeyCode.D)) moveInput = 1f;
            holdDown = Input.GetKey(KeyCode.S);
            holdGrab = Input.GetKey(KeyCode.E);
            jumpPressed = Input.GetKeyDown(KeyCode.W);
            jumpHeld = Input.GetKey(KeyCode.W);

            

        }

        else //stewrowanie 2gracz
        {
            if (Input.GetKey(KeyCode.LeftArrow)) moveInput = -1f;
            if (Input.GetKey(KeyCode.RightArrow)) moveInput = 1f;

            holdDown = Input.GetKey(KeyCode.DownArrow);
            holdGrab = Input.GetKey(KeyCode.RightControl);
            jumpPressed = Input.GetKeyDown(KeyCode.UpArrow);
            jumpHeld = Input.GetKey(KeyCode.UpArrow);
        }




        //animacje (oby nic nie zjebały)

        if (moveInput != 0)
        {
            animator.SetBool("isWalking", true);

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = (moveInput < 0);
            }
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

        if (holdGrab && isTouchingWall && !isGrounded && wallGrabTimer > 0f)  // Jeśli gracz trzyma przycisk, dotyka ściany, nie jest na ziemi i timer grabu jest większy od 0,  złap się ściany
        {

            wallGrabTimer -= Time.deltaTime;

            if (!isWallGrabbing)
            {
                isWallGrabbing = true;
                rb.velocity = Vector2.zero;
                rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
                isAnchored = false;
                if (wallGrabSprite != null) spriteRenderer.sprite = wallGrabSprite;

            }


        }
        else

            if (isWallGrabbing)
            {
                isWallGrabbing = false;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                if (normalSprite != null) spriteRenderer.sprite = normalSprite;
            }
    


        if (holdDown && isGrounded)
        {
            if (!isAnchored)  // Jeśli gracz trzyma przycisk w dół i jest na ziemi, zakotwicz ruch
            {
                isAnchored = true;
                rb.velocity = Vector2.zero;
                rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
                
                if (anchoredSprite != null)
                {
                    spriteRenderer.sprite = anchoredSprite; // Zmień sprite na kotwiczke
                }
            }
        }
        else
        {
            if (isAnchored) // Jeśli gracz nie trzyma przycisku w dół i jest zakotwiczony, odblokuj ruch
            {
                isAnchored = false;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;

                if (normalSprite != null)
                {
                    spriteRenderer.sprite = normalSprite; // Zmień sprite na zwykly
                }
            }
        }

        if (jumpPressed && isGrounded && !isAnchored && !isPullingRope)  // Jeśli gracz naciśnie przycisk skoku, jest na ziemi i nie jest zakotwiczony, wykonaj skok
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        if (rb.velocity.y < 0) //   Jeśli gracz spada, zastosuj większą siłę grawitacji
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.velocity.y > 0 && !jumpHeld) // Jeśli gracz wznosi się i nie trzyma przycisku skoku, zastosuj mniejszą siłę grawitacji
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

    }
    void FixedUpdate()
    {
        if (isAnchored || isWallGrabbing || isPullingRope) return; // Jeśli gracz jest zakotwiczony lub zaczepiony za ścianę, nie wykonuj ruchu

        if (isGrounded) //  Jeśli gracz jest na ziemi, zastosuj normalny ruch
        {
            rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        }
        else // Jeśli gracz jest w powietrzu, zastosuj ruch w powietrzu
        {
            if (moveInput != 0) 
            {
                rb.AddForce(new Vector2(moveInput * airSwingForce, 0f));


                if (Mathf.Abs(rb.velocity.x) > maxAirSpeed) // Jeśli prędkość gracza w powietrzu przekracza maksymalną prędkość, ogranicz ją
                {
                    rb.velocity = new Vector2(Mathf.Sign(rb.velocity.x) * maxAirSpeed, rb.velocity.y);
                }
            }

        }
    }
    // Kółko pokazujące obszar sprawdzania kolizji z ziemią
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        if (wallCheckLeft != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(wallCheckLeft.position, wallCheckRadius);
        }
        if (wallCheckRight != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(wallCheckRight.position, wallCheckRadius);
        }
    }
}
