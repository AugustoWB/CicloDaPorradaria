using UnityEngine;

public class rangedAtkState : BaseState
{
    private enemySM _enemySM;

    public rangedAtkState(enemySM stateMachine) : base("RangedAttack", stateMachine)
    {
        _enemySM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        _enemySM.FacePlayer();

        if (!_enemySM.CanAttack() || _enemySM.player == null || _enemySM.projectilePrefab == null)
        {
            stateMachine.ChangeState(_enemySM.pursueState, StateLayer.Movement);
            return;
        }

        _enemySM.nextAttackTime = Time.time + _enemySM.attackCooldown;
        _enemySM.PlayAttackAnimation();
        ShootProjectile();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemySM.isDead)
            return;

        if (_enemySM.player == null || !_enemySM.IsPlayerInDetectionRange())
        {
            stateMachine.ChangeState(_enemySM.searchState, StateLayer.Movement);
            return;
        }

        // Mantém ciclo: após disparar, pursue gerencia distância e próximo tiro
        stateMachine.ChangeState(_enemySM.pursueState, StateLayer.Movement);
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();

        if (_enemySM.player == null)
        {
            _enemySM.StopMovement();
            return;
        }

        _enemySM.FacePlayer();

        float distance = _enemySM.GetDistanceToPlayer();
        if (distance < _enemySM.preferredDistance - _enemySM.distanceBuffer)
            _enemySM.MoveAwayFromPlayer();
        else
            _enemySM.StopMovement();
    }

    private void ShootProjectile()
    {
        Transform firePoint = _enemySM.firePoint != null ? _enemySM.firePoint : _enemySM.transform;
        Vector2 directionToPlayer = ((Vector2)_enemySM.player.position - (Vector2)firePoint.position).normalized;

        GameObject proj = Object.Instantiate(_enemySM.projectilePrefab, firePoint.position, Quaternion.identity);
        EnemyProjectile projectile = proj.GetComponent<EnemyProjectile>();

        if (projectile != null)
        {
            projectile.Setup(directionToPlayer, _enemySM.projectileDamage);
            return;
        }

        Debug.LogWarning($"{_enemySM.name}: o prefab do projétil não tem EnemyProjectile.");
        Object.Destroy(proj);
    }
}
