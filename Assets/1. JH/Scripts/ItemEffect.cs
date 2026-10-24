using UnityEngine;
using System.Collections;
using TMPro;
using Oculus.Interaction;
using Oculus.Interaction.Input;

public class ItemEffect : MonoBehaviour
{
    public enum ItemType { NukeBomb, TimeSlow, PowerUp }

    [Header("아이템 종류 선택")]
    public ItemType myType = ItemType.NukeBomb;

    [Header("옵션 설정")]
    public int bombDamage = 80;
    public float effectDuration = 8f;

    [Header("UI 텍스트 참조 (이름표)")]
    public TextMeshProUGUI itemText;

    private bool isCollected = false;

    // ⭐ startPos와 Update() 함수는 새 에셋(SimpleGemsAnim)이 담당하므로 삭제

    void Start()
    {
        if (itemText != null)
        {
            switch (myType)
            {
                case ItemType.NukeBomb:
                    itemText.text = "BOMB";
                    itemText.color = Color.red;
                    break;
                case ItemType.TimeSlow:
                    itemText.text = "SLOW";
                    itemText.color = new Color(0.2f, 0.8f, 1f);
                    break;
                case ItemType.PowerUp:
                    itemText.text = "POWER UP";
                    itemText.color = Color.green;
                    break;
            }
        }
    }

    void Update()
    {
        if (Camera.main != null)
        {
            Vector3 directionToCamera = transform.position - Camera.main.transform.position;
            directionToCamera.y = 0;
            transform.rotation = Quaternion.LookRotation(directionToCamera);

            if (itemText != null && itemText.enabled)
            {
                Vector3 textDirToCamera = itemText.transform.position - Camera.main.transform.position;
                textDirToCamera.y = 0; 
                itemText.transform.rotation = Quaternion.LookRotation(textDirToCamera);
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Hand") || other.name.Contains("Hand") || other.name.Contains("Index") || other.name.Contains("Thumb"))
        {
            OVRHand[] hands = FindObjectsOfType<OVRHand>();
            foreach (OVRHand hand in hands)
            {
                if (hand.IsTracked)
                {
                    bool isGripping = hand.GetFingerIsPinching(OVRHand.HandFinger.Middle) ||
                                      hand.GetFingerIsPinching(OVRHand.HandFinger.Ring);

                    if (isGripping && Vector3.Distance(transform.position, hand.transform.position) < 0.3f)
                    {
                        CollectItem();
                        break;
                    }
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Hand") || other.name.Contains("Hand") ||
            other.CompareTag("Laser") || other.name.Contains("Laser") ||
            other.CompareTag("Blade") || other.name.Contains("Blade") ||
            other.CompareTag("Weapon")) 
        {
            CollectItem();
        }
    }

    public void CollectItem()
    {
        if (isCollected) return;
        isCollected = true;

        if (SoundManager.Instance != null && SoundManager.Instance.shieldBlockClip != null)
            SoundManager.Instance.PlaySFX(SoundManager.Instance.shieldBlockClip, transform.position, 1.0f);

        GameObject player = GameObject.FindWithTag("Player");

        switch (myType)
        {
            case ItemType.NukeBomb:
                GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
                foreach (GameObject e in enemies)
                {
                    e.GetComponent<EnemyHealth>()?.TakeDamage(bombDamage);
                    if (SoundManager.Instance != null && SoundManager.Instance.enemyHitClip != null)
                        SoundManager.Instance.PlaySFX(SoundManager.Instance.enemyHitClip, e.transform.position);
                }
                Debug.Log($"💥 [폭탄 획득] 맵의 모든 적에게 {bombDamage} 데미지 쾅!!");
                break;

            case ItemType.TimeSlow:
                StartCoroutine(TimeSlowRoutine());
                Debug.Log("⏰ [크로노 감속기 획득] 8초간 적들이 느려집니다!");
                break;

            case ItemType.PowerUp:
                HandWeaponManager weapon = (player != null) ? player.GetComponent<HandWeaponManager>() : Camera.main.GetComponent<HandWeaponManager>();
                if (weapon != null) StartCoroutine(WeaponPowerUpRoutine(weapon));
                Debug.Log("⚡ [파워업 획득] 8초간 공격력 2배!");
                break;
        }

        if (GetComponent<Collider>() != null)
            GetComponent<Collider>().enabled = false;

        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }

        if (itemText != null)
            itemText.enabled = false;

        float waitTime = (myType == ItemType.NukeBomb) ? 0.5f : effectDuration + 1f;
        Destroy(gameObject, waitTime);
    }

    IEnumerator TimeSlowRoutine()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject e in enemies) { e.SendMessage("ApplySlow", 0.3f, SendMessageOptions.DontRequireReceiver); }

        yield return new WaitForSeconds(effectDuration);

        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject e in enemies) { e.SendMessage("ApplySlow", 1.0f, SendMessageOptions.DontRequireReceiver); }
    }

    IEnumerator WeaponPowerUpRoutine(HandWeaponManager weapon)
    {
        int origLaser = weapon.laserDamage;
        int origBlade = weapon.bladeDamage;
        weapon.laserDamage *= 2;
        weapon.bladeDamage *= 2;
        yield return new WaitForSeconds(effectDuration);
        weapon.laserDamage = origLaser;
        weapon.bladeDamage = origBlade;
    }
}