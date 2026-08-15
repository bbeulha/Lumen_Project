using UnityEngine;
using OVR;

public class ShieldController : MonoBehaviour
{
    public OVRHand leftHand; // 왼손 앵커를 연결해주세요
    public Vector3 offset = new Vector3(0f, 0.05f, 0.2f);
    private bool isGrabbed = false;

    void Update()
    {
        // ⭐ [핵심 방탄] 게임 시간 정지 상태(Time.timeScale == 0)일 때는 눈을 안 보고 핀치해도 방패 조작 절대 불가!
        if (Time.timeScale == 0f) return;

        if (leftHand != null && leftHand.IsTracked)
        {
            // 1. 내 왼손 바닥이 내 안경(카메라)을 똑바로 쳐다보고 있는지 각도 계산
            Vector3 toCamera = (Camera.main.transform.position - leftHand.transform.position).normalized;
            float lookAngle = Vector3.Dot(leftHand.transform.up, toCamera);

            // 2. 손바닥을 내 눈으로 바라보고 있다면, 메뉴를 켜야 하므로 방패 조작은 무조건 차단!
            if (lookAngle > 0.6f)
            {
                isGrabbed = false;
                return;
            }

            // 3. 평상시(시간이 흐르고, 눈을 안 볼 때)만 방패 핀치 조작 허용!
            float pinchStrength = leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Index);

            if (pinchStrength > 0.7f)
            {
                isGrabbed = true;
            }
            else if (pinchStrength < 0.3f)
            {
                isGrabbed = false;
            }

            if (isGrabbed)
            {
                transform.position = Vector3.Lerp(transform.position, leftHand.transform.position + offset, Time.deltaTime * 10);
                transform.rotation = leftHand.transform.rotation;
            }
        }
    }
}