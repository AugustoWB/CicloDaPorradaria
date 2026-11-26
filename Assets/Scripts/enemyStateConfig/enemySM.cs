using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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
    public Transform shadowObj;

    [Header("IA")]
    public float detectionRange = 10f;
    [Tooltip("Raio máximo (em unidades) que o inimigo pode andar do ponto de spawn enquanto vaga. 0 = sem limite.")]
    public float wanderRadius = 3f;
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

    // ── Estados ────────────────────────────────────────────────────────────────
    [System.NonSerialized] public wanderState   wanderState;    // vaga pros lados ao spawnar
    [System.NonSerialized] public alignState    alignState;     // se alinha no eixo Y com o player
    [System.NonSerialized] public windUpState   windUpState;    // para e telegraphs o ataque (1-2s)
    [System.NonSerialized] public meleeAtkState meleeAtkState;  // avanço e dano no X
    [System.NonSerialized] public rangedAtkState rangedAtkState;// dispara projétil (imóvel)
    [System.NonSerialized] public fleeState     fleeState;      // ranged foge ao tomar dano
    [System.NonSerialized] public deathState    deathState;     // morte

    [System.NonSerialized] public Transform player;
    [System.NonSerialized] public Vector2 spawnPosition;   // ponto de origem do wander
    [System.NonSerialized] public Vector2 personalOffset;
    [System.NonSerialized] public float nextAttackTime;
    [System.NonSerialized] public bool facingRight = true;
    [System.NonSerialized] public bool isDead;

    // O inimigo usa Rigidbody2D — física deve rodar no FixedUpdate.
    // Sobrescreve o LateUpdate da base e redireciona UpdatePhysics para cá.
    private void FixedUpdate()
    {
        if (isDead) return;
        // Chama manualmente a atualização de física dos estados ativos
        // (a StateMachine base usa LateUpdate, que é correto para o player com física manual)
        base.FixedUpdatePhysics();
    }

    // Suprime o LateUpdate da base para o inimigo (evita rodar UpdatePhysics duas vezes)
    protected override void LateUpdate() { }

    private void Awake()
    {
        if (rigidBody == null)
            rigidBody = GetComponent<Rigidbody2D>();

        rigidBody.gravityScale = 0f;
        rigidBody.freezeRotation = true;
        rigidBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Zero friction: impede que o inimigo "grude" nas paredes ao ser empurrado contra elas.
        // Sem isso, o atrito padrão (0.4) faz o rb resistir à velocidade lateral quando em contato,
        // causando o efeito de "preso na colisão".
        PhysicsMaterial2D noFriction = new PhysicsMaterial2D("Enemy_NoFriction");
        noFriction.friction   = 0f;
        noFriction.bounciness = 0f;
        rigidBody.sharedMaterial = noFriction;

        // Constraints extras: bloqueia movimento em Z (redundante mas seguro em 2D)
        rigidBody.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        if (attackPoint == null)
            attackPoint = transform;

        if (shadowObj == null) // aqui ele vai encontrar o objeto da sombra no enemy ( pra usar no combate )
        {
            Transform foundShadow = transform.Find("shadow-placeholder");
            shadowObj = foundShadow != null ? foundShadow : transform;
        }

        if (firePoint == null)
            firePoint = transform;

        personalOffset = Random.insideUnitCircle * offsetRadius;
        spawnPosition  = transform.position;   // guarda ponto de spawn para o wander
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

        wanderState    = new wanderState(this);
        alignState     = new alignState(this);
        windUpState    = new windUpState(this);
        meleeAtkState  = new meleeAtkState(this);
        rangedAtkState = new rangedAtkState(this);
        fleeState      = new fleeState(this);
        deathState     = new deathState(this);

        FindPlayer();
    }

    protected override BaseState GetInitialState()
    {
        return wanderState; // começa vagando ao spawnar
    }

    public void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
        {
            playerSM playerStateMachine = FindAnyObjectByType<playerSM>();
            if (playerStateMachine != null)
                playerObject = playerStateMachine.gameObject;
        }

        player = playerObject != null ? playerObject.transform : null;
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
        {
            rigidBody.linearVelocity = Vector2.zero;
            // Zera forças acumuladas de contato (evita que o rb fique "vibrando" contra paredes)
            rigidBody.totalForce   = Vector2.zero;
            rigidBody.totalTorque  = 0f;
        }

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
        Debug.Log($"[Dano] {name} recebeu {damageAmount} de dano. Vida restante: {Mathf.Max(0f, health)}");

        if (health <= 0f)
        {
            Debug.Log($"[Dano] {name} morreu.");
            ChangeState(deathState, StateLayer.Movement);
            return;
        }

        // Ranged: foge imediatamente ao tomar dano (não pode atacar e fugir ao mesmo tempo)
        if (enemyType == EnemyType.Ranged)
            ChangeState(fleeState, StateLayer.Movement);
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
