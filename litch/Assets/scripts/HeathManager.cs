using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class HealthManager : MonoBehaviour
{
    public VisualElement playerBarFull;
    public VisualElement bossBarFull;
    public VisualElement BloodFlash;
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
        BloodFlash = root.Q<VisualElement>("BloodFlash");
    }

    public void TakeDamage(bool isPlayer, float damage)
    {
        if (isPlayer) 
        {
            playerCurrentHealth -= damage;
            UpdatePlayerHealthBar();
            FlashRed();
        }
        else 
        {
            bossCurrentHealth -= damage;
            UpdateBossHealthBar();
        }
    }

    private void FlashRed()
    {
        BloodFlash.style.opacity = 0.5f;
        StopCoroutine(ResetBloodFlash());
        StartCoroutine(ResetBloodFlash());
    }

    private IEnumerator ResetBloodFlash()
    {
        yield return new WaitForSeconds(0.5f);
        while (BloodFlash.style.opacity.value > 0f)
        {
            BloodFlash.style.opacity = BloodFlash.style.opacity.value - 0.01f;
            yield return new WaitForSeconds(0.01f);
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