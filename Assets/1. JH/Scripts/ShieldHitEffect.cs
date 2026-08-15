using UnityEngine;
using System.Collections;

public class ShieldHitEffect : MonoBehaviour
{
    private Material shieldMat;

    void Start()
    {
        shieldMat = GetComponent<MeshRenderer>().material;
    }

    // 적 공격이 닿았을 때 호출 (다른 스크립트에서 부름)
    public void PlayHitRipple()
    {
        // ⭐ [핵심 추가] 방패가 일렁일 때 사운드 매니저의 방패 막기 효과음도 무조건 같이 재생합니다!!
        if (SoundManager.Instance != null && SoundManager.Instance.shieldBlockClip != null)
        {
            SoundManager.Instance.PlaySFX(SoundManager.Instance.shieldBlockClip, transform.position, 1.5f);
        }

        StartCoroutine(RippleCoroutine());
    }

    IEnumerator RippleCoroutine()
    {
        float t = 0;
        while (t < 0.2f)
        { // 0.2초 동안 일렁임
            t += Time.deltaTime;
            shieldMat.SetFloat("_EmissionIntensity", Mathf.Lerp(5, 15, t * 5));
            yield return null;
        }
        shieldMat.SetFloat("_EmissionIntensity", 5); // 원래대로
    }
}