using UnityEngine;

public class idleState : BaseState
{
    private playerSM _playerSM; // referência para a máquina de estados do player, que é passada como parâmetro no construtor do estado de idle
    private float horizontalInput; // variável pra armazenar o input horizontal do player, que é usado pra verificar se o player tá se movendo ou não
    private float verticalInput; // variável pra armazenar o input vertical do player, que é usado pra verificar se o player tá se movendo ou não

    // construtor pra inicializar o estado de idle. Ele recebe o stateMachine como parâmetro e chama o construtor da classe base com o nome do estado "Idle" e a stateMachine
    // O construtor é usado para criar uma instância do estado de idle e associá-lo à máquina de estados.
    public idleState(playerSM stateMachine) : base("Idle", stateMachine)
    {
        _playerSM = stateMachine; // armazena a referência para a máquina de estados do player, que é passada como parâmetro no construtor do estado de idle. Para poder acessar os outros estados do player (como o moveState) a partir do estado de idle.
    }

    public override void Enter()
    {
        // garante que o jogador não vai deslizar quando entrar no estado de idle, zerando a velocidade do rigidbody do player. 
        _playerSM.rigidBody.linearVelocity = Vector3.zero;
        // eu quebrei a cabeça pra entender pq estava deslizando e no fim é porque ele trocava pro idle e o rigidbody ainda tava com a velocidade do moveState, então ele continuava deslizando.
        // 

        base.Enter(); // chama o método Enter() da classe base, que é responsável por executar a lógica de entrada do estado de idle.
        horizontalInput = 0f; // zera o input horizontal do player, pra ele não ficar se movendo enquanto tá no estado de idle
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        Vector2 moveInput = _playerSM.moveAction.ReadValue<Vector2>();
        horizontalInput = moveInput.x;
        verticalInput = moveInput.y;

        if (Input.GetKeyDown(KeyCode.E)) // tirar isso dps KKKKKKKKKK (ia ser engraçado deixar)
        {
            _playerSM.currentHealth -= 1;
            _playerSM.currentMana -= 1;
            _playerSM.hud.UpdateHealthBar(_playerSM.currentHealth, _playerSM.maxHealth);
            _playerSM.hud.UpdateManaBar(_playerSM.currentMana, _playerSM.maxMana);
            _playerSM.AddDeath();
            _playerSM.AddKill();
            _playerSM.RegisterCombo(66);
        }

        //inicio da lógica de transição de estados: #################

        // eu passei um bom tempo tentando entender porque o player não se mexia ao apertar as teclas de movimento para cima e para baixo. No fim, descobri que o problema era aqui no idleState. eu não estava gerenciando corretamente a troca para o estado de move.
        if (Mathf.Abs(horizontalInput) > Mathf.Epsilon || Mathf.Abs(verticalInput) > Mathf.Epsilon) // essa maluquice de Mathf.Epsilon é pra evitar que o player fique se movendo quando o input for muito pequeno (tipo 0.0001), que é o que acontece quando o player tá parado e o input do teclado ou do controle tá meio "solto". Acredito que deve ajudar quando tem drift no controle também
            stateMachine.ChangeState(_playerSM.moveState, StateLayer.Movement); // se o input horizontal for maior que 0.0001, muda pro estado de move.

        // checagem se o sprite está encostando na sombra, se não estiver, muda pro estado de falling.
        if (_playerSM.playerSpriteObj.localPosition.y > _playerSM.playerShadowObj.localPosition.y && !_playerSM.isGrounded && !_playerSM.isJumping)
        {
            stateMachine.ChangeState(_playerSM.fallingState, StateLayer.Vertical);
        }


        if (_playerSM.jumpAction.WasPressedThisFrame() && _playerSM.isGrounded) // se o player apertar o botão de pulo, muda pro estado de jump.
        {
            stateMachine.ChangeState(_playerSM.jumpState, StateLayer.Vertical);
        }

        //fim da lógica de transição de estados: #################

        // checagem de combate:
        if (_playerSM.inputBuffer.HasRecentInput("Light") || _playerSM.inputBuffer.HasRecentInput("Heavy"))
        {
            stateMachine.ChangeState(_playerSM.attackState, StateLayer.Movement);
        }

    }

    public override void UpdatePhysics()
    {
        base.UpdatePhysics();
        _playerSM.isGroundedCheck(); // chama a função que checa se o player tá no chão ou não, que vai ser usada pra mudar pro estado de falling caso o player não esteja no chão.
    }
}
