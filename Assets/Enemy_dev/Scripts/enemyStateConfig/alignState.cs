using UnityEngine;

/// <summary>
/// O inimigo se posiciona para ficar "in line" com o player:
/// alinha o eixo Y (mesma profundidade = sombras no mesmo eixo)
/// e mantém a distância X adequada para o seu tipo de ataque.
/// Quando alinhado e na distância certa → windUpState.
/// </summary>
public class alignState : BaseState
{
    private enemySM _enemy;

    // Tolerância de alinhamento no Y (quanto pode diferir para considerar "in line")
    private const float ALIGN_THRESHOLD = 0.25f;

    public alignState(enemySM stateMachine) : base("Align", stateMachine)
    {
        _enemy = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemy.isDead) return;

        // Player sumiu → volta a vagar
        if (_enemy.player == null)
        {
            stateMachine.ChangeState(_enemy.wanderState, StateLayer.Movement);
            return;
        }

        // Player saiu do raio de detecção → volta a vagar
        if (!_enemy.IsPlayerInDetectionRange())
        {
            stateMachine.ChangeState(_enemy.wanderState, StateLayer.Movement);
            return;
        }

        float yDiff  = Mathf.Abs(_enemy.player.position.y - _enemy.transform.position.y);
        float xDiff  = Mathf.Abs(_enemy.player.position.x - _enemy.transform.position.x);
        bool  yAligned = yDiff <= ALIGN_THRESHOLD;

        if (_enemy.enemyType == enemySM.EnemyType.Melee)
        {
            // Melee: Y alinhado E dentro do alcance de ataque no X
            if (yAligned && xDiff <= _enemy.attackRange)
            {
                stateMachine.ChangeState(_enemy.windUpState, StateLayer.Movement);
            }
        }
        else // Ranged
        {
            // Ranged: Y alinhado E na faixa preferida de distância X
            float minX = _enemy.preferredDistance - _enemy.distanceBuffer;
            float maxX = _enemy.attackRange;
            if (yAligned && xDiff >= minX && xDiff <= maxX)
            {
                stateMachine.ChangeState(_enemy.windUpState, StateLayer.Movement);
            }
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();

        if (_enemy.isDead || _enemy.player == null)
        {
            _enemy.StopMovement();
            return;
        }

        float xRaw  = _enemy.player.position.x - _enemy.transform.position.x;
        float yRaw  = _enemy.player.position.y - _enemy.transform.position.y;
        float xAbs  = Mathf.Abs(xRaw);
        float yAbs  = Mathf.Abs(yRaw);

        Vector2 moveDir = Vector2.zero;

        // ── Componente Y: sempre tenta alinhar a "linha" ──────────────────────
        if (yAbs > ALIGN_THRESHOLD)
            moveDir.y = Mathf.Sign(yRaw);

        // ── Componente X: diferente por tipo ──────────────────────────────────
        if (_enemy.enemyType == enemySM.EnemyType.Melee)
        {
            // Melee: se aproxima enquanto alinha
            if (xAbs > _enemy.attackRange)
                moveDir.x = Mathf.Sign(xRaw) * 0.6f;
        }
        else // Ranged
        {
            float minX = _enemy.preferredDistance - _enemy.distanceBuffer;
            if (xAbs < minX)
                moveDir.x = -Mathf.Sign(xRaw);       // recua para manter distância
            else if (xAbs > _enemy.attackRange)
                moveDir.x = Mathf.Sign(xRaw) * 0.6f; // se aproxima devagar
            // se está na faixa correta: apenas alinha Y
        }

        if (moveDir.sqrMagnitude > 0.001f)
            moveDir.Normalize();

        _enemy.rigidBody.linearVelocity = moveDir * _enemy.moveSpeed;
        _enemy.FacePlayer();
        _enemy.SetMovingAnimation(moveDir.sqrMagnitude > 0.001f);
    }

    public override void Exit()
    {
        base.Exit();
        _enemy.StopMovement();
    }
}
