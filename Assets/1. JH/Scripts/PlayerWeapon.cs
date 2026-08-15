using UnityEngine;
using System.Collections.Generic;

public class PlayerWeapon : MonoBehaviour
{
    public HandWeaponManager weaponManager;

    private Dictionary<GameObject, float> lastHitTimes = new Dictionary<GameObject, float>();
    public float meleeHitCooldown = 0.4f; // 0.4초 쿨타임

    [Header("VR 칼날 물리 설정")]
    [Tooltip("이 속도 이상으로 칼을 휘둘러야 데미지가 들어갑니다! (가만히 닿으면 무효)")]
    public float minSwingSpeed = 0.8f;
    private Vector3 lastPosition;
    private float currentSpeed;

    void Start()
    {
        if (weaponManager == null)
            weaponManager = GetComponentInParent<HandWeaponManager>();

        lastPosition = transform.position;
    }

    void Update()
    {
        // ⭐ 매 프레임 무기가 움직이는 속도를 계산합니다! (VR 검격의 핵심!)
        currentSpeed = (transform.position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (weaponManager != null && weaponManager.isPinching) return;

        // ⭐ 1. 칼을 너무 느리게 움직이거나 가만히 들고 있으면 데미지 판정 안 함! (전기 철조망 방지)
        if (currentSpeed < minSwingSpeed)
        {
            return;
        }

        GameObject enemyRoot = other.transform.root.gameObject;
        EnemyHealth enemy = enemyRoot.GetComponentInChildren<EnemyHealth>();

        if (enemy != null)
        {
            if (!lastHitTimes.ContainsKey(enemyRoot) || (Time.time - lastHitTimes[enemyRoot]) >= meleeHitCooldown)
            {
                int damage = (weaponManager != null) ? weaponManager.bladeDamage : 35;
                enemy.TakeDamage(damage);

                lastHitTimes[enemyRoot] = Time.time;
                Debug.Log("🗡️ [검격 작렬!] 적: " + enemy.name + " / 데미지: " + damage + " (휘두른 속도: " + currentSpeed.ToString("F1") + ")");
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
    }

    public void DealDamage(EnemyHealth enemy)
    {
        if (enemy == null) return;
        int damage = (weaponManager != null) ? weaponManager.laserDamage : 15;
        enemy.TakeDamage(damage);
    }
}