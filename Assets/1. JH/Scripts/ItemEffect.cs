using UnityEngine;
using System.Collections;
using Oculus.Interaction;
using Oculus.Interaction.Input;

public class ItemEffect : MonoBehaviour
{
    public enum ItemType { NukeBomb, TimeSlow, PowerUp }
    [Header("아이템 종류 선택")]
    public ItemType myType = ItemType.NukeBomb;

    [Header("옵션 설정")]
    public int bombDamage = 80;          // 폭탄 광역 데미지
    public float effectDuration = 8f;    // 감속/파워업 지속 시간

    private bool isCollected = false;

    void Update()
    {
        if (isCollected) return;

        // 평소에는 가구 위에 떠서 빙글빙글 회전 (홀로그램 느낌)
        transform.Rotate(Vector3.up * 60f * Time.deltaTime);
        float newY = transform.position.y + Mathf.Sin(Time.time * 4f) * 0.0015f;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    // ⭐ [맨손 직접 줍기] 손이 아이템 닿은 상태에서 그립(중지/무명지 핀치 또는 주먹)을 쥐었을 때 획득!
    void OnTriggerStay(Collider other)
    {
        if (isCollected) return;

        // 닿은 대상이 손(Hand)일 때만 검사
        if (other.CompareTag("Hand") || other.name.Contains("Hand") || other.name.Contains("Index") || other.name.Contains("Thumb"))
        {
            OVRHand[] hands = FindObjectsOfType<OVRHand>();
            foreach (OVRHand hand in hands)
            {
                if (hand.IsTracked)
                {
                    // 중지나 무명지를 구부렸을 때 (그립 쥐기)
                    bool isGripping = hand.GetFingerIsPinching(OVRHand.HandFinger.Middle) ||
                                      hand.GetFingerIsPinching(OVRHand.HandFinger.Ring);

                    // 손과 아이템의 거리가 가까울 때 (0.3미터 이내)
                    if (isGripping && Vector3.Distance(transform.position, hand.transform.position) < 0.3f)
                    {
                        CollectItem();
                        break;
                    }
                }
            }
        }
    }

    // 물리적으로 손 collider에 직접 닿았을 때도 즉시 획득 처리
    void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;
        if (other.CompareTag("Hand") || other.name.Contains("Hand"))
        {
            CollectItem();
        }
    }

    void CollectItem()
    {
        if (isCollected) return;
        isCollected = true;

        // 획득 효과음 재생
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

        GetComponent<Collider>().enabled = false;
        if (GetComponent<Renderer>() != null) GetComponent<Renderer>().enabled = false;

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
        Debug.Log("⏰ [크로노 감속 종료] 적들 속도가 정상화되었습니다.");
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