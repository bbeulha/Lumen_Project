using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 10; // ⭐ 총알 데미지 설정

    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter(Collider other)
    {
        // 1. 방패에 닿았을 때
        if (other.CompareTag("Shield"))
        {
            Debug.Log("🛡️ 방패 방어 성공! 총알 소멸!");

            // ⭐ 일렁이는 효과 실행!
            ShieldHitEffect effect = other.GetComponent<ShieldHitEffect>();
            if (effect != null) effect.PlayHitRipple();

            Destroy(gameObject); // 총알 삭제
            return; // 방어되었으니 아래 로직 실행 안 함!
        }

        // 2. 플레이어(또는 PlayerHealth가 있는 오브젝트)에 닿았을 때
        if (other.CompareTag("Player") || other.GetComponent<PlayerHealth>() != null)
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player == null) player = other.GetComponentInParent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(damage);
                Destroy(gameObject); // 플레이어 맞추고 총알 삭제
            }
        }
    }
}