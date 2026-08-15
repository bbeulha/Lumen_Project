using UnityEngine;
using TMPro;

public class InGameMenuManager : MonoBehaviour
{
    [Header("⭐ 필수 연결 오브젝트")]
    public GameObject inGameMenuPanel;
    public Canvas inGameCanvas;
    public GameObject skillSelectUI;
    public Transform playerCamera;

    [Header("UI 텍스트 연결")]
    public TextMeshProUGUI volumeText;
    public TextMeshProUGUI heightText;

    [Header("칼 잔상 연결")]
    public TrailRenderer swordTrail;

    private int currentVolume = 100;
    private int currentHeightStep = 0;
    private float heightStepSize = 0.1f;

    void Start()
    {
        Time.timeScale = 1f;
        if (inGameCanvas != null) inGameCanvas.transform.SetParent(null);
        LoadSettings();

        if (inGameMenuPanel != null) inGameMenuPanel.SetActive(false);
        if (inGameCanvas != null) inGameCanvas.gameObject.SetActive(false);
    }

    void LoadSettings()
    {
        currentVolume = PlayerPrefs.GetInt("MasterVolume", 100);
        currentHeightStep = PlayerPrefs.GetInt("UIHeightStep", 0);
        AudioListener.volume = currentVolume / 100f;

        if (inGameCanvas != null)
        {
            Vector3 pos = inGameCanvas.transform.localPosition;
            pos.y = currentHeightStep * heightStepSize;
            inGameCanvas.transform.localPosition = pos;
        }
        UpdateUI();
    }

    // ⭐ [신규 추가] 핀치 제스처용 '열기 전용' 함수! (이미 열려있으면 무시)
    public void OpenMenu()
    {
        if (inGameCanvas != null && inGameCanvas.gameObject.activeInHierarchy &&
            inGameMenuPanel != null && inGameMenuPanel.activeInHierarchy)
        {
            Debug.Log("⚠️ [차단] 이미 설정창이 열려 있습니다! (돌아가기 버튼을 눌러야 닫힙니다)");
            return;
        }

        PauseGame(); // 설정창 열고 시간 정지!
    }

    public void ToggleMenu()
    {
        if (inGameMenuPanel == null || inGameCanvas == null) return;
        if (!inGameCanvas.gameObject.activeInHierarchy || !inGameMenuPanel.activeInHierarchy) PauseGame();
        else ResumeGame();
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        LoadSettings();
        if (swordTrail != null) swordTrail.enabled = false;

        if (inGameCanvas != null) inGameCanvas.gameObject.SetActive(true);
        if (inGameMenuPanel != null) inGameMenuPanel.SetActive(true);

        Transform cam = playerCamera != null ? playerCamera : (Camera.main != null ? Camera.main.transform : null);

        if (inGameCanvas != null && cam != null)
        {
            inGameCanvas.transform.SetParent(null);
            Vector3 targetPos = cam.position + (cam.forward * 0.5f);
            targetPos.y = (cam.position.y - 0.05f) + (currentHeightStep * heightStepSize);
            inGameCanvas.transform.position = targetPos;
            inGameCanvas.transform.rotation = Quaternion.LookRotation(cam.forward);

            if (inGameCanvas.transform.localScale == Vector3.zero)
            {
                inGameCanvas.transform.localScale = Vector3.one * 0.001f;
            }
            Debug.Log("⏸️ [성공] 설정창 소환 & 게임 정지 완료! (돌아가기 버튼으로만 진행 가능)");
        }
    }

    // ⭐ [돌아가기 버튼 전용] 이 함수가 실행되어야만 게임이 다시 진행됩니다!
    public void ResumeGame()
    {
        if (swordTrail != null) swordTrail.enabled = true;
        if (inGameMenuPanel != null) inGameMenuPanel.SetActive(false);
        if (inGameCanvas != null) inGameCanvas.gameObject.SetActive(false);

        if (skillSelectUI != null && skillSelectUI.activeInHierarchy)
        {
            Time.timeScale = 0f;
            Debug.Log("⚙️ 메뉴 닫힘 -> ⏸️ 스킬 선택 중이므로 시간 정지 유지!");
        }
        else
        {
            Time.timeScale = 1f;
            Debug.Log("▶️ [성공] 돌아가기 버튼 클릭 -> 게임 다시 진행!");
        }
    }

    public void IncreaseVolume()
    {
        currentVolume = Mathf.Clamp(currentVolume + 10, 0, 100);
        AudioListener.volume = currentVolume / 100f;
        PlayerPrefs.SetInt("MasterVolume", currentVolume);
        UpdateUI();
    }

    public void DecreaseVolume()
    {
        currentVolume = Mathf.Clamp(currentVolume - 10, 0, 100);
        AudioListener.volume = currentVolume / 100f;
        PlayerPrefs.SetInt("MasterVolume", currentVolume);
        UpdateUI();
    }

    public void IncreaseUIHeight()
    {
        if (currentHeightStep < 5 && inGameCanvas != null)
        {
            currentHeightStep++;
            inGameCanvas.transform.position += new Vector3(0, heightStepSize, 0);
            PlayerPrefs.SetInt("UIHeightStep", currentHeightStep);
            UpdateUI();
        }
    }

    public void DecreaseUIHeight()
    {
        if (currentHeightStep > -5 && inGameCanvas != null)
        {
            currentHeightStep--;
            inGameCanvas.transform.position -= new Vector3(0, heightStepSize, 0);
            PlayerPrefs.SetInt("UIHeightStep", currentHeightStep);
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        if (volumeText != null) volumeText.text = $"{currentVolume}%";
        if (heightText != null) heightText.text = $"{currentHeightStep}";
    }
}