// pursueState.cs — mantido para compatibilidade, não está mais no fluxo ativo.
// O comportamento de perseguição foi substituído por alignState + windUpState.
using UnityEngine;

public class pursueState : BaseState
{
    public pursueState(enemySM stateMachine) : base("Pursue_Legacy", stateMachine) { }
}
