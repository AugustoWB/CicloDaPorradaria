using UnityEngine;

/// <summary>
/// Estado inicial do inimigo após spawnar:
/// caminha aleatoriamente para os lados (eixo X) até detectar o player.
/// </summary>
public class wanderState : BaseState
{
    private enemySM _enemy;

    private float _directionTimer;
    private float _currentDirX;

    // Tempo aleatório antes de trocar de direção
    private const float MIN_DIR_TIME = 1.5f;
    private const float MAX_DIR_TIME = 3.5f;

    // Fração da moveSpeed usada no wander (mais lento que perseguição)
    private const float WANDER_SPEED_MULT = 0.55f;

    public wanderState(enemySM stateMachine) : base("Wander", stateMachine)
    {
        _enemy = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        PickNewDirection();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemy.isDead) return;

        // Tenta encontrar player se ainda não tem referência
        if (_enemy.player == null)
            _enemy.FindPlayer();

        // Player entrou no raio de detecção → alinha com ele
        if (_enemy.player != null && _enemy.IsPlayerInDetectionRange())
        {
            stateMachine.ChangeState(_enemy.alignState, StateLayer.Movement);
            return;
        }

        // ── Limite de wander ──────────────────────────────────────────────────
        if (_enemy.wanderRadius > 0f)
        {
            float distFromSpawn = Mathf.Abs(_enemy.transform.position.x - _enemy.spawnPosition.x);
            if (distFromSpawn >= _enemy.wanderRadius)
            {
                // Inverte e pega novo timer ao chegar na borda
                _currentDirX = -_currentDirX;
                _directionTimer = Random.Range(MIN_DIR_TIME, MAX_DIR_TIME);
            }
        }

        // Troca de direção periodicamente
        _directionTimer -= Time.deltaTime;
        if (_directionTimer <= 0f)
            PickNewDirection();
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();

        // Move apenas no eixo X (pros lados)
        _enemy.rigidBody.linearVelocity = new Vector2(_currentDirX * _enemy.moveSpeed * WANDER_SPEED_MULT, 0f);

        // Flip visual
        if (_currentDirX > 0f && !_enemy.facingRight) _enemy.Flip();
        else if (_currentDirX < 0f && _enemy.facingRight) _enemy.Flip();

        _enemy.SetMovingAnimation(true);
    }

    public override void Exit()
    {
        base.Exit();
        _enemy.StopMovement();
    }

    private void PickNewDirection()
    {
        _currentDirX = Random.value > 0.5f ? 1f : -1f;
        _directionTimer = Random.Range(MIN_DIR_TIME, MAX_DIR_TIME);
    }
}
