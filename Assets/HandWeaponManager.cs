using UnityEngine;

public class HandWeaponManager : MonoBehaviour
{
    public OVRHand rightHand;
    public GameObject bladeObject;
    // [수정] Renderer가 아니라 LineRenderer로 명확히 지정해야 SetPosition 에러가 안 납니다!
    public LineRenderer laserLine;
    public float threshold = 0.15f;

    void Update()
    {
        if (rightHand.IsTracked)
        {
            // 1. 위치 & 각도 (손바닥 기준)
            transform.position = rightHand.transform.position;
            // 4손가락 방향 정렬 (모델에 따라 90, 0, 90 등 조절)
            transform.rotation = rightHand.transform.rotation * Quaternion.Euler(0, 0, 90);
            // transform.Translate(new Vector3(0, 0.05f, 0.1f), Space.Self);

            // 2. [제스처 정밀 체크]
            // 펴진 손가락: 핀치 강도가 0.05 이하로 아주 낮아야 함 (완전히 펴짐)
            bool isIndexExtended = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Index) < 0.05f;
            bool isMiddleExtended = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle) < 0.05f;

            // 접힌 손가락: 0.3 이상이면 '접혔다'고 판단 (엄지와 가까워짐)
            // 꽉 쥐지 않아도 어느 정도 접히면 인식되도록 임계값을 낮췄습니다.
            bool isRingCurled = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring) > 0.2f;
            bool isPinkyCurled = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Pinky) > 0.2f;

            // 최종: 검지/중지는 펴고, 약지/새끼는 접었을 때
            bool isGunGesture = isIndexExtended && isMiddleExtended && isRingCurled && isPinkyCurled;

            // 3. 전환 로직
            bladeObject.SetActive(!isGunGesture);
            laserLine.enabled = isGunGesture;

            if (isGunGesture)
            {
                laserLine.SetPosition(0, rightHand.PointerPose.position);

                // 레이저가 무언가(벽, 책상)에 닿는지 체크
                RaycastHit hit;
                if (Physics.Raycast(rightHand.PointerPose.position, rightHand.PointerPose.forward, out hit, 10f))
                {
                    // 벽에 닿으면 그 지점까지만 레이저를 그립니다!
                    laserLine.SetPosition(1, hit.point);
                }
                else
                {
                    // 아무것도 없으면 원래대로 10m 쭉 쏩니다.
                    laserLine.SetPosition(1, rightHand.PointerPose.position + rightHand.PointerPose.forward * 10f);
                }
            }
        }
    }
}