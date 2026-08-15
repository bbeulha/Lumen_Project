using UnityEngine;
using System.Collections.Generic;

public class SkillUIManager : MonoBehaviour
{
    public SkillCardButton[] skillCards = new SkillCardButton[3];
    public Dictionary<SkillCardButton.UpgradeType, int> skillLevels = new Dictionary<SkillCardButton.UpgradeType, int>();

    private List<SkillCardButton.UpgradeType> allAvailableSkills = new List<SkillCardButton.UpgradeType>()
    {
        SkillCardButton.UpgradeType.LaserDamage,
        SkillCardButton.UpgradeType.LaserThickness,
        SkillCardButton.UpgradeType.BladeDamage,
        SkillCardButton.UpgradeType.HealthRestore,
        SkillCardButton.UpgradeType.MaxHealthUp,
        SkillCardButton.UpgradeType.ShieldSizeUp
    };

    void Awake()
    {
        InitializeSkillLevels();
    }

    private void InitializeSkillLevels()
    {
        foreach (var skill in allAvailableSkills)
        {
            if (!skillLevels.ContainsKey(skill)) skillLevels[skill] = 0;
        }
    }

    public void RollRandomSkills()
    {
        if (skillLevels.Count == 0) InitializeSkillLevels();

        List<SkillCardButton.UpgradeType> deck = new List<SkillCardButton.UpgradeType>(allAvailableSkills);

        // 안전한 무작위 셔플 (매번 다른 스킬이 뜨도록 보장)
        for (int i = 0; i < deck.Count; i++)
        {
            SkillCardButton.UpgradeType temp = deck[i];
            int randomIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }

        for (int i = 0; i < skillCards.Length; i++)
        {
            SkillCardButton.UpgradeType pickedSkill = deck[i];
            int currentLv = skillLevels[pickedSkill];
            skillCards[i].SetupCard(pickedSkill, currentLv + 1);
        }
    }

    // ⭐ 카드가 선택되면 레벨을 올리고 '창 닫기'까지 완벽하게 직접 처리합니다!
    public void SelectSkillAndClose(SkillCardButton.UpgradeType type)
    {
        if (skillLevels.ContainsKey(type)) skillLevels[type]++;
        else skillLevels[type] = 1;

        Debug.Log(type + " 스킬 선택됨! 현재 레벨: Lv." + skillLevels[type]);

        // 1. 시간 정상화
        Time.timeScale = 1f;

        // 2. 창 확실하게 닫기 (최상위 캔버스 또는 현재 오브젝트를 찾아 끔)
        Canvas parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null) parentCanvas.gameObject.SetActive(false);
        else gameObject.SetActive(false);
    }
}