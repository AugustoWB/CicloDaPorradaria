using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private bool rotateToDirection = true;

    private Rigidbody2D rigidBody;
    private Vector2 moveDirection;
    private bool isInitialized;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        rigidBody.gravityScale = 0f;
        rigidBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    public void Setup(Vector2 direction)
    {
        Setup(direction, damage);
    }

    public void Setup(Vector2 direction, int damageAmount)
    {
        moveDirection = direction.normalized;
        damage = damageAmount;
        isInitialized = true;

        if (rotateToDirection && moveDirection != Vector2.zero)
        {
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        rigidBody.linearVelocity = moveDirection * speed;
        Destroy(gameObject, lifeTime); // Em hordas pesadas, trocar por Object Pooling depois
    }

    private void FixedUpdate()
    {
        if (!isInitialized)
            return;

        // Mantém a velocidade constante caso alguma colisão tente alterar
        rigidBody.linearVelocity = moveDirection * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isInitialized)
            return;

        if (collision.gameObject.layer == LayerMask.NameToLayer("cameraConfiner"))
            return;

        // Ignora outros inimigos
        if (collision.CompareTag("Enemy") || collision.GetComponentInParent<enemySM>() != null)
            return;

        if (collision.CompareTag("Player"))
        {
            PlayerHealth health = collision.GetComponentInParent<PlayerHealth>();
            if (health != null)
                health.TakeDamage(damage);
            else
                Debug.LogWarning($"{name}: o jogador atingido não tem PlayerHealth.", collision);

            Destroy(gameObject);
            return;
        }

        if (collision.isTrigger)
            return;

        Debug.Log($"{name}: atingiu o obstáculo sólido '{collision.name}'.", collision);
        Destroy(gameObject);
    }
}
