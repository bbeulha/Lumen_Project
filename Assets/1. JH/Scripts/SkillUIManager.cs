using UnityEngine;
using System.Collections.Generic;

public class SkillUIManager : MonoBehaviour
{
    [Header("References")]
    public Transform playerEye;              // 플레이어 눈(CenterEyeAnchor)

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

    // ⭐ 스킬창이 켜지는 순간(SetActive(true)가 되는 순간) 무조건 실행됩니다!
    void OnEnable()
    {
        MoveToPlayerFront();
    }

    // 플레이어 눈앞 1.5m 위치로 이동시키는 함수
    public void MoveToPlayerFront()
    {
        if (playerEye == null)
        {
            GameObject foundEye = GameObject.Find("CenterEyeAnchor");
            if (foundEye != null) playerEye = foundEye.transform;
            else if (Camera.main != null) playerEye = Camera.main.transform;
        }

        if (playerEye != null)
        {
            // 1. 거리를 1.5f에서 0.7f로 줄여서 손이 닿게 가까이 배치
            Vector3 spawnPosition = playerEye.position + playerEye.forward * 0.7f;

            // 2. 높이를 눈높이보다 살짝 아래(가슴~배 위치)로 내려서 포크하기 편하게 조절
            spawnPosition.y = playerEye.position.y - 0.15f;

            transform.position = spawnPosition;
            transform.rotation = Quaternion.LookRotation(transform.position - playerEye.position);
        }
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
        // 스킬 셔플 및 카드 세팅
        if (skillLevels.Count == 0) InitializeSkillLevels();

        List<SkillCardButton.UpgradeType> deck = new List<SkillCardButton.UpgradeType>(allAvailableSkills);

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

    // 카드가 선택되면 레벨을 올리고 스킬 창 닫기
    public void SelectSkillAndClose(SkillCardButton.UpgradeType type)
    {
        if (skillLevels.ContainsKey(type)) skillLevels[type]++;
        else skillLevels[type] = 1;

        Debug.Log(type + " 스킬 선택됨! 현재 레벨: Lv." + skillLevels[type]);

        // 1. 시간 정상화
        Time.timeScale = 1f;

        // 2. 스킬 창 끄기
        gameObject.SetActive(false);
    }
}