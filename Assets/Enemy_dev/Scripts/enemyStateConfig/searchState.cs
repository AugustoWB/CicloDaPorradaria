using UnityEngine;

public class searchState : BaseState
{
    private enemySM _enemySM;

    public searchState(enemySM stateMachine) : base("Search", stateMachine)
    {
        _enemySM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        _enemySM.StopMovement();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (_enemySM.isDead)
            return;

        if (_enemySM.player == null)
            _enemySM.FindPlayer();

        if (_enemySM.player != null && _enemySM.IsPlayerInDetectionRange())
            stateMachine.ChangeState(_enemySM.pursueState, StateLayer.Movement);
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        _enemySM.StopMovement();
    }
}
