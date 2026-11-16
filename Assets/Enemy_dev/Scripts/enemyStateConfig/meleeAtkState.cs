using UnityEngine;

public class meleeAtkState : BaseState
{
    private enemySM _enemySM;

    public meleeAtkState(enemySM stateMachine) : base("MeleeAttack", stateMachine)
    {
        _enemySM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        _enemySM.StopMovement();
        _enemySM.FacePlayer();

        if (!_enemySM.CanAttack() || _enemySM.player == null)
        {
            stateMachine.ChangeState(_enemySM.pursueState, StateLayer.Movement);
            return;
        }

        _enemySM.nextAttackTime = Time.time + _enemySM.attackCooldown;
        _enemySM.PlayAttackAnimation();
        DealMeleeDamage();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemySM.isDead)
            return;

        // Após o golpe, volta a perseguir ou buscar
        if (_enemySM.player == null || !_enemySM.IsPlayerInDetectionRange())
            stateMachine.ChangeState(_enemySM.searchState, StateLayer.Movement);
        else
            stateMachine.ChangeState(_enemySM.pursueState, StateLayer.Movement);
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        _enemySM.StopMovement();
    }

    private void DealMeleeDamage()
    {
        Transform point = _enemySM.attackPoint != null ? _enemySM.attackPoint : _enemySM.transform;
        Collider2D[] hits = Physics2D.OverlapCircleAll(point.position, _enemySM.attackRadius, _enemySM.playerLayer);

        if (hits.Length == 0)
        {
            Collider2D[] allHits = Physics2D.OverlapCircleAll(point.position, _enemySM.attackRadius);
            for (int i = 0; i < allHits.Length; i++)
            {
                if (allHits[i].CompareTag("Player"))
                {
                    ApplyDamageToPlayer(allHits[i]);
                    return;
                }
            }
            return;
        }

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].CompareTag("Player"))
            {
                ApplyDamageToPlayer(hits[i]);
                return;
            }
        }
    }

    private void ApplyDamageToPlayer(Collider2D playerCollider)
    {
        // Aqui chamará o método de dano do seu colega no futuro:
        // playerCollider.GetComponent<PlayerHealth>()?.TakeDamage(_enemySM.meleeDamage);
        Debug.Log($"Player tomou {_enemySM.meleeDamage} de dano melee de {_enemySM.name}!");
    }
}
