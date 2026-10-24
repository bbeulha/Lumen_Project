using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [Header("공격 설정")]
    public float attackInterval = 5f;  // 3초마다 한 번씩 공격
    public GameObject projectilePrefab; // 날아갈 미사일(마법 구체) 프리팹
    public Transform firePoint;         // 미사일이 발사될 위치 (예: 보스의 입이나 지팡이 끝)

    [Header("효과음")]
    public AudioClip attackSound;

    private Transform playerTarget;
    private float attackTimer = 0f;

    void Start()
    {
        // 퀘스트3 MR 환경에서는 보통 메인 카메라가 곧 플레이어의 머리(위치)입니다.
        if (Camera.main != null)
        {
            playerTarget = Camera.main.transform;
        }
    }

    void Update()
    {
        if (playerTarget == null) return;

        // 1. 항상 플레이어 쪽을 쳐다보게 만들기 (상하 회전은 고정하고 좌우로만 몸을 틂)
        Vector3 direction = playerTarget.position - transform.position;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 3f);
        }

        // 2. 쿨타임마다 공격 발사!
        attackTimer += Time.deltaTime;
        if (attackTimer >= attackInterval)
        {
            Shoot();
            attackTimer = 0f;
        }
    }

    void Shoot()
    {
        // 미사일 생성 및 발사
        if (projectilePrefab != null && firePoint != null)
        {
            // firePoint 위치에서 플레이어를 바라보는 방향으로 미사일 생성
            Instantiate(projectilePrefab, firePoint.position, transform.rotation);
        }

        // 공격 효과음 재생
        if (SoundManager.Instance != null && attackSound != null)
        {
            SoundManager.Instance.PlaySFX(attackSound, firePoint.position, 1.0f);
        }
    }
}