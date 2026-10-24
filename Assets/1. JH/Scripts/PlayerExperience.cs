using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    public int currentExp = 0;
    public int expToLevelUp = 100;
    public int currentLevel = 1;

    public GameObject skillSelectionUI;

    [Header("플레이어 시선 추적")]
    public Transform playerHead;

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
            skillSelectionUI.SetActive(true);

            if (playerHead != null)
            {
                // 플레이어 눈앞 1.2m 위치로 강제 소환
                Vector3 spawnPos = playerHead.position + playerHead.forward * 1.2f;
                skillSelectionUI.transform.position = spawnPos;

                // 스킬창이 눕지 않고 반듯하게 서서 플레이어를 바라보게 회전
                Vector3 directionToCamera = skillSelectionUI.transform.position - playerHead.position;
                directionToCamera.y = 0;
                skillSelectionUI.transform.rotation = Quaternion.LookRotation(directionToCamera);

                Debug.Log("스킬창 시선 동기화 완료!");
            }
            else
            {
                Debug.LogError("playerHead가 연결되지 않았습니다! 인스펙터를 확인하세요.");
            }

            SkillUIManager uiManager = skillSelectionUI.GetComponent<SkillUIManager>();
            if (uiManager != null)
            {
                uiManager.RollRandomSkills();
            }

            Time.timeScale = 0f;
        }
    }
}