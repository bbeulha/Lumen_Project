using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageFeedback : MonoBehaviour
{
    public Image bloodScreen; // 붉은색 전체화면 UI 이미지
    public float flashSpeed = 5f;
    private bool isDamaged = false;
    private Color flashColor = new Color(1f, 0f, 0f, 0.2f); // 반투명한 빨간색

    void Update()
    {
        if (isDamaged)
        {
            bloodScreen.color = flashColor; // 맞으면 즉시 빨개짐
        }
        else
        {
            // 서서히 투명해지며 원래대로 돌아옴
            bloodScreen.color = Color.Lerp(bloodScreen.color, Color.clear, flashSpeed * Time.deltaTime);
        }
        isDamaged = false;
    }

    // PlayerHealth 스크립트에서 데미지를 입을 때 이 함수를 호출해주세요!
    public void PlayHitEffect()
    {
        isDamaged = true;
    }
}