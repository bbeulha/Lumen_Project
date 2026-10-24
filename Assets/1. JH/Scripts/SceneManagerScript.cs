using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{

    // SceneManagerScript.cs의 Start 함수 안에서 브금을 틀 때
    void Start()
    {
        // 0.1초 딜레이를 줘서 새 씬의 카메라(귀)가 완벽히 켜질 시간을 벌어줍니다.
        Invoke("PlaySceneBGM", 0.1f);
    }

    void PlaySceneBGM()
    {
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (SoundManager.Instance != null)
        {
            if (sceneName == "GameOverScene")
                SoundManager.Instance.ForcePlayBGM(SoundManager.Instance.gameOverBgm);
            else if (sceneName == "TitleScene")
                SoundManager.Instance.ForcePlayBGM(SoundManager.Instance.titleBgm);
        }
    }

    public void GoToMain()
    {
        // ⭐ 1. 멈춰있던 게임 시간과 오디오를 강제로 정상화합니다!
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // 2. 씬을 이동하기 전에 타이틀 BGM으로 변경!
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayBGM(SoundManager.Instance.titleBgm);

        SceneManager.LoadScene("TitleScene");
    }

    public void RestartGame()
    {
        // ⭐ 1. 멈춰있던 게임 시간과 오디오를 강제로 정상화합니다!
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // 2. 게임 시작 시 전투 BGM으로 변경!
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayBGM(SoundManager.Instance.battleBgm);

        // 씬 이름이 실제 인게임 씬 이름과 맞는지 한 번 더 확인하세요! (예: SampleScene)
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame() => Application.Quit();
}