using UnityEngine;

// para os participantes da aula do professor Fernando, esse aqui seria o script "character" ou algo semelhante, ele vai puxar como base o StateMachine
// que eu criei fora da pasta do player. (esse também vai ser o SM do player 2.

public class playerSM : StateMachine
{
    //área de declaração de variáveis e componentes ________________________

    public Rigidbody2D rigidBody;
    public float moveSpeed = 5f;


    //fim da área de declaração de variáveis e componentes ________________________

    [HideInInspector] public idleState idleState; // esse é o estado de idle, ele vai ser inicializado no Start() e vai ser usado como estado inicial do player (botei ele como public pra poder acessar ele de fora da classe, mas escondi ele do inspector pra não poluir a interface do Unity)
    [HideInInspector] public moveState moveState;
    // aqui em cima é o começo da lista de estados do player. Deve ter uma forma de receber os estados de fora da classe, mas por enquanto vou deixar assim mesmo, depois eu vejo se consigo melhorar isso.

    private void Awake()
    {
        idleState = new idleState(this); // inicializa o estado de idle, passando a própria instância do playerSM como parâmetro pro construtor do estado de idle
        moveState = new moveState(this); 
    }

    protected override BaseState GetInitialState() //aqui é o método que vai retornar o estado inicial do player, que no caso é o estado de idle. Esse comentário é a continuação do comentário do "GetInitialState" que tá lá no StateMachine.cs.
    {
        return idleState;
    }
}
