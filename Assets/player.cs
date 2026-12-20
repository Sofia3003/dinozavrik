using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 10f;
    public Rigidbody2D rb;
    public float jump = 30f;

    [SerializeField] private Animator animator;
    [SerializeField] private GameOverMenu gameOverMenu;

    private int jumpsUsed;
    private bool isDead;
  

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (isDead)
            return;

        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && jumpsUsed < 2)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump);
            jumpsUsed++;
        }

        animator.SetBool("InAir", jumpsUsed > 0);
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        rb.linearVelocity = Vector2.zero;

        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        animator.Play("DinoDie", 0, 0f);

        gameOverMenu.Show();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        string objectTag = collision.gameObject.tag;

        if (objectTag == "Ground")
        {
            jumpsUsed = 0;
            return;
        }

        if (objectTag != "Cloud")
            return;

        bool hitSide = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;

            if (normal.y > 0.5f)
            {
                jumpsUsed = 0;
                return;
            }

            if (Mathf.Abs(normal.x) > 0.5f)
                hitSide = true;
        }

        if (hitSide)
            Die();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Obstacle")
            Die();
    }
}