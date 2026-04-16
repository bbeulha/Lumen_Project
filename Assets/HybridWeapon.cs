using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

public class HybridWeapon : MonoBehaviour
{
    public enum WeaponMode { Laser, Blade }

    [Header("Weapon Settings")]
    public WeaponMode currentMode = WeaponMode.Laser;
    public GameObject bladeObject;
    public GameObject laserVisual; // 레이저 시각 효과 오브젝트

    [Header("Blade Physics")]
    public float minSwingVelocity = 2.0f; // 타격 인정 최소 속도
    private bool isSwinging = false;
    private ActionBasedController controller;

    void Awake()
    {
        // 부모 오브젝트나 본인에게서 컨트롤러 컴포넌트를 찾습니다.
        controller = GetComponentInParent<ActionBasedController>();
    }

    void Update()
    {
        // 1. 모드에 따른 비주얼 활성화 관리
        UpdateModeVisuals();

        // 2. 디버그 모드 (스페이스바) 또는 실제 센서 속도 체크
        if (currentMode == WeaponMode.Blade)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                isSwinging = true;
                // 디버그 시 시각적 확인을 위해 로그 출력
                Debug.Log("<color=yellow>[Debug] 스페이스바 입력: 강제 휘두르기 상태</color>");
            }
            else
            {
                CheckDeviceVelocity();
            }
        }
    }

    void UpdateModeVisuals()
    {
        if (bladeObject != null) bladeObject.SetActive(currentMode == WeaponMode.Blade);
        if (laserVisual != null) laserVisual.SetActive(currentMode == WeaponMode.Laser);
    }

    void CheckDeviceVelocity()
    {
        // 오른쪽 컨트롤러 장치에서 직접 속도 값을 가져옵니다.
        InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (device.TryGetFeatureValue(CommonUsages.deviceVelocity, out Vector3 velocity))
        {
            isSwinging = velocity.magnitude > minSwingVelocity;

            if (isSwinging)
            {
                Debug.Log($"<color=cyan>휘두르기 감지!</color> 속도: {velocity.magnitude}");
            }
        }
    }

    // 실제 타격 판정 (Enemy 태그가 붙은 트리거와 충돌 시)
    private void OnTriggerStay(Collider other)
    {
        if (currentMode == WeaponMode.Blade && isSwinging && other.CompareTag("Enemy"))
        {
            Debug.Log("<color=green>★★★ 타격 성공! ★★★</color> 적에게 치명타를 입혔습니다.");

            // 실제 장비 착용 시 진동 피드백 (주석 해제하여 사용 가능)
            // if (controller != null) controller.SendHapticImpulse(0.7f, 0.1f);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // 충돌 범위에서 벗어나면 스윙 판정 초기화 (연타 방지 등)
        if (other.CompareTag("Enemy"))
        {
            isSwinging = false;
        }
    }
}