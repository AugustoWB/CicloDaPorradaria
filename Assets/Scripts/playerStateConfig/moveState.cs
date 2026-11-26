using UnityEngine;

// o idle state tem as explicações de como funciona o construtor de estado (idleState.cs).
public class moveState : BaseState
{
    private playerSM _playerSM;
    private float horizontalInput;
    private Animator anim;
    private float verticalInput;
    private bool facingRight = true;
    //move speed é definida no playerSM, e é usada para definir a velocidade do player no eixo x.
    // o short de rigidbody definido no playerSM é: rigidBody

    public moveState(playerSM stateMachine) : base("Move", stateMachine)
    {
        _playerSM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Entrou no estado de Move");
        horizontalInput = 0f;
        verticalInput = 0f;

        anim = _playerSM.GetComponentInChildren<Animator>();
        if (anim != null) anim.SetBool("EstaAndando", true);
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        if (Mathf.Abs(horizontalInput) == 0 && Mathf.Abs(verticalInput) == 0) // se o input horizontal e vertical forem iguais a 0, muda pro estado de idle.
            stateMachine.ChangeState(_playerSM.idleState, StateLayer.Movement);

        if (Input.GetButtonDown("Jump") && _playerSM.isGrounded) // se o player apertar o botão de pulo, muda pro estado de jump.
        {
            stateMachine.ChangeState(_playerSM.jumpState, StateLayer.Vertical);
        }
        if (Input.GetKey(KeyCode.LeftShift) && _playerSM.isGrounded && !_playerSM.isJumping)
        {
            MoveRun(horizontalInput, verticalInput);
            if (anim != null) anim.SetBool("EstaCorrendo", true);
        }
        else
        {
            if (anim != null) anim.SetBool("EstaCorrendo", false);
        }

        // combate:
        if (_playerSM.inputBuffer.HasRecentInput("Light") || _playerSM.inputBuffer.HasRecentInput("Heavy"))
        {
            stateMachine.ChangeState(_playerSM.attackState, StateLayer.Movement);
        }
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        if (Mathf.Abs(horizontalInput) != 0 || Mathf.Abs(verticalInput) != 0) // se o input horizontal ou vertical for maior que 0.0001, move o player na direção do input.
        {
            if (Input.GetKey(KeyCode.LeftShift) && _playerSM.isGrounded && !_playerSM.isJumping)
            {
                MoveRun(horizontalInput, verticalInput);
            }
            else
            {
                Move(horizontalInput, verticalInput);
            }
        }

        if ((horizontalInput > 0 && !facingRight) || (horizontalInput < 0 && facingRight)) // se o player estiver se movendo para a direita e não estiver virado para a direita, ou se estiver se movendo para a esquerda e não estiver virado para a esquerda, chama a função Flip().
        {
            Flip();
        }
    }
    public override void Exit()
    {
        base.Exit();
        if (anim != null)
        {
            anim.SetBool("EstaAndando", false);
            anim.SetBool("EstaCorrendo", false);
        }
    }
    public void Move(float hMove, float vMove)
    {
        // depois no futuro seria legal arrumar a aceleração do personagem, pra ele começar logo a andar e não ficar deslizando.
        if (_playerSM.canMove)
        {
            Vector3 targetVelocity = new Vector2(hMove, vMove).normalized * _playerSM.moveSpeed; // normaliza o vetor de velocidade pra não ficar mais rápido na diagonal, e multiplica pela velocidade de movimento do player.
            _playerSM.rigidBody.linearVelocity = Vector3.SmoothDamp(_playerSM.rigidBody.linearVelocity, targetVelocity, ref targetVelocity, 0.05f);

        }
    }
    public void MoveRun(float hMove, float vMove)
    {
        // depois no futuro seria legal arrumar a aceleração do personagem, pra ele começar logo a andar e não ficar deslizando.
        if (_playerSM.canMove)
        {
            Vector3 targetVelocity = new Vector2(hMove, vMove).normalized * _playerSM.runSpeed; // normaliza o vetor de velocidade pra não ficar mais rápido na diagonal, e multiplica pela velocidade de movimento do player.
            _playerSM.rigidBody.linearVelocity = Vector3.SmoothDamp(_playerSM.rigidBody.linearVelocity, targetVelocity, ref targetVelocity, 0.05f);

        }
    }
    public void Flip() //função pra virar o sprite do personagem invertendo a escala do eixo x
    {
        facingRight = !facingRight;
        Vector3 scale = _playerSM.transform.localScale;
        scale.x *= -1;
        _playerSM.transform.localScale = scale;
    }

}