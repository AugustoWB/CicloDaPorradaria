using UnityEngine;

public class attackState : BaseState
{
    private playerSM _playerSm;

    private int _comboStep = 0;// 1 = Fraco 1, 2 = Fraco 2, 3 = Fraco 3, 4 = Forte
    private float _attackTimer = 0f;// Tempo restante do golpe atual
    private float _attackDuration = 0.4f;// Duração de cada golpe
    private bool _nextAttackQueued = false;
    private bool _damageApplied = false;
    private bool _missLogged = false;

    public attackState(playerSM stateMachine) : base("Attack", stateMachine)
    {
        _playerSm = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();

        // Como está na camada Movement, já garantimos que ele pare de deslizar ao entrar
        _playerSm.rigidBody.linearVelocity = Vector2.zero;

        if (_playerSm.inputBuffer.HasRecentInput("Heavy"))
        {
            StartHeavyAttack();
        }
        else if (_playerSm.inputBuffer.HasRecentInput("Light"))
        {
            StartLightAttack(1);
        }
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        _attackTimer -= Time.deltaTime;
        if (!_damageApplied && _attackTimer > 0f)
            ApplyPlayerAttack();

        // Verifica se o jogador apertou o próximo botão enquanto o golpe atual acontece
        if (!_nextAttackQueued)
        {
            if (_comboStep == 1 && _playerSm.inputBuffer.CheckSequence("Light-Light"))
            {
                _nextAttackQueued = true;
            }
            else if (_comboStep == 2 && _playerSm.inputBuffer.CheckSequence("Light-Light-Light"))
            {
                _nextAttackQueued = true;
            }
        }

        // Quando o tempo do golpe atual acaba:
        if (_attackTimer <= 0f)
        {
            if (!_damageApplied && !_missLogged)
            {
                Debug.Log($"[Player Attack] {_playerSm.attackDamage} de dano: nenhum inimigo no alcance.");
                _missLogged = true;
            }

            if (_nextAttackQueued)
            {
                if (_comboStep == 1) StartLightAttack(2);
                else if (_comboStep == 2) StartLightAttack(3);
            }
            else
            {
                // Volta para o Idle na camada Movement!
                stateMachine.ChangeState(_playerSm.idleState, StateLayer.Movement);
            }
        }
    }

    private void StartLightAttack(int step)
    {
        _comboStep = step;
        _nextAttackQueued = false;
        _attackTimer = _attackDuration;
        _damageApplied = false;
        _missLogged = false;

        if (step == 1)
        {
            _playerSm.attackDamage = 10f;
            Debug.Log("Combo: Ataque Fraco 1");
        }
        else if (step == 2)
        {
            _playerSm.attackDamage = 12f;
            Debug.Log("Combo: Ataque Fraco 2");
        }
        else if (step == 3)
        {
            _playerSm.attackDamage = 20f;
            Debug.Log("Combo: Ataque Fraco 3 (Finisher!)");
            _playerSm.inputBuffer.ClearBuffer(); // Limpa no 3º golpe para não reiniciar o combo
        }

        ApplyPlayerAttack();
    }

    private void StartHeavyAttack()
    {
        _comboStep = 4;
        _nextAttackQueued = false;
        _attackTimer = 0.6f;
        _playerSm.attackDamage = 30f;
        _damageApplied = false;
        _missLogged = false;
        ApplyPlayerAttack();

        Debug.Log("Ataque Forte Único!");
        _playerSm.inputBuffer.ClearBuffer();
    }

    private void ApplyPlayerAttack()
    {
        if (_damageApplied)
            return;

        float direction = _playerSm.transform.localScale.x >= 0f ? 1f : -1f;
        Collider2D playerCollider = _playerSm.GetComponent<Collider2D>();
        Vector2 playerCenter = playerCollider != null
            ? playerCollider.bounds.center
            : _playerSm.transform.position;
        Vector2 attackPoint = playerCenter + Vector2.right * direction * _playerSm.playerAttackRadius * 0.65f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint, _playerSm.playerAttackRadius);

        foreach (Collider2D hit in hits)
        {
            enemySM enemy = hit.GetComponentInParent<enemySM>();
            if (enemy != null && !enemy.isDead)
            {
                _damageApplied = true;
                Debug.Log($"[Player Attack] Acertou {enemy.name} com {_playerSm.attackDamage} de dano.");
                enemy.TakeDamage(_playerSm.attackDamage);
                return;
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
        _comboStep = 0;
        _nextAttackQueued = false;
        _damageApplied = false;
        _missLogged = false;

        // ESSENCIAL: Limpa qualquer input sobrando antes de voltar para o IdleState,
        // evitando que o IdleState leia o golpe antigo e entre em loop!
        _playerSm.inputBuffer.ClearBuffer();
    }
}