using UnityEngine;

public class WallBreakEffect : MonoBehaviour
{
    [Header("파편 설정")]
    public int debrisCount = 8;        // 튀어오를 파편 개수
    public float explosionForce = 3f;  // 파편이 튀는 힘
    public float debrisLifeTime = 2f;  // 파편이 사라지는 시간 (렉 방지)

    [Header("파편 색상 (벽/창문 색)")]
    public Color debrisColor = new Color(0.2f, 0.8f, 1f, 0.8f); // 기본값: 홀로그램/네온 파랑

    // ⭐ 스폰되는 순간 이 함수를 호출해주면 됩니다!
    public void Explode(Vector3 spawnPosition, Vector3 roomCenterPosition)
    {
        // 1. 적 소환 소리 재생 (아까 만든 사운드 매니저 활용!)
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySFX(SoundManager.Instance.spawnWarningClip, spawnPosition, 1.0f);

        // 2. 파편 조각들 생성 및 날리기!
        for (int i = 0; i < debrisCount; i++)
        {
            CreateDebris(spawnPosition, roomCenterPosition);
        }
    }

    private void CreateDebris(Vector3 pos, Vector3 roomCenter)
    {
        // 유니티 기본 큐브를 생성해서 파편으로 만듭니다!
        GameObject debris = GameObject.CreatePrimitive(PrimitiveType.Cube);

        // 파편 크기를 5cm ~ 15cm 사이로 랜덤하게 설정 (불규칙해서 더 리얼함!)
        float randomScale = Random.Range(0.05f, 0.15f);
        debris.transform.localScale = new Vector3(randomScale, randomScale, randomScale);
        debris.transform.position = pos + Random.insideUnitSphere * 0.2f; // 스폰 지점 주변에서 랜덤 위치

        // 파편 색상 입히기 (발광 느낌)
        Renderer rend = debris.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = debrisColor;
            // SF 느낌을 위해 방사(Emission) 효과도 켜줍니다
            rend.material.EnableKeyword("_EMISSION");
            rend.material.SetColor("_EmissionColor", debrisColor * 1.5f);
        }

        // ⭐ 물리 엔진(Rigidbody) 달고 방 안쪽으로 튕겨 내기!
        Rigidbody rb = debris.AddComponent<Rigidbody>();
        rb.mass = 0.5f;

        // 벽(스폰 지점)에서 방 중심(플레이어 쪽)을 향하는 방향으로 파편이 튀게 만듭니다!
        Vector3 pushDirection = (roomCenter - pos).normalized;

        // 위쪽으로도 살짝 솟아오르게 Y축 힘 추가
        Vector3 finalForce = (pushDirection + Vector3.up * 0.5f).normalized * Random.Range(explosionForce * 0.7f, explosionForce * 1.3f);

        rb.AddForce(finalForce, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * 10f, ForceMode.Impulse); // 회전(스핀) 주기!

        // 2초 뒤에 메모리에서 자동 삭제 (렉 절대 안 걸림!)
        Destroy(debris, debrisLifeTime);
    }
}