using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class enemySM : StateMachine
{
    public enum EnemyType
    {
        Melee,
        Ranged
    }

    //área de declaração de variáveis e componentes ________________________

    [Header("Base")]
    public Rigidbody2D rigidBody;
    public Animator anim;
    public float health = 100f;
    public float moveSpeed = 3f;
    public EnemyType enemyType = EnemyType.Melee;

    [Header("IA")]
    public float detectionRange = 10f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1.5f;

    [Header("Melee")]
    public int meleeDamage = 15;
    public float attackRadius = 1.2f;
    public Transform attackPoint;
    public LayerMask playerLayer;

    [Header("Ranged")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public int projectileDamage = 10;
    public float preferredDistance = 5f;
    public float distanceBuffer = 0.4f;

    [Header("Controle de Multidão")]
    public float offsetRadius = 1.2f;
    public float separationRadius = 1.5f;
    public float separationStrength = 2.5f;
    [Range(0f, 1f)] public float offsetInfluence = 0.85f;
    public LayerMask enemyLayer;

    //fim da área de declaração de variáveis e componentes ________________________

    [System.NonSerialized] public searchState searchState;
    [System.NonSerialized] public pursueState pursueState;
    [System.NonSerialized] public meleeAtkState meleeAtkState;
    [System.NonSerialized] public rangedAtkState rangedAtkState;
    [System.NonSerialized] public deathState deathState;

    [System.NonSerialized] public Transform player;
    [System.NonSerialized] public Vector2 personalOffset;
    [System.NonSerialized] public float nextAttackTime;
    [System.NonSerialized] public bool facingRight = true;
    [System.NonSerialized] public bool isDead;

    private void Awake()
    {
        if (rigidBody == null)
            rigidBody = GetComponent<Rigidbody2D>();

        rigidBody.gravityScale = 0f;
        rigidBody.freezeRotation = true;

        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        if (attackPoint == null)
            attackPoint = transform;

        if (firePoint == null)
            firePoint = transform;

        personalOffset = Random.insideUnitCircle * offsetRadius;
        facingRight = true;
        isDead = false;

        if (enemyType == EnemyType.Melee && attackRange < attackRadius)
            attackRange = attackRadius;

        if (enemyType == EnemyType.Ranged)
        {
            if (attackRange < preferredDistance)
                attackRange = preferredDistance + 3f;

            if (detectionRange < attackRange)
                detectionRange = attackRange + 2f;
        }

        searchState = new searchState(this);
        pursueState = new pursueState(this);
        meleeAtkState = new meleeAtkState(this);
        rangedAtkState = new rangedAtkState(this);
        deathState = new deathState(this);

        FindPlayer();
    }

    protected override BaseState GetInitialState()
    {
        return searchState;
    }

    public void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;
    }

    public float GetDistanceToPlayer()
    {
        if (player == null)
            return float.MaxValue;

        return Vector2.Distance(transform.position, player.position);
    }

    public bool IsPlayerInDetectionRange()
    {
        return GetDistanceToPlayer() <= detectionRange;
    }

    public bool IsPlayerInAttackRange()
    {
        return GetDistanceToPlayer() <= attackRange;
    }

    public bool CanAttack()
    {
        return Time.time >= nextAttackTime && !isDead;
    }

    public void FacePlayer()
    {
        if (player == null)
            return;

        float directionToPlayer = player.position.x - transform.position.x;
        if ((directionToPlayer > 0 && !facingRight) || (directionToPlayer < 0 && facingRight))
            Flip();
    }

    public void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void MoveTowardsPlayer()
    {
        if (player == null || isDead)
            return;

        Vector2 targetPosition = (Vector2)player.position + personalOffset * offsetInfluence;
        Vector2 toTarget = targetPosition - rigidBody.position;

        Vector2 direction = toTarget.sqrMagnitude > 0.0001f
            ? toTarget.normalized
            : Vector2.zero;

        Vector2 separation = GetSeparationForce();
        Vector2 finalDirection = direction + separation;

        if (finalDirection.sqrMagnitude > 0.0001f)
            finalDirection.Normalize();
        else
            finalDirection = direction;

        rigidBody.linearVelocity = finalDirection * moveSpeed;
        SetMovingAnimation(true);
    }

    public void MoveAwayFromPlayer()
    {
        if (player == null || isDead)
            return;

        Vector2 direction = (rigidBody.position - (Vector2)player.position).normalized;
        Vector2 separation = GetSeparationForce();
        Vector2 finalDirection = (direction + separation).normalized;

        rigidBody.linearVelocity = finalDirection * moveSpeed;
        SetMovingAnimation(true);
    }

    public void StopMovement()
    {
        if (rigidBody != null)
            rigidBody.linearVelocity = Vector2.zero;

        SetMovingAnimation(false);
    }

    public Vector2 GetSeparationForce()
    {
        Collider2D[] hits = enemyLayer.value != 0
            ? Physics2D.OverlapCircleAll(rigidBody.position, separationRadius, enemyLayer)
            : Physics2D.OverlapCircleAll(rigidBody.position, separationRadius);

        Vector2 separation = Vector2.zero;
        int neighborCount = 0;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].attachedRigidbody == rigidBody)
                continue;

            if (hits[i].GetComponentInParent<enemySM>() == null)
                continue;

            Vector2 away = rigidBody.position - (Vector2)hits[i].transform.position;
            float distance = away.magnitude;

            if (distance < 0.001f)
            {
                away = Random.insideUnitCircle;
                distance = 0.001f;
            }

            float strength = 1f - Mathf.Clamp01(distance / separationRadius);
            separation += away.normalized * strength;
            neighborCount++;
        }

        if (neighborCount == 0)
            return Vector2.zero;

        return (separation / neighborCount) * separationStrength;
    }

    public void SetMovingAnimation(bool isMoving)
    {
        if (anim != null)
            anim.SetBool("IsMoving", isMoving);
    }

    public void PlayAttackAnimation()
    {
        if (anim != null)
            anim.SetTrigger("Attack");
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead)
            return;

        health -= damageAmount;

        if (health <= 0f)
            ChangeState(deathState, StateLayer.Movement);
    }

    public BaseState GetAttackState()
    {
        return enemyType == EnemyType.Ranged ? rangedAtkState : meleeAtkState;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, separationRadius);

        if (enemyType == EnemyType.Ranged)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, preferredDistance);
        }

        if (enemyType == EnemyType.Melee)
        {
            Transform point = attackPoint != null ? attackPoint : transform;
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(point.position, attackRadius);
        }
    }
}
