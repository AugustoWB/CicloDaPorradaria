using UnityEngine;

public class deathState : BaseState
{
    private enemySM _enemySM;
    private float destroyDelay = 0.15f;

    public deathState(enemySM stateMachine) : base("Death", stateMachine)
    {
        _enemySM = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();

        _enemySM.isDead = true;
        _enemySM.StopMovement();

        if (_enemySM.anim != null)
            _enemySM.anim.SetTrigger("Die");

        // Em hordas, o WaveSpawner já remove da lista quando o objeto é destruído
        Object.Destroy(_enemySM.gameObject, destroyDelay);
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();
    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        _enemySM.StopMovement();
    }
}
