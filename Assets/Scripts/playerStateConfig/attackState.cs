using UnityEngine;

public class attackState : BaseState
{
    private playerSM _playerSm;
    public attackState(playerSM stateMachine) : base("Attack", stateMachine)
    {
        _playerSm = stateMachine;
    }
    



}
