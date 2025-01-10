using UnityEngine;
using UnityEngine.UIElements;

public class HealthManager : MonoBehaviour
{
    public VisualElement playerBarFull;
    public VisualElement bossBarFull;
    private readonly float playerMaxHealth = 100f;
    private readonly float bossMaxHealth = 100f;
    private readonly float playerHealthSize = 75f;
    private readonly float bossHealthSize = 77f;
    private float playerCurrentHealth;
    private float bossCurrentHealth;

    private void Start()
    {
        playerCurrentHealth = playerMaxHealth;
        bossCurrentHealth = bossMaxHealth;

        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        playerBarFull = root.Q<VisualElement>("PlayerHealth");
        bossBarFull = root.Q<VisualElement>("BossHealth");
    }

    public void TakeDamage(bool isPlayer, float damage)
    {
        if (isPlayer) 
        {
            playerCurrentHealth -= damage;
            UpdatePlayerHealthBar();
        }
        else 
        {
            bossCurrentHealth -= damage;
            UpdateBossHealthBar();
        }
        
    }

    private void UpdatePlayerHealthBar()
    {
        float playerHealthPercentage = playerCurrentHealth / playerMaxHealth;
        playerBarFull.style.width = new Length(playerHealthPercentage * playerHealthSize, LengthUnit.Percent);
    }

    private void UpdateBossHealthBar()
    {
        float bossHealthPercentage = bossCurrentHealth / bossMaxHealth;
        bossBarFull.style.width = new Length(bossHealthPercentage * bossHealthSize, LengthUnit.Percent);
    }
}