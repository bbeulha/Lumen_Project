using UnityEngine;

public class TutorialGuide : MonoBehaviour
{
    [Header("튜토리얼 안내 UI 패널")]
    public GameObject tutorialPanel; // 조작법 글자/이미지가 들어있는 패널
    public float displayTime = 10f;  // 몇 초 동안 보여줄지 설정 (기본 10초)

    void Start()
    {
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            // ⭐ displayTime(10초) 뒤에 HideTutorial 함수를 자동으로 실행!
            Invoke("HideTutorial", displayTime);
        }
    }

    void HideTutorial()
    {
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
            Debug.Log("💡 튜토리얼 가이드 종료!");
        }
    }
}