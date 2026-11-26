using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// para os participantes da aula do professor Fernando, esse aqui seria o script "character" ou algo semelhante, ele vai puxar como base o StateMachine
// que eu criei fora da pasta do player. (esse também vai ser o SM do player 2.

public class playerSM : StateMachine
{
    //área de declaração de variáveis e componentes ________________________

    // DECLARAÇÃO DOS INPUTS DO NEW INPUT SYSTEM (eu to ficando maluco)
    [Header("Input System")]
    public PlayerInput playerInput;
    public InputAction moveAction { get; private set; }
    public InputAction jumpAction { get; private set; }
    public InputAction runAction { get; private set; }

    private InputAction lightAttackAction;
    private InputAction heavyAttackAction;
    private InputAction specialAttackAction;

    [Header("UI")]
    public PlayerHUDController hud;
    public Sprite characterPortrait;
    public string characterName = "Ardeo";

    public Rigidbody2D rigidBody;
    public float moveSpeed = 5f;
    [SerializeField]
    public float runSpeed = 100f;

    public Transform playerSpriteObj;
    public Transform playerShadowObj;

    private float groundCheckDistance = 0.1f; // distância que o raycast vai percorrer pra checar se o player tá no chão ou não
    public LayerMask groundLayer;

    public bool isGrounded = true; // variável pra checar se o player tá no chão ou não
    public bool isJumping = false;

    public float jumpForce; // força do pulo do player (usando no jumpState)
    public float verticalVelocity;
    public float gravity = 25f;
    public bool canMove = true; // vou usar isso no attack state pra fazer o player não andar caso esteja atacando no chão.
    
    [Header("Combate")]
    public float playerAttackRadius = 1.2f;
    public LayerMask enemyLayer;
    // Diferença máxima no eixo Y entre a sombra do player e a do inimigo para o golpe pegar (caso esteja mais pra cima)
    public float shadowLineTolerance = 0.35f;

    //fim da área de declaração de variáveis e componentes ________________________

    //Começo da lista de estados do player
    [System.NonSerialized] public idleState idleState; // esse é o estado de idle, ele vai ser inicializado no Start() e vai ser usado como estado inicial do player (botei ele como public pra poder acessar ele de fora da classe, mas escondi ele do inspector pra não poluir a interface do Unity)
    [System.NonSerialized] public moveState moveState;
    [System.NonSerialized] public jumpState jumpState;
    [System.NonSerialized] public fallingState fallingState;
    [System.NonSerialized] public attackState attackState;
    [System.NonSerialized] public InputBuffer inputBuffer;



    //status:
    [Header("Status e Identificador de jogador")]
    public int playerIndex = 0; // variável pra checar qual player é, que vai ser usada pra diferenciar os players na hora de aplicar os inputs (ainda não implementei a lógica de inputs, mas já deixei a variável aqui pra quando for implementar)
    public int playerLevel;
    public float maxHealth = 100;
    public float currentHealth; // variável pra checar a vida do player, que vai ser usada pra checar se o player morreu ou não.
    public float maxMana = 80; // variável pra checar a mana do player, que vai ser usada pra checar se o player pode usar habilidades ou não. 
    public float currentMana;
    public float attackDamage; // variável pra checar o dano do ataque do player, que vai ser usada pra checar se o player matou o inimigo ou não. (utilizado no attackState
    
    [Header("Pontuação da Partida")]
    public int kills = 0;
    public int deaths = 0;
    public int maxCombo = 0;


    // aqui em cima é o começo da lista de estados do player. Deve ter uma forma de receber os estados de fora da classe, mas por enquanto vou deixar assim mesmo, depois eu vejo se consigo melhorar isso.

    private void Awake()
    {
        inputBuffer = GetComponent<InputBuffer>(); // referenciando o input buffer pra poder usar ele

        idleState = new idleState(this); // inicializa o estado de idle, passando a própria instância do playerSM como parâmetro pro construtor do estado de idle
        moveState = new moveState(this);
        jumpState = new jumpState(this);
        fallingState = new fallingState(this);
        attackState = new attackState(this);

        currentHealth = maxHealth;
        currentMana = maxMana;

        playerInput = GetComponent<PlayerInput>();

        // aqui troca qual os controles de cada personagem :D
        if (playerInput != null)
        {
            // Define automaticamente 0 para P1 e 1 para P2
            playerIndex = playerInput.playerIndex;

            moveAction = playerInput.actions["Move"];
            jumpAction = playerInput.actions["Jump"];
            runAction = playerInput.actions["Run"];
            lightAttackAction = playerInput.actions["LightAttack"];
            heavyAttackAction = playerInput.actions["HeavyAttack"];
            specialAttackAction = playerInput.actions["SpecialAttack"];
     
            // Trava o Controle 1 (índice 0) no P1 e o Controle 2 (índice 1) no P2
            if (Gamepad.all.Count > playerIndex)
            {
                playerInput.SwitchCurrentControlScheme("Gamepad", Gamepad.all[playerIndex]);
            }
            else if (Keyboard.current != null)
            {
                // Fallback para teclado caso tenha 2 players na cena mas só 1 controle plugado
                playerInput.SwitchCurrentControlScheme("Keyboard", Keyboard.current);
            }
        }
        
        // tomara que ele não puxe na ordem errada, não tem start :D

        // Puxa o HUD exato baseado no playerIndex (0 = P1, 1 = P2)
        if (hud == null && HUDManager.Instance != null)
        {
            hud = HUDManager.Instance.GetHUDForPlayer(playerIndex);
        }
        // Preenche o HUD com os dados do personagem escolhido
        if (hud != null)
        {
            hud.SetCharacterInfo(characterName, characterPortrait);
            hud.UpdateHealthBar(currentHealth, maxHealth);
            hud.UpdateManaBar(currentMana, maxMana);
        }

        // Registra o jogador no placar das coroas
        MatchScoreManager.Instance?.RegisterPlayer(this); // setta qual o player no MatchScoreManager (pra pontuar)
    }

