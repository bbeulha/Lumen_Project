using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    public int currentExp = 0;
    public int expToLevelUp = 100;
    public int currentLevel = 1;

    // 띄워줄 전체 스킬 UI 캔버스
    public GameObject skillSelectionUI;

    public void AddExperience(int amount)
    {
        currentExp += amount;
        if (currentExp >= expToLevelUp)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        currentExp -= expToLevelUp;
        currentLevel++;
        expToLevelUp += 50;

        if (skillSelectionUI != null)
        {
            // 1. 스킬 UI 창을 눈앞에 켭니다.
            skillSelectionUI.SetActive(true);

            // 2. 스킬 UI 매니저에게 "스킬 3개 랜덤으로 뽑아줘!" 라고 명령합니다.
            SkillUIManager uiManager = skillSelectionUI.GetComponent<SkillUIManager>();
            if (uiManager != null)
            {
                uiManager.RollRandomSkills();
            }

            // 3. 게임 세상의 시간을 완전히 멈춥니다! (적 이동, 총알 등 전부 정지)
            Time.timeScale = 0f;
            Debug.Log("레벨 업! 시간이 멈추고 스킬 카드가 나타납니다.");
        }
    }
}