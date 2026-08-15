using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // ⭐ UI(Slider 체력바) 제어를 위해 필수!

public class PlayerHealth : MonoBehaviour
{
    [Header("체력 설정")]
    public int maxHealth = 100;
    public int currentHealth;

    // 방패가 켜져 있는지 확인하는 변수 (주희님 원본!)
    [Header("방패 상태")]
    public bool isShieldActive = false;

    [Header("UI 체력바")]
    [Tooltip("CenterEyeAnchor 아래에 있는 내 HP_Canvas의 Slider를 넣어주세요!")]
    public Slider playerHpSlider;

    [Header("빈사 상태 경고 화면")]
    public UnityEngine.UI.Image redScreenImage;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isShieldActive)
        {
            Debug.Log("🛡️ 방어 성공! 방패로 공격을 막아냈습니다!");
            return;
        }

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthUI();

        DamageFeedback feedback = FindObjectOfType<DamageFeedback>();
        if (feedback != null) feedback.PlayHitEffect();

        Debug.Log("⚠️ 으악! 데미지를 입었습니다. 현재 체력: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // ⭐ 레벨업 스킬 등으로 체력을 회복하거나 최대 체력이 늘어났을 때 호출!
    public void Heal(int amount)
    {
        currentHealth += amount;

        // 최대 체력(maxHealth)보다 더 많이 회복되지 않도록 제한!
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        // ⭐ 핵심: 최대 체력이 늘어났을 수도 있으니 UI 게이지를 통째로 갱신!
        UpdateHealthUI();

        Debug.Log("💖 체력 회복/적용! 현재 체력: " + currentHealth + "/" + maxHealth);
    }

    // UI 갱신을 한곳에서 안전하게 처리하는 전용 함수
    public void UpdateHealthUI()
    {
        if (playerHpSlider != null)
        {
            playerHpSlider.maxValue = maxHealth;
            playerHpSlider.value = currentHealth;
        }

        // ⭐ [핵심 추가] 체력이 30% 이하로 떨어지면, 체력이 낮을수록 화면이 더 붉게 물듭니다!
        if (redScreenImage != null)
        {
            float healthPercent = (float)currentHealth / maxHealth;
            if (healthPercent <= 0.3f)
            {
                // 체력 30% ~ 0% 구간에서 투명도를 0.0 ~ 0.5까지 부드럽게 올림
                float alpha = Mathf.Lerp(0.5f, 0f, healthPercent / 0.3f);
                redScreenImage.color = new Color(1f, 0f, 0f, alpha);
            }
            else
            {
                redScreenImage.color = new Color(1f, 0f, 0f, 0f); // 30% 초과면 정상(투명)
            }
        }
    }

    void Die()
    {
        Debug.Log("💀 플레이어 사망! 게임 오버 씬으로 이동합니다.");

        if (LevelManager.Instance != null)
        {
            LevelManager.finalPlayerLevel = LevelManager.Instance.currentLevel;
        }
        else
        {
            LevelManager.finalPlayerLevel = 1;
        }

        Debug.Log("🚀 씬 이동 전 최종 확인된 플레이어 레벨: Lv." + LevelManager.finalPlayerLevel);

        // 이제 안심하고 게임 오버 씬으로 넘어갑니다!
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOverScene");
    }
}