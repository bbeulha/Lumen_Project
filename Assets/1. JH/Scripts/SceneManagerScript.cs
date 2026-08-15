using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    public void GoToMain()
    {
        // 씬을 이동하기 전에 타이틀 BGM으로 변경!
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayBGM(SoundManager.Instance.titleBgm);

        SceneManager.LoadScene("TitleScene");
    }

    public void RestartGame()
    {
        // 게임 시작 시 전투 BGM으로 변경!
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayBGM(SoundManager.Instance.battleBgm);

        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame() => Application.Quit();
}