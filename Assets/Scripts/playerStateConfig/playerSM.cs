using UnityEngine;

// para os participantes da aula do professor Fernando, esse aqui seria o script "character" ou algo semelhante, ele vai puxar como base o StateMachine
// que eu criei fora da pasta do player. (esse também vai ser o SM do player 2.

public class playerSM : StateMachine
{
    //área de declaração de variáveis e componentes ________________________

    public Rigidbody2D rigidBody;
    public float moveSpeed = 5f;

    public Transform playerSpriteObj;
    public Transform playerShadowObj;


    //fim da área de declaração de variáveis e componentes ________________________

    [HideInInspector] public idleState idleState; // esse é o estado de idle, ele vai ser inicializado no Start() e vai ser usado como estado inicial do player (botei ele como public pra poder acessar ele de fora da classe, mas escondi ele do inspector pra não poluir a interface do Unity)
    [HideInInspector] public moveState moveState;
    [HideInInspector] public jumpState jumpState;
    [HideInInspector] public fallingState fallingState;

    public bool isGrounded = true; // variável pra checar se o player tá no chão ou não

    //status:
    public float healthVar; // variável pra checar a vida do player, que vai ser usada pra checar se o player morreu ou não. (ainda não implementei a morte do player, mas já deixei a variável aqui pra quando for implementar)
    public float manaVar; // variável pra checar a mana do player, que vai ser usada pra checar se o player pode usar habilidades ou não. (ainda não implementei as habilidades do player, mas já deixei a variável aqui pra quando for implementar)

    // aqui em cima é o começo da lista de estados do player. Deve ter uma forma de receber os estados de fora da classe, mas por enquanto vou deixar assim mesmo, depois eu vejo se consigo melhorar isso.

    private void Awake()
    {
        idleState = new idleState(this); // inicializa o estado de idle, passando a própria instância do playerSM como parâmetro pro construtor do estado de idle
        moveState = new moveState(this);
        jumpState = new jumpState(this);
        fallingState = new fallingState(this);
    }

    protected override BaseState GetInitialState() //aqui é o método que vai retornar o estado inicial do player, que no caso é o estado de idle. Esse comentário é a continuação do comentário do "GetInitialState" que tá lá no StateMachine.cs.
    {
        return idleState;
    }

    public void isGroundedCheck() // função pra checar se o player tá no chão ou não, que vai ser usada no UpdateLogic() do idleState e do moveState.
    {
        if (playerSpriteObj.localPosition.y <= playerShadowObj.localPosition.y + 0.01f)
        {
            isGrounded = true;
            Debug.Log("Player está no chão"); // debugzinho básico REMOVER DEPOIS
        }
        else
        {
            isGrounded = false;
            Debug.Log("Player não está no chão"); // debugzinho básico REMOVER DEPOIS
        }
    }
}
