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
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
        // volta pro estado de idle quando o sprite do player estiver na mesma altura da sombra (ou abaixo dela)
        if (_playerSM.isGrounded)
        {
            stateMachine.ChangeState(_playerSM.idleState, StateLayer.Movement);
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        _playerSM.fallingGravity(); // chama a função que aplica a gravidade no sprite do player, fazendo ele cair
        _playerSM.isGroundedCheck(); // chama a função que checa se o player tá no chão ou não, que vai ser usada pra mudar pro estado de falling caso o player não esteja no chão.
        if (_playerSM.isGrounded) // se o player estiver no chão, muda pro estado de idle.
        {
            stateMachine.ChangeState(_playerSM.idleState, StateLayer.Movement);
            stateMachine.clearState(StateLayer.Vertical); // limpa o estado de verticalidade (falling) quando o player estiver no chão, pra não ficar preso no estado de falling.
        }
    }
}
