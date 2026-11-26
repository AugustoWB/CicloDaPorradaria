using System.Collections.Generic;
using UnityEngine;

public class attackState : BaseState
{
    private playerSM _playerSm;

    private int _comboStep = 0; // 1 = Fraco 1, 2 = Fraco 2, 3 = Fraco 3, 4 = Forte
    private float _attackTimer = 0f;
    private float _attackDuration = 0.4f;
    private bool _nextAttackQueued = false;
    private bool _damageApplied = false;
    private bool _missLogged = false;

    // Guarda quem já levou dano neste golpe específico (permite acertar vários inimigos alinhados)
    private HashSet<enemySM> _hitEnemies = new HashSet<enemySM>();

    public attackState(playerSM stateMachine) : base("Attack", stateMachine)
    {
        _playerSm = stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        _playerSm.rigidBody.linearVelocity = Vector2.zero;

        if (_playerSm.inputBuffer.HasRecentInput("Heavy"))
            StartHeavyAttack();
        else if (_playerSm.inputBuffer.HasRecentInput("Light"))
            StartLightAttack(1);
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        _attackTimer -= Time.deltaTime;
        if (_attackTimer > 0f)
            ApplyPlayerAttack();

        if (!_nextAttackQueued)
        {
            if (_comboStep == 1 && _playerSm.inputBuffer.CheckSequence("Light-Light"))
                _nextAttackQueued = true;
            else if (_comboStep == 2 && _playerSm.inputBuffer.CheckSequence("Light-Light-Light"))
                _nextAttackQueued = true;
        }

        if (_attackTimer <= 0f)
        {
            if (!_damageApplied && !_missLogged)
            {
                Debug.Log($"[Player Attack] {_playerSm.attackDamage} de dano: nenhum inimigo alinhado.");
                _missLogged = true;
            }

            if (_nextAttackQueued)
            {
                if (_comboStep == 1) StartLightAttack(2);
                else if (_comboStep == 2) StartLightAttack(3);
            }
            else
            {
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
        _hitEnemies.Clear();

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
            _playerSm.inputBuffer.ClearBuffer();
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
        _hitEnemies.Clear();

        Debug.Log("Ataque Forte Único!");
        _playerSm.inputBuffer.ClearBuffer();
        ApplyPlayerAttack();
    }

    private void ApplyPlayerAttack()
    {
        float direction = _playerSm.transform.localScale.x >= 0f ? 1f : -1f;

        Vector2 playerShadowPos = _playerSm.playerShadowObj != null
            ? (Vector2)_playerSm.playerShadowObj.position
            : (Vector2)_playerSm.transform.position;

        // Busca colisores próximos à sombra do player
        Vector2 searchCenter = playerShadowPos + Vector2.right * direction * (_playerSm.playerAttackRadius * 0.5f);
        Collider2D[] hits = _playerSm.enemyLayer.value != 0
            ? Physics2D.OverlapCircleAll(searchCenter, _playerSm.playerAttackRadius + 1f, _playerSm.enemyLayer)
            : Physics2D.OverlapCircleAll(searchCenter, _playerSm.playerAttackRadius + 1f);

        foreach (Collider2D hit in hits)
        {
            enemySM enemy = hit.GetComponentInParent<enemySM>();
            if (enemy == null || enemy.isDead || _hitEnemies.Contains(enemy))
                continue;

            Vector2 enemyShadowPos = enemy.shadowObj != null
                ? (Vector2)enemy.shadowObj.position
                : (Vector2)enemy.transform.position;

            // 1. Checa se as sombras estão na mesma linha (eixo Y)
            float shadowYDiff = Mathf.Abs(playerShadowPos.y - enemyShadowPos.y);
            if (shadowYDiff > _playerSm.shadowLineTolerance)
                continue;

            // 2. Checa se o inimigo está à frente do player e dentro do alcance (eixo X)
            float forwardDistance = (enemyShadowPos.x - playerShadowPos.x) * direction;
            if (forwardDistance < -0.25f || forwardDistance > _playerSm.playerAttackRadius)
                continue;

            // Golpe válido!
            _hitEnemies.Add(enemy);
            _damageApplied = true;

            Debug.Log($"[Player Attack] Acertou {enemy.name} com {_playerSm.attackDamage} de dano.");
            enemy.TakeDamage(_playerSm.attackDamage);

            if (enemy.health <= 0f)
                _playerSm.AddKill();
        }
    }

    public override void Exit()
    {
        base.Exit();
        _comboStep = 0;
        _nextAttackQueued = false;
        _damageApplied = false;
        _missLogged = false;
        _hitEnemies.Clear();
        _playerSm.inputBuffer.ClearBuffer();
    }
}