using UnityEngine;

// o idle state tem as explicações de como funciona o construtor de estado (idleState.cs).
public class moveState : BaseState
{
    private playerSM _playerSM;
    private float horizontalInput;
    public moveState(playerSM stateMachine) : base("Move", stateMachine)
    {
        _playerSM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Entrou no estado de Move");
        horizontalInput = 0f;
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(horizontalInput) <= Mathf.Epsilon) // se o input horizontal for menor ou igual a 0.0001, muda pro estado de idle.
            stateMachine.ChangeState(_playerSM.idleState);
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        if (Mathf.Abs(horizontalInput) > Mathf.Epsilon) // se o input horizontal for maior que 0.0001, move o player na direção do input.
        {
            Move();
        }
    }
    public void Move()
    {
        Vector2 vel = _playerSM.rigidBody.linearVelocity;
        vel.x = horizontalInput * _playerSM.moveSpeed;
        _playerSM.rigidBody.linearVelocity = vel;
    }
}