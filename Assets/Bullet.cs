using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Start()
    {
        // 허공에 날아간 총알이 메모리를 잡아먹지 않도록 3초 뒤 자동 삭제합니다.
        Destroy(gameObject, 3f);
    }

    // 누군가와 부딪혔을 때 실행되는 함수
    void OnTriggerEnter(Collider other)
    {
        // 부딪힌 대상의 태그가 "Shield" 라면?
        if (other.CompareTag("Shield"))
        {
            Debug.Log("방패 방어 성공! 총알 소멸!");
            // 파티클 이펙트가 있다면 여기서 터뜨리면 됩니다.
            Destroy(gameObject); // 총알 삭제
        }
    }
}