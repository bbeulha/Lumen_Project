using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI 패널 연결")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    [Header("MR 설정 관련")]
    public Canvas titleCanvas;

    [Header("1. 마스터 볼륨 설정 (0 ~ 100)")]
    public int currentVolume = 100;
    public int volumeStep = 10;
    public TextMeshProUGUI volumeText;

    [Header("2. UI 높이 설정 (-5 ~ +5 단계)")]
    public int currentHeightStep = 0;
    public float heightStepSize = 0.1f;
    public TextMeshProUGUI heightText;

    void Start()
    {
        // ⭐ 시작할 때 인게임과 공유하는 최신 저장값을 무조건 불러옴!
        currentVolume = PlayerPrefs.GetInt("MasterVolume", 100);
        currentHeightStep = PlayerPrefs.GetInt("UIHeightStep", 0);

        ApplyVolume();
        ApplyHeight();

        if (SoundManager.Instance != null) SoundManager.Instance.PlayBGM(SoundManager.Instance.titleBgm);
    }

    // MainMenuManager.cs 안의 StartNewGame() 함수 덮어쓰기!
    public void StartNewGame()
    {
        // ⭐ 씬 로딩 전에 전투 BGM(또는 1번 씬 노래)을 즉시 강제 재생!
        if (SoundManager.Instance != null && SoundManager.Instance.battleBgm != null)
        {
            SoundManager.Instance.PlayBGM(SoundManager.Instance.battleBgm);
        }

        SceneManager.LoadScene(1);
    }

    public void OpenSettings()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        UpdateAllSettingsUI();
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void IncreaseVolume()
    {
        currentVolume = Mathf.Clamp(currentVolume + volumeStep, 0, 100);
        ApplyVolume();
    }

    public void DecreaseVolume()
    {
        currentVolume = Mathf.Clamp(currentVolume - volumeStep, 0, 100);
        ApplyVolume();
    }

    private void ApplyVolume()
    {
        AudioListener.volume = currentVolume / 100f;
        PlayerPrefs.SetInt("MasterVolume", currentVolume); // 변경 즉시 영구 저장!
        UpdateAllSettingsUI();
    }

    public void IncreaseUIHeight()
    {
        if (currentHeightStep < 5 && titleCanvas != null)
        {
            currentHeightStep++;
            ApplyHeight();
        }
    }

    public void DecreaseUIHeight()
    {
        if (currentHeightStep > -5 && titleCanvas != null)
        {
            currentHeightStep--;
            ApplyHeight();
        }
    }

    private void ApplyHeight()
    {
        if (titleCanvas != null)
        {
            Vector3 pos = titleCanvas.transform.localPosition;
            pos.y = currentHeightStep * heightStepSize;
            titleCanvas.transform.localPosition = pos;
        }
        PlayerPrefs.SetInt("UIHeightStep", currentHeightStep); // 변경 즉시 영구 저장!
        UpdateAllSettingsUI();
    }

    private void UpdateAllSettingsUI()
    {
        if (volumeText != null) volumeText.text = $"{currentVolume}%";
        if (heightText != null) heightText.text = $"{currentHeightStep}";
    }
}