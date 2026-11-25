using UnityEngine;

/// <summary>
/// Telegraphs o ataque: inimigo para completamente por 1-2 segundos
/// enquanto fica "in line" com o player, depois parte pro ataque.
/// Se o player sair da linha durante o wind-up, cancela e volta a alinhar.
/// </summary>
public class windUpState : BaseState
{
    private enemySM _enemy;

    private float _waitTimer;

    // Tolerância de Y para manter "in line" durante o wind-up
    private const float ALIGN_THRESHOLD = 0.5f; // um pouco mais generoso que o alignState

    public windUpState(enemySM stateMachine) : base("WindUp", stateMachine)
    {
        _enemy = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();

        _enemy.StopMovement();
        _enemy.FacePlayer();
        _waitTimer = Random.Range(1f, 2f);

        // Trigger de animação de "charge / telegraph" (se existir no Animator)
        if (_enemy.anim != null)
            _enemy.anim.SetBool("IsWindingUp", true);
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemy.isDead) return;

        // Player sumiu → cancela
        if (_enemy.player == null || !_enemy.IsPlayerInDetectionRange())
        {
            stateMachine.ChangeState(_enemy.wanderState, StateLayer.Movement);
            return;
        }

        // Player saiu da linha durante o wind-up → volta a alinhar
        float yDiff = Mathf.Abs(_enemy.player.position.y - _enemy.transform.position.y);
        if (yDiff > ALIGN_THRESHOLD)
        {
            stateMachine.ChangeState(_enemy.alignState, StateLayer.Movement);
            return;
        }

        // Contagem regressiva
        _waitTimer -= Time.deltaTime;
        if (_waitTimer <= 0f)
        {
            if (_enemy.CanAttack())
                stateMachine.ChangeState(_enemy.GetAttackState(), StateLayer.Movement);
            else
                // Cooldown ainda ativo: volta a alinhar e espera
                stateMachine.ChangeState(_enemy.alignState, StateLayer.Movement);
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        // Totalmente parado durante o wind-up
        _enemy.StopMovement();
    }

    public override void Exit()
    {
        base.Exit();
        if (_enemy.anim != null)
            _enemy.anim.SetBool("IsWindingUp", false);
    }
}
