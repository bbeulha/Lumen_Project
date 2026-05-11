using UnityEngine;

public class HandWeaponManager : MonoBehaviour
{
    // ==========================================
    // [오른손 변수]
    // ==========================================
    public OVRHand rightHand;
    public GameObject bladeObject;
    public LineRenderer laserLine;
    public float threshold = 0.15f;

    // ==========================================
    // [왼손 변수 - 새로 추가됨!]
    // ==========================================
    public OVRHand leftHand;
    public GameObject leftShieldObject;

    void Update()
    {
        // ==========================================
        // 1. 오른손 로직 
        // ==========================================
        if (rightHand != null && rightHand.IsTracked)
        {
            transform.position = rightHand.transform.position;
            transform.rotation = rightHand.transform.rotation * Quaternion.Euler(0, 0, 90);

            bool isIndexExtended = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Index) < 0.05f;
            bool isMiddleExtended = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle) < 0.05f;
            bool isRingCurled = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring) > 0.2f;
            bool isPinkyCurled = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Pinky) > 0.2f;

            bool isGunGesture = isIndexExtended && isMiddleExtended && isRingCurled && isPinkyCurled;

            bladeObject.SetActive(!isGunGesture);
            laserLine.enabled = isGunGesture;

            if (isGunGesture)
            {
                laserLine.SetPosition(0, rightHand.PointerPose.position);
                RaycastHit hit;
                if (Physics.Raycast(rightHand.PointerPose.position, rightHand.PointerPose.forward, out hit, 10f))
                {
                    laserLine.SetPosition(1, hit.point);
                }
                else
                {
                    laserLine.SetPosition(1, rightHand.PointerPose.position + rightHand.PointerPose.forward * 10f);
                }
            }
        }

        // ==========================================
        // 2. 왼손 데이터 실드 로직
        // ==========================================
        if (leftHand != null && leftShieldObject != null)
        {
            if (leftHand.IsTracked)
            {
                // 현재 손가락 굽힘 수치를 가져옵니다.
                float indexCurled = leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Index);
                float middleCurled = leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle);
                float ringCurled = leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring);

                // 현재 방패가 켜져 있는지 확인
                bool isShieldActive = leftShieldObject.activeSelf;

                if (!isShieldActive)
                {
                    // [방패를 켤 때] 0.3 이상 꽉 쥐었을 때만 켜짐
                    if (indexCurled > 0.3f && middleCurled > 0.3f && ringCurled > 0.3f)
                    {
                        leftShieldObject.SetActive(true);
                    }
                }
                else
                {
                    // [방패를 끌 때] 손가락 중 하나라도 0.2 이하로 '확실히' 펴지면 꺼짐
                    if (indexCurled < 0.2f || middleCurled < 0.2f || ringCurled < 0.2f)
                    {
                        leftShieldObject.SetActive(false);
                    }
                }
            }
            else
            {
                // 트래킹이 끊기면 안전하게 끔
                leftShieldObject.SetActive(false);
            }
        }
    }
}