
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

// todo add logs and comments

public class Entity : MonoBehaviour
{
    protected Animator animator;
    protected Rigidbody2D rb;
    protected Collider2D col;
    protected SpriteRenderer spriteRenderer;

    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 1;
    [SerializeField]private int currentHealth;
    [SerializeField] private Material damageMaterial;
    [SerializeField] private float damageFeedbackDuration = 0.1f;
    private Coroutine damageFeedbackCoroutine;


    [Header("Attack Details")]
    [SerializeField] protected float attackRadius;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask whatIsTarget;

    //public List<Collider2D> exampleList; // can have dynamic size


    [Header("Collision details")]
    [SerializeField] private float groundCheckDistance;
    protected bool isGrounded;
    [SerializeField] private LayerMask whatIsGround;

    //Facing direction details
    protected int facingDirection = 1; // 1 - right, -1 - left
    protected bool facingRight = true;
    protected bool canMove = true;



    protected virtual void Awake()
    {

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        currentHealth = maxHealth;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    protected virtual void Update()
    {
        HandleCollision();
        HandleMovement();
        HandleAnimation();
        HandleFlip();

    }

    public void DamageTargets()
    {
        Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsTarget);
        foreach (Collider2D enemy in enemyColliders)
        {
            Entity entityScript = enemy.GetComponent<Entity>();
            entityScript.TakeDamage();
            // ToDo: implement get Name in Entity class
            // Debug.Log("Damaged " + entityScript.GetEnemyName());
        }

    }

    public virtual void TakeDamage()
    {
        currentHealth = currentHealth - 1;
        PlayDamageFeedback();
        Debug.Log(gameObject.name + " took damage, current health: " + currentHealth);

        if (currentHealth <= 0)
            Die();
    }

      protected virtual void Die()
    {
        Debug.Log(gameObject.name + " died");
        animator.enabled = false;
        col.enabled = false;

        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);
        
        Destroy(gameObject, 3);

    }
    
    private void PlayDamageFeedback()
    {
        if (damageFeedbackCoroutine != null)
            StopCoroutine(damageFeedbackCoroutine);

        damageFeedbackCoroutine = StartCoroutine(DamageFeedbackCoroutine());
    }   

    private IEnumerator DamageFeedbackCoroutine()
    {
        Material originalMaterial = spriteRenderer.material;
        spriteRenderer.material = damageMaterial;
        yield return new WaitForSeconds(damageFeedbackDuration);
        spriteRenderer.material = originalMaterial;
        damageFeedbackCoroutine = null;
    }



    public virtual void EnableMovement(bool enable)
    {
        canMove = enable;
    }

    protected void HandleAnimation()
    {

        animator.SetFloat("xVelocity", rb.linearVelocity.x);
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
        animator.SetBool("isGrounded", isGrounded);
    }


    protected virtual void HandleMovement()
    {
        // To be overridden in derived classes
    }


    protected virtual void HandleAttack()
    {

        if (isGrounded)
        {
            animator.SetTrigger("attack");
        }
    }

    protected virtual void HandleCollision()
    {

        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);

    }

    protected virtual void HandleFlip()
    {
        if (rb.linearVelocity.x > 0 && !facingRight)
            Flip();
        else if (rb.linearVelocity.x < 0 && facingRight)
            Flip();
    }

    [ContextMenu("Flip")]
    protected void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
        facingDirection  =  facingDirection * -1;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));

        if(attackPoint != null)
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

}
