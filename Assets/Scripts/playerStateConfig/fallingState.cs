using UnityEngine;

public class fallingState : BaseState
{
    // esse código vai fazer com que o sprite caia e bata na colisão da sombra.
    private playerSM _playerSM; // referência para a máquina de estados do player
    private float verticalVelocity;
    private float gravity = 25f;

    public fallingState(playerSM stateMachine) : base("Falling", stateMachine)
    {
        _playerSM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        verticalVelocity = 0f; // zera a velocidade vertical ao entrar no estado de falling (pra começar a cair e não acelerar)
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
        verticalVelocity -= gravity * Time.deltaTime; // aplica a gravidade na velocidade vertical

        Vector3 position = _playerSM.playerSpriteObj.localPosition; // pega a posição local do sprite do player
        position.y += verticalVelocity * Time.deltaTime; // atualiza a posição vertical com a velocidade
        _playerSM.playerSpriteObj.localPosition = position; // aplica a nova posição ao sprite do player

        // volta pro estado de idle quando o sprite do player estiver na mesma altura da sombra (ou abaixo dela)

    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        _playerSM.isGroundedCheck(); // chama a função que checa se o player tá no chão ou não, que vai ser usada pra mudar pro estado de falling caso o player não esteja no chão.
        if (_playerSM.isGrounded) // se o player estiver no chão, muda pro estado de idle.
        {
            stateMachine.ChangeState(_playerSM.idleState);
        }
    }
}
