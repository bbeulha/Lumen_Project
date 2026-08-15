using UnityEngine;
using TMPro;

public class SkillCardButton : MonoBehaviour
{
    public UpgradeType myUpgradeType;
    public enum UpgradeType { LaserDamage, LaserThickness, BladeDamage, HealthRestore, MaxHealthUp, ShieldSizeUp }

    public TextMeshProUGUI cardText;
    public SkillUIManager uiManager;

    public void SetupCard(UpgradeType type, int nextLevel)
    {
        myUpgradeType = type;
        string levelText = (type == UpgradeType.HealthRestore) ? "" : $" (Lv.{nextLevel})";

        switch (type)
        {
            case UpgradeType.LaserDamage: cardText.text = $"출력 강화{levelText}\n(레이저 데미지 증가)"; break;
            case UpgradeType.LaserThickness: cardText.text = $"광선 증폭{levelText}\n(레이저 굵기 증가)"; break;
            case UpgradeType.BladeDamage: cardText.text = $"플라즈마 엣지{levelText}\n(근접 데미지 증가)"; break;
            case UpgradeType.HealthRestore: cardText.text = $"긴급 수리\n(체력 100% 회복)"; break;
            case UpgradeType.MaxHealthUp: cardText.text = $"장갑 강화{levelText}\n(최대 체력 50 증가)"; break;
            case UpgradeType.ShieldSizeUp: cardText.text = $"방어막 전개{levelText}\n(방패 크기 1.5배 증가)"; break;
        }
    }

    public void OnClickUpgrade()
    {
        HandWeaponManager weaponManager = FindObjectOfType<HandWeaponManager>();
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        GameObject shield = GameObject.FindGameObjectWithTag("Shield");

        // 에러 방지 안전 수치 적용
        switch (myUpgradeType)
        {
            case UpgradeType.LaserDamage: if (weaponManager != null) weaponManager.laserDamage += 20; break;
            case UpgradeType.LaserThickness: if (weaponManager != null) weaponManager.laserThickness *= 1.5f; break;
            case UpgradeType.BladeDamage: if (weaponManager != null) weaponManager.bladeDamage += 30; break;
            case UpgradeType.HealthRestore: if (playerHealth != null) playerHealth.Heal(playerHealth.maxHealth); break;
            case UpgradeType.MaxHealthUp: if (playerHealth != null) { playerHealth.maxHealth += 50; playerHealth.Heal(50); } break;
            case UpgradeType.ShieldSizeUp: if (shield != null) shield.transform.localScale *= 1.5f; break;
        }

        // ⭐ 매니저에게 레벨업 및 창 닫기를 위임!
        if (uiManager != null)
        {
            uiManager.SelectSkillAndClose(myUpgradeType);
        }
        else
        {
            // 비상 탈출: 매니저가 없어도 시간은 다시 흐르게 하고 창을 끕니다!
            Time.timeScale = 1f;
            transform.root.gameObject.SetActive(false);
        }
    }
}