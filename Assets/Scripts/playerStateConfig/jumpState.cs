using UnityEngine;

public class jumpState : BaseState
{
    private playerSM _playerSM; // referência para a máquina de estados do player

    public jumpState(playerSM stateMachine) : base("Jump", stateMachine)
    {
        _playerSM = stateMachine;
    }
}
