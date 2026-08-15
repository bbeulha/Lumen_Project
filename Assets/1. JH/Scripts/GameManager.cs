using UnityEngine;
using UnityEngine.SceneManagement; // 씬 이동(메인으로 가기)을 위해 필요

public class GameManager : MonoBehaviour
{
    [Header("연결할 플레이어 정보")]
    public PlayerExperience playerExp;
    public HandWeaponManager weaponManager;
    public PlayerHealth playerHealth;

    void Start()
    {
        // 게임이 시작될 때, 이전에 저장된 기록이 있다면 불러옵니다.
        // (메인 화면에서 '이어하기'를 눌렀을 때만 불러오도록 나중에 조건을 달 수 있습니다)
        if (PlayerPrefs.HasKey("SavedLevel"))
        {
            LoadGame();
        }
    }

    // ==========================================
    // 1. 게임 저장하기 (손목 UI '저장하기' 버튼에 연결)
    // ==========================================
    public void SaveGame()
    {
        if (playerExp != null)
        {
            PlayerPrefs.SetInt("SavedLevel", playerExp.currentLevel);
            PlayerPrefs.SetInt("SavedExp", playerExp.currentExp);
        }

        if (weaponManager != null)
        {
            PlayerPrefs.SetInt("SavedLaserDamage", weaponManager.laserDamage);
            PlayerPrefs.SetInt("SavedBladeDamage", weaponManager.bladeDamage);
            PlayerPrefs.SetFloat("SavedLaserThickness", weaponManager.laserThickness);
        }

        if (playerHealth != null)
        {
            PlayerPrefs.SetInt("SavedMaxHealth", playerHealth.maxHealth);
            PlayerPrefs.SetInt("SavedCurrentHealth", playerHealth.currentHealth);
        }

        PlayerPrefs.Save(); // 하드디스크에 기록 확정!
        Debug.Log("게임 데이터가 성공적으로 저장되었습니다!");
    }

    // ==========================================
    // 2. 게임 불러오기 (메인 화면 '이어하기'에서 사용)
    // ==========================================
    public void LoadGame()
    {
        if (playerExp != null)
        {
            playerExp.currentLevel = PlayerPrefs.GetInt("SavedLevel", 1);
            playerExp.currentExp = PlayerPrefs.GetInt("SavedExp", 0);
        }

        if (weaponManager != null)
        {
            weaponManager.laserDamage = PlayerPrefs.GetInt("SavedLaserDamage", 25);
            weaponManager.bladeDamage = PlayerPrefs.GetInt("SavedBladeDamage", 35);
            weaponManager.laserThickness = PlayerPrefs.GetFloat("SavedLaserThickness", 0.02f);
        }

        if (playerHealth != null)
        {
            playerHealth.maxHealth = PlayerPrefs.GetInt("SavedMaxHealth", 100);
            playerHealth.currentHealth = PlayerPrefs.GetInt("SavedCurrentHealth", 100);
        }

        Debug.Log("저장된 데이터를 성공적으로 불러왔습니다!");
    }

    // ==========================================
    // 3. 메인 타이틀로 돌아가기 (손목 UI '메인으로' 버튼에 연결)
    // ==========================================
    public void GoToMainMenu()
    {
        // 씬 번호 0번(메인 화면)으로 이동합니다.
        // 나중에 File -> Build Settings에서 메인 씬을 0번에 등록해야 합니다.
        Time.timeScale = 1f; // 혹시 멈춰있던 시간이 있다면 원상복구
        SceneManager.LoadScene(0);
    }

    // ==========================================
    // 4. 전체 볼륨 조절 (UI 슬라이더에 연결할 함수)
    // ==========================================
    public void SetMasterVolume(float volume)
    {
        // 0.0(무음) 부터 1.0(최대 소리) 사이로 조절됩니다.
        AudioListener.volume = volume;
    }
}