    protected override BaseState GetInitialState() //aqui é o método que vai retornar o estado inicial do player, que no caso é o estado de idle. Esse comentário é a continuação do comentário do "GetInitialState" que tá lá no StateMachine.cs.
    {
        return idleState;
    }

    // funções da FSM dos players

    public void isGroundedCheck() // função pra checar se o player tá no chão ou não, que vai ser usada no UpdateLogic() do idleState e do moveState.
    {
        RaycastHit2D hit = Physics2D.Raycast(playerSpriteObj.position, Vector2.down, groundCheckDistance, groundLayer);
        isGrounded = hit.collider != null; // se o raycast colidir com algum objeto do layer "groundLayer", o player tá no chão, então a variável isGrounded recebe true, caso contrário, recebe false.
    }

    public void fallingGravity()
    {
        verticalVelocity -= gravity * Time.deltaTime; // aplica a gravidade na velocidade vertical

        Vector3 position = playerSpriteObj.localPosition; // pega a posição local do sprite do player
        position.y += verticalVelocity * Time.deltaTime; // atualiza a posição vertical com a velocidade
        playerSpriteObj.localPosition = position; // aplica a nova posição ao sprite do player
    }

    private void OnDrawGizmos()
    {
        // desenha uma linha no editor do Unity pra mostrar a distância que o raycast vai percorrer pra checar se o player tá no chão ou não
        Gizmos.color = Color.red;
        Gizmos.DrawLine(playerSpriteObj.position, playerSpriteObj.position + Vector3.down * groundCheckDistance);

        // -----------------------------
        
        // mostrando as colisões e talz ( pra ver onde o golpe pega )
        if (playerSpriteObj != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(playerSpriteObj.position, playerSpriteObj.position + Vector3.down * groundCheckDistance);
        }

        if (playerShadowObj != null)
        {
            float dir = transform.localScale.x >= 0f ? 1f : -1f;
            Vector3 boxCenter = playerShadowObj.position + new Vector3((playerAttackRadius * 0.5f) * dir, 0f, 0f);
            Vector3 boxSize = new Vector3(playerAttackRadius, shadowLineTolerance * 2f, 0.1f);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(boxCenter, boxSize);
        }
    }

    // funções do scoreboard:

    public void AddKill()
    {
        kills++;
        MatchScoreManager.Instance?.RecalculateLeadership();
    }

    public void AddDeath()
    {
        deaths++;
        MatchScoreManager.Instance?.RecalculateLeadership();
    }

    public void RegisterCombo(int currentCombo)
    {
        if (currentCombo > maxCombo)
        {
            maxCombo = currentCombo;
            MatchScoreManager.Instance?.RecalculateLeadership();
        }
    }

    //

    private void OnEnable()
    {
        if (lightAttackAction != null) lightAttackAction.performed += OnLightAttack;
        if (heavyAttackAction != null) heavyAttackAction.performed += OnHeavyAttack;
        if (specialAttackAction != null) specialAttackAction.performed += OnSpecialAttack;
    }

    private void OnDisable()
    {
        if (lightAttackAction != null) lightAttackAction.performed -= OnLightAttack;
        if (heavyAttackAction != null) heavyAttackAction.performed -= OnHeavyAttack;
        if (specialAttackAction != null) specialAttackAction.performed -= OnSpecialAttack;
    }

    private void OnLightAttack(InputAction.CallbackContext ctx) => inputBuffer.RegisterInput("Light");
    private void OnHeavyAttack(InputAction.CallbackContext ctx) => inputBuffer.RegisterInput("Heavy");
    private void OnSpecialAttack(InputAction.CallbackContext ctx) => inputBuffer.RegisterInput("Special");

}
