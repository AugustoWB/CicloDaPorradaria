using UnityEngine;

/// <summary>
/// Exclusivo do inimigo ranged: acionado por TakeDamage().
/// Foge no eixo X para longe do player e se reposiciona
/// antes de voltar a vagar/atacar.
/// Não pode atacar enquanto foge.
/// </summary>
public class fleeState : BaseState
{
    private enemySM _enemy;

    private float _fleeTimer;
    private Vector2 _fleeDir;

    // Quanto tempo o ranged foge antes de reavalirar
    private const float FLEE_DURATION = 1.8f;
    // Multiplicador de velocidade durante a fuga
    private const float FLEE_SPEED_MULT = 1.3f;

    public fleeState(enemySM stateMachine) : base("Flee", stateMachine)
    {
        _enemy = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();

        _fleeTimer = FLEE_DURATION;

        // Foge na direção X oposta ao player
        if (_enemy.player != null)
        {
            float xAway = _enemy.transform.position.x > _enemy.player.position.x ? 1f : -1f;
            _fleeDir = new Vector2(xAway, 0f);
        }
        else
        {
            _fleeDir = new Vector2(Random.value > 0.5f ? 1f : -1f, 0f);
        }

        _enemy.SetMovingAnimation(true);
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemy.isDead) return;

        _fleeTimer -= Time.deltaTime;

        // Atualiza direção de fuga em tempo real (player pode se mover)
        if (_enemy.player != null)
        {
            float xAway = _enemy.transform.position.x > _enemy.player.position.x ? 1f : -1f;
            _fleeDir = new Vector2(xAway, 0f);
        }

        if (_fleeTimer <= 0f)
        {
            // Terminou a fuga: volta a vagar (que vai re-detectar o player naturalmente)
            stateMachine.ChangeState(_enemy.wanderState, StateLayer.Movement);
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();

        if (_enemy.isDead)
        {
            _enemy.StopMovement();
            return;
        }

        _enemy.rigidBody.linearVelocity = _fleeDir * _enemy.moveSpeed * FLEE_SPEED_MULT;

        // Visual: vira de frente para a direção da fuga (costas pro player)
        if (_fleeDir.x > 0f && !_enemy.facingRight) _enemy.Flip();
        else if (_fleeDir.x < 0f && _enemy.facingRight) _enemy.Flip();
    }

    public override void Exit()
    {
        base.Exit();
        _enemy.StopMovement();
    }
}
