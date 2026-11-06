using UnityEngine;

public class BaseState
{
    public string name;
    protected StateMachine stateMachine;

    public BaseState(string name, StateMachine stateMachine) 
    {
        this.name = name;
        this.stateMachine = stateMachine;
    }

    //separei as funções de update em duas, uma para lógica e outra para física, para que o state machine possa chamar cada uma no momento certo
    //colocar "virtual" nas funções permite que as classes filhas sobrescrevam elas, isso significa que cada estado pode ter sua própria implementação dessas funções

    public virtual void Enter() { }
    public virtual void UpdateLogic() { }
    public virtual void UpdatePhysics() { }
    public virtual void Exit() { }
}
