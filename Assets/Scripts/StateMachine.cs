using UnityEngine;

public class StateMachine : MonoBehaviour
{
    BaseState currentState;

    void Start()
    {
        // Inicializa a state machine com o estado inicial, no caso, fica buscando o estado através do método e só ativa quando não for Null
        currentState = GetInitialState();
        if (currentState != null)
        {
            currentState.Enter();
            Debug.Log("Entrou no estado: " + currentState.name); // Debug para mostrar no console qual estado foi ativado, RETIRAR DEPOIS
        }
    }

    void Update() // Atualiza a lógica do estado atual caso ela seja diferente de null
    {
        if (currentState != null)
        {
            currentState.UpdateLogic();
        }
    }

    private void LateUpdate() // Atualiza a física do estado atual caso ela seja diferente de null
    {
        if (currentState != null)
        {
            currentState.UpdatePhysics();
        }

    }

    public void ChangeState(BaseState newState) // Método para mudar de estado, chamando o Exit do estado atual e o Enter do novo estado
    {
        // ele começa fechando o estado atual, transformando o currentState no estado novo que foi passado e chamando o Enter do novo estado
        // talvez tenha que fazer um if, mas to só tentando pegar a ideia.
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    protected virtual BaseState GetInitialState() // Método para pegar o estado inicial, sem implementação, pois cada state machine pode ter um estado inicial diferente, então cada state machine vai sobrescrever esse método (por isso o virtual)
    {
        return null;
    }
}
