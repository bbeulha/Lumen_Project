using UnityEngine;

public class DataFragment : MonoBehaviour
{
    public int expValue = 1; // 파편 하나당 주는 경험치량

    [Header("Audio Effects")]
    public AudioClip pickupSound; // 파편 흡수할 때 날 "띠링~" 소리 파일

    [Header("Magnet Effect (자석 효과)")]
    public float moveSpeed = 3.5f; // 훨씬 부드러운 속도로 이동
    public float delayTime = 1.5f; // 1.5초 동안 공중에 머물며 폼 잡기!
    private Transform target;      // 날아갈 목표 (플레이어의 머리/카메라)
    private float timer = 0f;

    void Start()
    {
        // VR 게임에서 플레이어의 시선(머리)을 담당하는 메인 카메라를 자동으로 타겟으로 잡습니다!
        if (Camera.main != null)
        {
            target = Camera.main.transform;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        // 1.5초가 지나고 타겟(플레이어)이 존재한다면, 플레이어 쪽으로 스르륵 날아옵니다!
        if (timer >= delayTime && target != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // 내 손, 무기, 혹은 날아오다가 플레이어 얼굴(Camera)에 부딪혀도 무조건 획득!
        if (other.CompareTag("Player") || other.CompareTag("Weapon") ||
            other.name.Contains("Hand") || other.name.Contains("Blade") ||
            other.name.Contains("Controller") || other.name.Contains("Camera"))
        {
            // ⭐ [여기만 수정됨!] 방금 만든 LevelManager로 경험치(expValue)를 보냅니다!
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.AddXP(expValue);
            }
            else
            {
                // 혹시 LevelManager가 없는 씬에서 테스트할 때를 대비한 백업 코드!
                PlayerExperience expSystem = FindObjectOfType<PlayerExperience>();
                if (expSystem != null) expSystem.AddExperience(expValue);
            }

            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            Destroy(gameObject); // 파편 흡수 완료 후 삭제
        }
    }
}