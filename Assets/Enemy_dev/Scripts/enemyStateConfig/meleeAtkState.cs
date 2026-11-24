using UnityEngine;

/// <summary>
/// Ataque melee: após o wind-up, dá um avanço rápido no eixo X
/// em direção ao player e aplica dano.
/// Depois volta a alignState (ou wanderState se player sumiu).
/// </summary>
public class meleeAtkState : BaseState
{
    private enemySM _enemy;
    private bool _damageApplied;

    private float _dashTimer;
    private Vector2 _dashDir;

    // Quanto tempo dura o avanço do ataque
    private const float DASH_DURATION = 0.25f;
    // Multiplicador de velocidade durante o avanço
    private const float DASH_SPEED_MULT = 1.8f;

    public meleeAtkState(enemySM stateMachine) : base("MeleeAttack", stateMachine)
    {
        _enemy = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        _damageApplied = false;

        // Segurança: se não pode atacar, volta pra fila
        if (!_enemy.CanAttack() || _enemy.player == null)
        {
            stateMachine.ChangeState(_enemy.alignState, StateLayer.Movement);
            return;
        }

        _enemy.FacePlayer();
        _enemy.nextAttackTime = Time.time + _enemy.attackCooldown;
        _enemy.PlayAttackAnimation();

        // Direção do avanço: somente no eixo X em direção ao player
        float xDir = _enemy.player.position.x > _enemy.transform.position.x ? 1f : -1f;
        _dashDir  = new Vector2(xDir, 0f);
        _dashTimer = DASH_DURATION;

        // Aplica dano imediatamente (hit box avança com o inimigo via OverlapCircle no Update)
        DealMeleeDamage();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemy.isDead) return;
        DealMeleeDamage();

        _dashTimer -= Time.deltaTime;

        // Fim do avanço → decide próximo estado
        if (_dashTimer <= 0f)
        {
            if (_enemy.player != null && _enemy.IsPlayerInDetectionRange())
                stateMachine.ChangeState(_enemy.alignState, StateLayer.Movement);
            else
                stateMachine.ChangeState(_enemy.wanderState, StateLayer.Movement);
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();

        if (_dashTimer > 0f)
            // Avanço rápido no X
            _enemy.rigidBody.linearVelocity = _dashDir * _enemy.moveSpeed * DASH_SPEED_MULT;
        else
            _enemy.StopMovement();
    }

    public override void Exit()
    {
        base.Exit();
        _enemy.StopMovement();
    }

    // ── Lógica de dano ────────────────────────────────────────────────────────

    private void DealMeleeDamage()
    {
        Transform point = _enemy.attackPoint != null ? _enemy.attackPoint : _enemy.transform;

        // Tenta com a playerLayer configurada primeiro
        Collider2D[] hits = _enemy.playerLayer.value != 0
            ? Physics2D.OverlapCircleAll(point.position, _enemy.attackRadius, _enemy.playerLayer)
            : new Collider2D[0];

        // Fallback: qualquer colisor com tag Player
        if (hits.Length == 0)
        {
            Collider2D[] all = Physics2D.OverlapCircleAll(point.position, _enemy.attackRadius);
            foreach (var c in all)
                if (c.CompareTag("Player")) { ApplyDamageToPlayer(c); return; }
            return;
        }

        foreach (var c in hits)
            if (c.CompareTag("Player")) { ApplyDamageToPlayer(c); return; }
    }

    private void ApplyDamageToPlayer(Collider2D playerCollider)
    {
        if (_damageApplied)
            return;

        PlayerHealth health = playerCollider.GetComponentInParent<PlayerHealth>();
        if (health == null)
            return;

        _damageApplied = true;
        health.TakeDamage(_enemy.meleeDamage);
    }
}
