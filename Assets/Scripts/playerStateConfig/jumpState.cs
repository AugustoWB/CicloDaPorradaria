using UnityEngine;

public class jumpState : BaseState
{
    private Animator anim;
    private playerSM _playerSM; // referência para a máquina de estados do player

    public jumpState(playerSM stateMachine) : base("Jump", stateMachine)
    {
        _playerSM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        anim = _playerSM.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.SetBool("EstaPulando", true);
        }

        _playerSM.isJumping = true; // define que o player está pulando
        // aplica a força do pulo no eixo y do sprite do player, fazendo ele pular
        _playerSM.verticalVelocity = _playerSM.jumpForce; // define a velocidade vertical do pulo
    }
    public override void UpdateLogic()
    {
        base.UpdateLogic();
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        jumpLogic(); // chama a função que aplica a lógica do pulo, que vai ser usada no UpdatePhysics() do jumpState.
        _playerSM.isGroundedCheck(); // chama a função que checa se o player tá no chão ou não, que é usada pra mudar pro estado de idle caso o player esteja no chão.
    }

    public void jumpLogic()
    {
        // Aplica gravidade
        _playerSM.verticalVelocity -=
            _playerSM.gravity * Time.deltaTime;

        // Atualiza somente a posição vertical do sprite
        Vector3 position =
            _playerSM.playerSpriteObj.localPosition;

        position.y +=
            _playerSM.verticalVelocity * Time.deltaTime;

        _playerSM.playerSpriteObj.localPosition = position;

        // Quando começar a descer, entra no Falling
        if (_playerSM.verticalVelocity <= 0f)
        {
            stateMachine.ChangeState(_playerSM.fallingState, StateLayer.Vertical);
        }
    }

    public override void Exit()
    {
        base.Exit();
        _playerSM.isJumping = false;

        Animator anim = _playerSM.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.SetBool("EstaPulando", false);
        }
    }
}

