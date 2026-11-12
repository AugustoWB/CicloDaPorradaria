using UnityEngine;

public class fallingState : BaseState
{
    // esse código vai fazer com que o sprite caia e bata na colisão da sombra.
    private playerSM _playerSM; // referência para a máquina de estados do player

    public fallingState(playerSM stateMachine) : base("Falling", stateMachine)
    {
        _playerSM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        _playerSM.verticalVelocity = 0f; // zera a velocidade vertical ao entrar no estado de falling (pra começar a cair e não acelerar)
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
        // volta pro estado de idle quando o sprite do player estiver na mesma altura da sombra (ou abaixo dela)
        if (_playerSM.isGrounded)
        {
            stateMachine.ChangeState(_playerSM.idleState);
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        _playerSM.UpdateHeightDifference(); // chama a função que atualiza a diferença de altura entre o sprite do player e a sombra do player, que vai ser usada no UpdateLogic() do idleState e do fallingState.
        _playerSM.fallingGravity(); // chama a função que aplica a gravidade no sprite do player, fazendo ele cair
        _playerSM.isGroundedCheck(); // chama a função que checa se o player tá no chão ou não, que vai ser usada pra mudar pro estado de falling caso o player não esteja no chão.
        if (_playerSM.isGrounded) // se o player estiver no chão, muda pro estado de idle.
        {
            stateMachine.ChangeState(_playerSM.idleState);
        }
    }
}
