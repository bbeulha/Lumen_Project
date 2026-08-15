using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public static int finalPlayerLevel = 1;

    [Header("레벨 및 경험치 설정")]
    public int currentLevel = 1;
    public int currentXP = 0;
    public int baseXP = 10;
    public float xpGrowthRate = 1.5f;

    [Header("UI 연결")]
    public Slider xpSlider;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI xpText;

    [Tooltip("VR_SkillCanvas 또는 CardGroup 아무거나 넣어도 알아서 작동합니다!")]
    public GameObject skillSelectionUI;

    private int nextLevelXP;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        CalculateNextLevelXP();
        UpdateUI();
        if (skillSelectionUI != null) skillSelectionUI.SetActive(false);

        finalPlayerLevel = currentLevel;
    }

    void CalculateNextLevelXP()
    {
        nextLevelXP = Mathf.RoundToInt(baseXP * Mathf.Pow(xpGrowthRate, currentLevel - 1));
        if (xpSlider != null) xpSlider.maxValue = nextLevelXP;
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        // 레벨업 조건을 모두 계산한 후...
        while (currentXP >= nextLevelXP)
        {
            currentXP -= nextLevelXP;
            LevelUp();
        }

        // ⭐ 무조건 모든 계산이 끝난 '마지막'에 UI를 갱신해야 게이지 바가 정상 작동합니다!
        UpdateUI();
    }

    void LevelUp()
    {
        currentLevel++;
        CalculateNextLevelXP();

        finalPlayerLevel = currentLevel;

        Debug.Log("🎉 레벨업! 현재 레벨: " + currentLevel + " / Static 저장 완료: " + finalPlayerLevel);

        Time.timeScale = 0f;
        if (skillSelectionUI != null)
        {
            skillSelectionUI.SetActive(true);

            // ⭐ 방어 코드: 부모나 자식 어디에 붙어있든 SkillUIManager를 무조건 찾아냅니다!
            SkillUIManager uiManager = skillSelectionUI.GetComponent<SkillUIManager>();
            if (uiManager == null) uiManager = skillSelectionUI.GetComponentInParent<SkillUIManager>();
            if (uiManager == null) uiManager = skillSelectionUI.GetComponentInChildren<SkillUIManager>();

            if (uiManager != null)
            {
                uiManager.RollRandomSkills(); // 랜덤 카드 섞기 무조건 실행!
            }
            else
            {
                Debug.LogError("🚨 SkillUIManager 스크립트를 찾을 수 없습니다!");
            }
        }
    }

    public void UpdateUI()
    {
        if (xpSlider != null)
        {
            xpSlider.maxValue = nextLevelXP;
            xpSlider.value = currentXP;
        }
        if (levelText != null) levelText.text = "Lv." + currentLevel;
        if (xpText != null) xpText.text = currentXP + " / " + nextLevelXP;
    }
}