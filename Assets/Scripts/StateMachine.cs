using UnityEngine;
using UnityEngine.Rendering;

public enum StateLayer // enum pra definir as camadas de estados, que vai ser usada pra definir qual estado é de movimento e qual é de verticalidade (pulo/queda)
{
    Movement,
    Vertical,
    Action,
    inputs
}

public class StateMachine : MonoBehaviour
{
    BaseState movementState;
    BaseState verticalState;
    BaseState actionState;
    BaseState inputState;

    void Start()
    {
        // Inicializa a state machine com o estado inicial, no caso, fica buscando o estado através do método e só ativa quando não for Null
        movementState = GetInitialState();
        if (movementState != null)
        {
            movementState.Enter();
            Debug.Log("Entrou no estado: " + movementState.name); // Debug para mostrar no console qual estado foi ativado, RETIRAR DEPOIS
        }
    }

    void Update() // Atualiza a lógica do estado atual caso ela seja diferente de null
    {
        if (movementState != null)
        {
            movementState.UpdateLogic();
        }

        if (verticalState != null)
        {
            verticalState.UpdateLogic();
        }

        if (actionState != null)
        {
            actionState.UpdateLogic();
        }

        if (inputState != null)
        {
            inputState.UpdateLogic();
        }
    }

    private void LateUpdate() // Atualiza a física do estado atual caso ela seja diferente de null
    {
        if (movementState != null)
        {
            movementState.UpdatePhysics();
        }

        if (verticalState != null)
        {
            verticalState.UpdatePhysics();
        }

        if (actionState != null)
        {
            actionState.UpdatePhysics();
        }

        if (inputState != null)
        {
            inputState.UpdatePhysics();
        }
    }

    public void clearState(StateLayer layer) // Método para limpar o estado atual, chamando o Exit do estado atual e setando ele como null (para usar, por exemplo, para retirar do falling state)
    {
        if (layer == StateLayer.Movement)
        {
            movementState?.Exit();
            movementState = null;
        }
        else if (layer == StateLayer.Vertical)
        {
            verticalState?.Exit();
            verticalState = null;
        }
        else if (layer == StateLayer.Action)
        {
            actionState?.Exit();
            actionState = null;
        }
        else if (layer == StateLayer.inputs)
        {
            inputState?.Exit();
            inputState = null;
        }
    }

    public void ChangeState(BaseState newState, StateLayer layer) // Método para mudar de estado, chamando o Exit do estado atual e o Enter do novo estado
    {
        // ele começa fechando o estado atual, transformando o currentState no estado novo que foi passado e chamando o Enter do novo estado
        // to só tentando pegar a ideia e estou meio confuso.
        if (layer == StateLayer.Movement)
        {
            if (movementState != null)
            {
                movementState?.Exit();
                movementState = newState;
                movementState?.Enter();
                //Debug.Log("Entrou no estado: " + movementState.name); // Debug para mostrar no console qual estado foi ativado, RETIRAR DEPOIS
            }
        }
        else if (layer == StateLayer.Vertical)
        {
            verticalState?.Exit();
            verticalState = newState;
            verticalState?.Enter();
            Debug.Log("Entrou no estado: " + verticalState.name); // Debug para mostrar no console qual estado foi ativado, RETIRAR DEPOIS
        }
        else if (layer == StateLayer.Action)
        {
            actionState?.Exit();
            actionState = newState;
            actionState?.Enter();
            Debug.Log("Entrou no estado: " + actionState.name); // Debug para mostrar no console qual estado foi ativado, RETIRAR DEPOIS
        }
        else if (layer == StateLayer.inputs)
        {
            inputState?.Exit();
            inputState = newState;
            inputState?.Enter();
            Debug.Log("Entrou no estado: " + inputState.name); // Debug para mostrar no console qual estado foi ativado, RETIRAR DEPOIS
        }
    }

    protected virtual BaseState GetInitialState() // Método para pegar o estado inicial, sem implementação, pois cada state machine pode ter um estado inicial diferente, então cada state machine vai sobrescrever esse método (por isso o virtual)
    {
        return null;
    }
}
