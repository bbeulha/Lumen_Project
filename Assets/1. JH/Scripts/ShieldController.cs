using UnityEngine;
using OVR;

public class ShieldController : MonoBehaviour
{
    public OVRHand leftHand;

    [Header("방패 위치 및 각도 보정")]
    public Vector3 positionOffset = new Vector3(0f, 0.05f, 0.2f);
    public Vector3 rotationOffset = new Vector3(90f, 0f, 0f);

    private bool isGrabbed = false;

    void Update()
    {
        // ⭐ 1. 스킬 고르거나 메뉴 진입해서 시간이 멈추면 즉시 쉴드 해제!
        if (Time.timeScale == 0f)
        {
            isGrabbed = false;
            // 쉴드를 화면에서 확실히 안 보이게 하려면 위치를 저 멀리 치우거나 크기를 0으로 만듭니다.
            transform.position = new Vector3(0, -100f, 0);
            return;
        }

        if (leftHand != null && leftHand.IsTracked)
        {
            float pinchStrength = leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Index);

            // ⭐ 2. 복잡한 얼굴 각도 조건 싹 다 삭제! 오직 핀치만 봅니다.
            if (!isGrabbed)
            {
                if (pinchStrength > 0.5f) // 핀치 꽉 쥐면
                {
                    isGrabbed = true;
                    // ⭐ 3. 멀리서 날아오지 않고 켜지는 순간 내 손에 즉시 장착 (Snap)
                    transform.position = leftHand.transform.position + positionOffset;
                    transform.rotation = leftHand.transform.rotation * Quaternion.Euler(rotationOffset);
                }
            }
            else
            {
                if (pinchStrength < 0.3f) // 손가락 힘을 살짝만 빼도 즉시 해제
                {
                    isGrabbed = false;
                    transform.position = new Vector3(0, -100f, 0); // 화면 밖으로 치우기
                }
            }

            // 켜져 있을 때 손 따라다니기
            if (isGrabbed)
            {
                transform.position = Vector3.Lerp(transform.position, leftHand.transform.position + positionOffset, Time.deltaTime * 15f); // 10->15로 올려서 좀 더 빠릿하게 따라오게 수정
                transform.rotation = leftHand.transform.rotation * Quaternion.Euler(rotationOffset);
            }
        }
        else
        {
            // 손 인식이 아예 끊겨도 안전하게 해제
            isGrabbed = false;
            transform.position = new Vector3(0, -100f, 0);
        }
    }
}