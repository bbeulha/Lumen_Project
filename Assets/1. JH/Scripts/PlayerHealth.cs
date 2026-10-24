using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("체력 설정")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("방패 상태")]
    public bool isShieldActive = false;

    // ⭐ 새로 추가된 무적 관련 변수들
    [Header("다굴 방지 (무적 시간)")]
    [Tooltip("한 대 맞으면 몇 초간 데미지를 무시할지 설정")]
    public float invincibilityDuration = 1.0f; // 1초 동안 추가 피격 무시
    private bool isInvincible = false;         // 현재 무적 상태인지 체크하는 플래그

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
            Debug.Log("방어 성공!");
            return;
        }

        // ⭐ 핵심: 무적 상태라면 데미지를 완전히 무시하고 함수 종료!
        if (isInvincible)
        {
            Debug.Log("💫 무적 시간! 연속 피격 방어됨!");
            return;
        }

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthUI();

        DamageFeedback feedback = FindObjectOfType<DamageFeedback>();
        if (feedback != null) feedback.PlayHitEffect();

        Debug.Log("데미지를 입었습니다. 현재 체력: " + currentHealth);

        // ⭐ 한 대 맞았으니 무적 상태로 돌입하는 코루틴 시작!
        StartCoroutine(InvincibilityRoutine());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // ⭐ 새로 추가된 무적 타이머 코루틴
    IEnumerator InvincibilityRoutine()
    {
        isInvincible = true; // 무적 상태 ON

        yield return new WaitForSeconds(invincibilityDuration); // 설정한 시간(1초)만큼 대기

        isInvincible = false; // 무적 상태 OFF (다시 맞을 수 있음)
    }

    // 레벨업 스킬 등으로 체력을 회복하거나 최대 체력이 늘어났을 때 호출!
    public void Heal(int amount)
    {
        currentHealth += amount;

        // 최대 체력(maxHealth)보다 더 많이 회복되지 않도록 제한
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        // 핵심: 최대 체력이 늘어났을 수도 있으니 UI 게이지를 통째로 갱신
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

        // 체력이 30% 이하로 떨어지면, 체력이 낮을수록 화면이 더 붉게 물듭니다.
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

    // 상단 변수 선언부에 사망 확인용 플래그 추가
    private bool isDead = false;

    void Die()
    {
        // ⭐ 이미 죽은 상태라면 이 함수를 두 번 다시 실행하지 않고 즉시 종료!
        if (isDead) return;
        isDead = true;

        Debug.Log("플레이어 사망. 게임 오버 씬으로 이동합니다.");

        if (LevelManager.Instance != null)
        {
            LevelManager.finalPlayerLevel = LevelManager.Instance.currentLevel;
        }
        else
        {
            LevelManager.finalPlayerLevel = 1;
        }

        if (SoundManager.Instance != null && SoundManager.Instance.gameOverBgm != null)
        {
            SoundManager.Instance.ForcePlayBGM(SoundManager.Instance.gameOverBgm);
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene("GameOverScene");
    }
}