using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Configurações de Status")]
    public float health = 10f;
    public float moveSpeed = 6f;
    public float damageOnContact = 5f;

    private Transform playerTransform;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform != null)
        {
            FollowPlayer();
            ControlFlip();
        }
    }

    void FollowPlayer()
    {
        Vector2 direcao = (playerTransform.position - transform.position).normalized;
        rb.MovePosition(rb.position + direcao * moveSpeed * Time.deltaTime);
    }

    void ControlFlip()
    {
        spriteRenderer.flipX = playerTransform.position.x > transform.position.x;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TakeDamage(damageOnContact);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0) Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
