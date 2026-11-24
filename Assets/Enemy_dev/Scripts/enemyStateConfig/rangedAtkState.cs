using UnityEngine;

/// <summary>
/// Ataque ranged: após o wind-up, o inimigo fica COMPLETAMENTE PARADO,
/// atira o projétil no eixo X em direção ao player e só então retoma o movimento.
/// Não pode fugir e atacar ao mesmo tempo.
/// Se tomar dano durante qualquer estado, TakeDamage() em enemySM aciona fleeState.
/// </summary>
public class rangedAtkState : BaseState
{
    private enemySM _enemy;

    private bool _shotFired;

    public rangedAtkState(enemySM stateMachine) : base("RangedAttack", stateMachine)
    {
        _enemy = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();

        _shotFired = false;
        _enemy.StopMovement(); // imóvel durante o ataque
        _enemy.FacePlayer();

        // Segurança
        if (!_enemy.CanAttack() || _enemy.player == null || _enemy.projectilePrefab == null)
        {
            stateMachine.ChangeState(_enemy.alignState, StateLayer.Movement);
            return;
        }

        _enemy.nextAttackTime = Time.time + _enemy.attackCooldown;
        _enemy.PlayAttackAnimation();
        ShootProjectile();
        _shotFired = true;
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemy.isDead) return;
        if (!_shotFired)   return;

        // Após disparar, retoma ciclo: alinha de novo (ou vaga se player sumiu)
        if (_enemy.player != null && _enemy.IsPlayerInDetectionRange())
            stateMachine.ChangeState(_enemy.alignState, StateLayer.Movement);
        else
            stateMachine.ChangeState(_enemy.wanderState, StateLayer.Movement);
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        // Totalmente parado enquanto atira
        _enemy.StopMovement();
    }

    // ── Disparo ───────────────────────────────────────────────────────────────

    private void ShootProjectile()
    {
        Transform origin = _enemy.firePoint != null ? _enemy.firePoint : _enemy.transform;

        // Projétil vai somente no eixo X em direção ao player
        float xDir    = _enemy.player.position.x > origin.position.x ? 1f : -1f;
        Vector2 dir   = new Vector2(xDir, 0f);

        GameObject proj = Object.Instantiate(_enemy.projectilePrefab, origin.position, Quaternion.identity);
        EnemyProjectile projectile = proj.GetComponent<EnemyProjectile>();

        if (projectile != null)
        {
            projectile.Setup(dir, _enemy.projectileDamage);
            return;
        }

        Debug.LogWarning($"{_enemy.name}: prefab do projétil não tem componente EnemyProjectile.");
        Object.Destroy(proj);
    }
}
