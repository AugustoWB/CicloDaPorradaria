using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float damageCooldown = 0.25f;

    private float currentHealth;
    private float nextDamageTime;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead { get; private set; }

    private void Awake()
    {
        currentHealth = maxHealth;

        playerSM playerStateMachine = GetComponent<playerSM>();
        if (playerStateMachine != null && playerStateMachine.currentHealth > 0f)
        {
            currentHealth = playerStateMachine.currentHealth;
        }
    }

    public void TakeDamage(float damageAmount)
    {
        if (IsDead || damageAmount <= 0f || Time.time < nextDamageTime)
            return;

        nextDamageTime = Time.time + damageCooldown;
        currentHealth = Mathf.Max(0f, currentHealth - damageAmount);
        

        playerSM playerStateMachine = GetComponent<playerSM>();
        if (playerStateMachine != null){
            playerStateMachine.currentHealth = currentHealth;
            playerStateMachine.hud?.UpdateHealthBar(currentHealth, maxHealth);
        }

        Debug.Log($"{name} tomou {damageAmount} de dano. Vida: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0f)
        {
            IsDead = true;
            Debug.Log($"{name} morreu.");
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        playerSM playerStateMachine = GetComponent<playerSM>();
        if (playerStateMachine != null){
            playerStateMachine.currentHealth = currentHealth;
            playerStateMachine.hud?.UpdateHealthBar(currentHealth, maxHealth);
        }
}}
