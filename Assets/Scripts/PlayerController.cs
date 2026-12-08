using UnityEngine;

public class PlayerController : MonoBehaviour{
    private Rigidbody2D rd;
    private Animator animator;                  
    private SpriteRenderer spriteRenderer;
    public float moveSpeed = 7;
    public float jumpForce = 3;
    private bool isGrounded;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        
        animator = GetComponent<Animator>();                
        
        spriteRenderer = GetComponent<SpriteRenderer>();    
    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        rd.linearVelocity = new Vector2(move * moveSpeed, rd.linearVelocity.y);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rd.linearVelocity = new Vector2(rd.linearVelocity.x, jumpForce);
        }

        animator.SetFloat("Speed", Mathf.Abs(move));

        animator.SetBool("isGrounded", isGrounded);

        if (move < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (move > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            isGrounded = false;
        }
    }
}
