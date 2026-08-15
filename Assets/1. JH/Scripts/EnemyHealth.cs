using UnityEngine;
using UnityEngine.UI; // ⭐ UI(Slider 체력바) 제어를 위해 필수!
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("체력 설정")]
    public int maxHealth = 50;
    private int currentHealth;

    [Header("⭐ 보스 설정 (보스 프리팹만 ✔ 체크하세요!)")]
    [Tooltip("이 체크박스가 켜져 있으면 죽을 때 킬 카운트 대신 엔딩 씬으로 이동합니다!")]
    public bool isBoss = false;

    [Header("UI 체력바")]
    [Tooltip("적 머리 위에 있는 HP_Canvas의 Slider를 연결해주세요!")]
    public Slider hpSlider;

    [Header("피격 피드백 (Hit Flash)")]
    public Color damageColor = Color.red; // 맞았을 때 번쩍일 색상
    public float flashDuration = 0.1f;    // 번쩍이는 시간 (0.1초)
    private Renderer[] renderers;
    private Color[] originalColors;

    [Header("보상 및 사망 연출")]
    public GameObject dataFragmentPrefab;
    [Tooltip("파편이 떨어질 확률! (0.0 = 0%, 0.5 = 50%, 1.0 = 100%)")]
    [Range(0f, 1f)] public float dropChance = 0.6f; // 60% 확률 드롭!
    public GameObject deathEffect;

    void Start()
    {
        currentHealth = maxHealth;

        // 1. UI 체력바 초기화
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHealth;
            hpSlider.value = currentHealth;
        }

        // 2. 몸통, 날개 등 적 모델(Root 포함)에 붙은 모든 메쉬의 원래 색상 기억
        renderers = transform.root.GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].material != null)
                originalColors[i] = renderers[i].material.color;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"💥 [{gameObject.name}] 피격! 남은 체력: {currentHealth}/{maxHealth}");

        if (SoundManager.Instance != null && SoundManager.Instance.enemyHitClip != null)
            SoundManager.Instance.PlaySFX(SoundManager.Instance.enemyHitClip, transform.position);

        // 1. 체력바 슬라이더 게이지 감소
        if (hpSlider != null)
        {
            hpSlider.value = currentHealth;
        }

        // 2. 0.1초 동안 빨갛게 번쩍이는 효과 실행
        StartCoroutine(FlashRed());

        // 3. 체력이 0 이하가 되면 사망
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // ⭐ 맞았을 때 빨갛게 변했다가 원래 색으로 돌아오는 코루틴
    IEnumerator FlashRed()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && renderers[i].material != null)
                renderers[i].material.color = damageColor;
        }

        yield return new WaitForSeconds(flashDuration);

        // 사망하지 않고 살아있을 때만 원래 색으로 복구
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && renderers[i].material != null)
                renderers[i].material.color = originalColors[i];
        }
    }

    void Die()
    {
        // 1. 사망 폭발 이펙트 생성
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        // 2. 확률 드롭 (무작위 값이 dropChance 이하일 때만 파편 생성)
        if (dataFragmentPrefab != null && Random.value <= dropChance)
        {
            Instantiate(dataFragmentPrefab, transform.position + new Vector3(0, -0.1f, 0), Quaternion.identity);
        }

        // ⭐ 3. [핵심 분기] 보스 사망 vs 일반 잡몹 사망 완벽 분리!
        if (isBoss)
        {
            Debug.Log("🎉 보스 처치 완료!! 감독관에게 엔딩 씬 이동을 요청합니다!!");
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.OnBossCleared();
            }
        }
        else
        {
            // 일반 잡몹이 죽었을 때만 킬 카운트를 올려서 보스를 부릅니다!
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.AddKillCount();
            }
        }

        // 4. 허공 상자 남는 버그 즉시 해결!
        // Destroy 대기 시간 없이, 내 밑에 있는 모든 메쉬와 충돌체를 즉시 꺼서 화면에서 없앱니다.
        foreach (Renderer r in transform.root.GetComponentsInChildren<Renderer>()) { r.enabled = false; }
        foreach (Collider c in transform.root.GetComponentsInChildren<Collider>()) { c.enabled = false; }

        // 5. 최상위 부모(Root)까지 통째로 영구 삭제
        Destroy(transform.root.gameObject);
    }
}