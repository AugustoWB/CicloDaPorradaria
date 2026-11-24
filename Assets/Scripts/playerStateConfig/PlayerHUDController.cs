using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUDController : MonoBehaviour
{
    [Header("Elementos da UI")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Image portraitImage;
    [SerializeField] private Image healthFillImage;
    [SerializeField] private Image manaFillImage;
    [SerializeField] private Image xpFillImage;

    [Header("Ícones de Liderança (Coroas)")]
    [SerializeField] private GameObject killsCrownIcon;
    [SerializeField] private GameObject deathsCrownIcon;
    [SerializeField] private GameObject comboCrownIcon;


    public void UpdateLeadershipCrowns(bool leadsKills, bool leadsLeastDeaths, bool leadsMaxCombo)
    {
        if (killsCrownIcon != null) killsCrownIcon.SetActive(leadsKills);
        if (deathsCrownIcon != null) deathsCrownIcon.SetActive(leadsLeastDeaths);
        if (comboCrownIcon != null) comboCrownIcon.SetActive(leadsMaxCombo);
    }

    
    // Atualiza o nome e o retrato na tela
    public void SetCharacterInfo(string characterName, Sprite portrait)
    {
        nameText.text = characterName;
        if (portrait != null)
        {
            portraitImage.sprite = portrait;
        }
    }

    // Atualiza o preenchimento da barra de vida (0.0 a 1.0)
    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        healthFillImage.fillAmount = Mathf.Clamp01(currentHealth / maxHealth);
    }

    // mesma coisa só que pra Mana
    public void UpdateManaBar(float currentMana, float maxMana)
    {
        manaFillImage.fillAmount = Mathf.Clamp01(currentMana / maxMana);
    }

    public void UpdateXPBar(float currentXP, float maxXP)
    {
        if (xpFillImage != null)
        {
            xpFillImage.fillAmount = Mathf.Clamp01(currentXP / maxXP);
        }
    }
}