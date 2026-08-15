using UnityEngine;

public class SwordTrailFix : MonoBehaviour
{
    private TrailRenderer trail;

    void Awake()
    {
        trail = GetComponent<TrailRenderer>();
    }

    // ⭐ [핵심 방탄] 유니티의 Update는 시간이 멈춰도 계속 실행됩니다!
    void Update()
    {
        if (trail == null) return;

        // 게임 시간이 멈추면(스킬 선택, 일시정지, 게임오버 등 어떤 이유로든 0이 되면)
        if (Time.timeScale == 0f)
        {
            trail.enabled = false; // 잔상 생성 중지
            trail.Clear();         // ⭐ 이미 허공에 그려진 잔상 메쉬를 즉시 강제 삭제!!
        }
        else
        {
            trail.enabled = true;  // 시간 다시 흐르면 잔상 켜기
        }
    }
}