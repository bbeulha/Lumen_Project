using UnityEngine;
using Meta.XR.MRUtilityKit;
using System.Collections.Generic;

public class SimpleEnemyAI : MonoBehaviour
{
    public enum EnemyType { NormalRanged, SpeedMelee, TankMelee, SniperRanged }
    public EnemyType myType = EnemyType.NormalRanged;

    [Header("Settings")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 5f;
    public float bulletSpawnOffset = 0.6f;

    private float moveSpeed;
    private float attackInterval;
    private float stopDistance;
    private bool isMelee;

    private Transform playerCamera;
    private float timer = 0f;
    private Vector3 targetPosition;

    void Start()
    {
        if (Camera.main != null) playerCamera = Camera.main.transform;

        // 적 타입별 스탯 초기화
        switch (myType)
        {
            case EnemyType.NormalRanged: isMelee = false; moveSpeed = 0.8f; attackInterval = 3.0f; stopDistance = 2.5f; break;
            case EnemyType.SpeedMelee: isMelee = true; moveSpeed = 1.8f; attackInterval = 1.2f; stopDistance = 0.7f; break;
            case EnemyType.TankMelee: isMelee = true; moveSpeed = 0.4f; attackInterval = 3.5f; stopDistance = 1.2f; break;
            case EnemyType.SniperRanged: isMelee = false; moveSpeed = 0.5f; attackInterval = 4.5f; stopDistance = 4.0f; break;
        }

        if (!isMelee) FindCoverPosition();
    }

    void Update()
    {
        if (playerCamera == null) return;

        transform.LookAt(playerCamera);
        float dist = Vector3.Distance(transform.position, playerCamera.position);

        // ⭐ [핵심 1: 절대 관통 방지 배리어] 
        // 내 머리(카메라) 0.5m 이내로 들어오면 강제로 바깥으로 밀어내고 즉시 공격/도망!
        if (dist < 0.5f)
        {
            Vector3 pushDir = (transform.position - playerCamera.position).normalized;
            transform.position = playerCamera.position + pushDir * 0.5f;

            if (isMelee) { MeleeAttack(); timer = 0f; }
            else { FindCoverPosition(); }
            return;
        }

        // 1. 이동 처리
        if (isMelee)
        {
            if (dist > stopDistance)
            {
                // ⭐ [핵심 수정] 플레이어의 X, Z 좌표만 따라가고, Y축(높이)은 적 자신의 현재 바닥 높이를 그대로 유지합니다! (공중부양 방지)
                Vector3 floorTarget = new Vector3(playerCamera.position.x, transform.position.y, playerCamera.position.z);

                transform.position = Vector3.MoveTowards(transform.position, floorTarget, moveSpeed * Time.deltaTime);

                // 돌격 시 위아래로 들썩거리는 돌진 애니메이션 효과
                float newY = transform.position.y + Mathf.Sin(Time.time * 12f) * 0.05f;
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            }
        }
        else
        {
            // ⭐ [핵심 2: 원거리 적 경로 관통 방지]
            // 엄폐물로 이동 중 내 근처(1.2m 이내)로 오면 나를 밟고 지나가지 않고 다른 곳으로 우회!
            if (dist < 1.2f)
            {
                FindCoverPosition();
            }
            else if (Vector3.Distance(transform.position, targetPosition) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            }
        }

        // 2. 공격 처리
        timer += Time.deltaTime;
        if (timer > attackInterval)
        {
            if (isMelee && dist <= stopDistance) { MeleeAttack(); timer = 0f; }
            else if (!isMelee) { Shoot(); timer = 0f; if (Random.value > 0.7f) FindCoverPosition(); }
        }
    }

    void MeleeAttack()
    {
        // 🛡️ 방패 방어 확인
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, stopDistance + 0.5f))
        {
            if (hit.collider.CompareTag("Shield"))
            {
                hit.collider.GetComponent<ShieldHitEffect>()?.PlayHitRipple();

                // 방패 방어 소리
                if (SoundManager.Instance != null)
                    SoundManager.Instance.PlaySFX(SoundManager.Instance.shieldBlockClip, hit.point);

                Debug.Log("🛡️ 방패로 적의 근접 공격을 완벽히 막아냄!");
                return;
            }
        }

        // ⭐ [여기 추가!] 방패에 뚫려서 플레이어를 때릴 때 공격 사운드 재생!
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySFX(SoundManager.Instance.meleeAttackClip, transform.position);

        // 방패가 없거나 뚫리면 데미지 적용
        playerCamera.GetComponent<PlayerHealth>()?.TakeDamage(10);
    }

    void Shoot()
    {
        if (bulletPrefab)
        {
            GameObject b = Instantiate(bulletPrefab, transform.position + transform.forward * bulletSpawnOffset, transform.rotation);
            b.GetComponent<Rigidbody>().velocity = transform.forward * bulletSpeed;
            Destroy(b, 5f); // 메모리 렉 방지를 위해 5초 뒤 총알 자동 삭제!
        }
    }

    void FindCoverPosition()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();
        if (room == null) return;
        List<MRUKAnchor> covers = new List<MRUKAnchor>();

        foreach (var a in room.Anchors)
        {
            if (a.HasLabel("BED") || a.HasLabel("COUCH") || a.HasLabel("TABLE")) covers.Add(a);
        }

        if (covers.Count > 0)
        {
            MRUKAnchor c = covers[Random.Range(0, covers.Count)];

            // ⭐ [핵심 3: 가구 뒤 숨기 금지 & 내 눈에 잘 보이는 곳으로 이동]
            // 가구 '뒤'가 아니라 가구의 '앞/옆면(내 시선 쪽)'으로 좌표를 잡음!
            Vector3 dirFromPlayer = (c.transform.position - playerCamera.position).normalized;
            targetPosition = c.transform.position - dirFromPlayer * 0.4f;

            // ⭐ [핵심 4: 의자/테이블 안쪽에 파묻힘 방지]
            // 사물의 높이와 내 시선 높이 중 더 높은 곳으로 둥둥 띄워서 이동!
            float minHeight = Mathf.Max(c.transform.position.y + 0.7f, playerCamera.position.y - 0.2f);
            targetPosition.y = minHeight;
        }
    }
}