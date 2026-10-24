using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 2f;      // 미사일 날아가는 속도 (퀘스트 환경에선 좀 느려야 피할 수 있음)
    public int damage = 10;       // 미사일 데미지
    public float lifeTime = 5f;   // 5초가 지나면 맵 밖으로 나간 걸로 간주하고 자동 파괴

    void Start()
    {
        // 생성된 지 5초 뒤에 스스로 파괴
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // 매 프레임마다 앞(Z축)으로 전진!
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    // 플레이어나 방패에 부딪혔을 때의 처리
    void OnTriggerEnter(Collider other)
    {
        // 1. 플레이어에게 닿았다면?
        if (other.CompareTag("Player") || other.CompareTag("MainCamera"))
        {
            Debug.Log("몬스터 공격에 맞았습니다!");

            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            else
            {
                Debug.LogWarning("PlayerHealth 스크립트를 찾을 수 없습니다. 콜라이더와 스크립트 위치를 확인하세요.");
            }

            Destroy(gameObject); // 맞으면 미사일 폭발(삭제)
        }
        // 만약 플레이어가 들고 있는 방패(Shield)에 막혔다면?
        else if (other.CompareTag("Shield"))
        {
            Debug.Log("🛡️ 보스 공격을 방패로 막았습니다!");
            Destroy(gameObject); // 막혀도 미사일 폭발
        }
    }
}