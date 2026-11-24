// searchState.cs — mantido para compatibilidade, não está mais no fluxo ativo.
// O comportamento de busca foi substituído por wanderState.
using UnityEngine;

public class searchState : BaseState
{
    public searchState(enemySM stateMachine) : base("Search_Legacy", stateMachine) { }
}
