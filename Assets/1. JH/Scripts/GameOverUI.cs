using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    // ⭐ 씬이 로드되고 창이 켜질 때 무조건 실행!
    void OnEnable()
    {
        Time.timeScale = 1f;
        // 씬이 바뀌어도 절대 초기화되지 않는 Static 변수에서 진짜 레벨을 바로 꺼내옵니다!!
        int finalLevel = LevelManager.finalPlayerLevel;

        if (scoreText != null)
        {
            scoreText.text = "최종 레벨: " + finalLevel;
        }

        Debug.Log("🏆 게임 오버 창에 성공적으로 뜬 최종 레벨: Lv." + finalLevel);
    }
}