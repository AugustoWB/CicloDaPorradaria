using UnityEngine;

public class runState : BaseState
{
    //definição da stateMachine
    private playerSM _playerSM;

    public runState(playerSM stateMachine) : base("Run", stateMachine)
    {
        _playerSM = stateMachine;
    }
}
