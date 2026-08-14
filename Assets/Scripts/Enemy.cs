using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [Header("Attack")]
    [SerializeField] private int damage = 20;
    [SerializeField] private float attackCooldown = 0.5f;

    private float nextAttackTime;
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    [Header("Experience")]
    [SerializeField] private Experience experiencePrefab;

    private int currentHealth;

    private Rigidbody2D rb;
    private Transform player;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("GAME OVER");
            GameManager.Instance.GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger сработал: " + other.name);

        if (other.CompareTag("Player"))
        {
            TryAttack(other);
        }
    }

    private void TryAttack(Collider2D other)
    {
        if (Time.time < nextAttackTime)
            return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TryAttack(other);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log($"HP врага: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (experiencePrefab != null)
        {
            Instantiate(
                experiencePrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}   