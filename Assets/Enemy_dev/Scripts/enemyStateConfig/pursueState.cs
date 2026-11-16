using UnityEngine;

public class pursueState : BaseState
{
    private enemySM _enemySM;

    public pursueState(enemySM stateMachine) : base("Pursue", stateMachine)
    {
        _enemySM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemySM.isDead)
            return;

        if (_enemySM.player == null)
        {
            _enemySM.FindPlayer();
            if (_enemySM.player == null)
            {
                stateMachine.ChangeState(_enemySM.searchState, StateLayer.Movement);
                return;
            }
        }

        float distance = _enemySM.GetDistanceToPlayer();

        if (distance > _enemySM.detectionRange)
        {
            stateMachine.ChangeState(_enemySM.searchState, StateLayer.Movement);
            return;
        }

        // Ranged: na faixa de tiro → ataque; Melee: dentro do attackRange → ataque
        if (_enemySM.enemyType == enemySM.EnemyType.Ranged)
        {
            if (distance <= _enemySM.attackRange &&
                distance >= _enemySM.preferredDistance - _enemySM.distanceBuffer &&
                _enemySM.CanAttack())
            {
                stateMachine.ChangeState(_enemySM.rangedAtkState, StateLayer.Movement);
            }
        }
        else if (distance <= _enemySM.attackRange && _enemySM.CanAttack())
        {
            stateMachine.ChangeState(_enemySM.meleeAtkState, StateLayer.Movement);
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();

        if (_enemySM.isDead || _enemySM.player == null)
        {
            _enemySM.StopMovement();
            return;
        }

        _enemySM.FacePlayer();

        float distance = _enemySM.GetDistanceToPlayer();

        if (_enemySM.enemyType == enemySM.EnemyType.Ranged)
        {
            // Mantém distância ideal enquanto persegue
            if (distance < _enemySM.preferredDistance - _enemySM.distanceBuffer)
                _enemySM.MoveAwayFromPlayer();
            else if (distance > _enemySM.attackRange)
                _enemySM.MoveTowardsPlayer();
            else
                _enemySM.StopMovement();
        }
        else
        {
            if (distance > _enemySM.attackRange)
                _enemySM.MoveTowardsPlayer();
            else
                _enemySM.StopMovement();
        }
    }
}
