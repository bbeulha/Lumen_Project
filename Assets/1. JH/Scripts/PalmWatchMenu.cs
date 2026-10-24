using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.Input;

public class PalmWatchMenu : MonoBehaviour
{
    [Header("⭐ 필수 연결 오브젝트")]
    public OVRHand leftHand;
    public Transform playerCamera;
    public InGameMenuManager menuManager;

    [Header("⭐ 논문 기반 제스처 인식 조건 (식 4)")]
    [Tooltip("HMD 전방과 손 위치 사이의 허용 각도 (Theta_th = 45도)")]
    public float headGazeThreshold = 45f;

    [Tooltip("손바닥이 HMD를 향하는 내적 허용치 (D_th = 0.6)")]
    [Range(0f, 1f)]
    public float palmFacingThreshold = 0.6f;

    [Tooltip("핀치 최대 유지 시간 (t_th = 0.4초)")]
    public float maxPinchDuration = 0.4f;

    public float cooldownTime = 0.5f;

    public enum PalmAxis { MinusUp, MinusForward, Up, Forward }
    public PalmAxis palmAxis = PalmAxis.MinusUp;

    private bool isReadyForPinch = false;
    private bool wasPinching = false;
    private float pinchStartTime = 0f;
    private bool ignoreCurrentPinch = false; // P_n 조건(새로운 핀치)을 위한 플래그
    private float lastToggleTime = 0f;

    void Update()
    {
        if (leftHand == null || !leftHand.IsTracked || playerCamera == null || menuManager == null) return;

        // 메뉴 연속 호출 방지 쿨다운
        if (Time.time - lastToggleTime < cooldownTime)
        {
            wasPinching = leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);
            return;
        }

        // ==========================================================
        // 1. 시선 판정 (Head-gaze) - 논문 식(2)
        // ==========================================================
        Vector3 h = playerCamera.forward; // HMD 전방 방향 벡터
        Vector3 g = (leftHand.transform.position - playerCamera.position).normalized; // HMD에서 왼손을 향하는 방향 벡터
        float theta = Vector3.Angle(h, g); // 두 벡터 사이의 각도 (내부적으로 아크코사인 계산)
        bool isLookingAtHand = theta <= headGazeThreshold;

        // ==========================================================
        // 2. 손바닥 지향 방향 판정 - 논문 식(3)
        // ==========================================================
        Vector3 p_hat = GetPalmNormal(); // 왼손 손바닥의 방향 단위벡터
        Vector3 q_hat = (playerCamera.position - leftHand.transform.position).normalized; // 손 위치에서 HMD를 향하는 방향 단위벡터
        float D = Vector3.Dot(p_hat, q_hat); // 내적 계산
        bool isPalmFacing = D >= palmFacingThreshold;

        // 현재 검지 핀치 상태 확인
        bool isPinching = leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        // 시선(Theta <= 45)과 손바닥 방향(D >= 0.6) 조건을 모두 만족할 때만 입력 판정 활성화
        if (isLookingAtHand && isPalmFacing)
        {
            // ==========================================================
            // 3. 새롭게 발생한 핀치 판정 (P_n)
            // ==========================================================
            // 손가락을 구부린 상태에서 시야 영역으로 진입한 경우 비의도적 호출을 방지하기 위해 무시
            if (!isReadyForPinch && isPinching)
            {
                ignoreCurrentPinch = true;
            }
            else if (!isPinching)
            {
                isReadyForPinch = true;
                ignoreCurrentPinch = false;
            }

            // 올바르게 시야 내에서 새로 시작된 핀치일 경우에만 시간 측정
            if (isReadyForPinch && !ignoreCurrentPinch)
            {
                if (isPinching && !wasPinching)
                {
                    pinchStartTime = Time.time; // 핀치 시작 시간 기록
                }
                else if (!isPinching && wasPinching)
                {
                    // ==========================================================
                    // 4. 핀치 지속 시간 판정 (t_p) 및 최종 식(4) 판정
                    // ==========================================================
                    float t_p = Time.time - pinchStartTime;

                    // t_p <= 0.4초 이하인 경우에만 최종 메뉴 호출
                    if (t_p <= maxPinchDuration)
                    {
                        lastToggleTime = Time.time;
                        menuManager.OpenMenu();
                        Debug.Log($"🟢 [메뉴 호출] 논문 식(4) 충족: Theta={theta:F1}, D={D:F2}, t_p={t_p:F2}");
                    }
                    else
                    {
                        Debug.Log($"🟡 [메뉴 무시] 핀치 시간 초과 (t_p={t_p:F2} > {maxPinchDuration}) - 방패로 분기");
                    }
                }
            }
        }
        else
        {
            // 시야를 벗어나거나 손바닥을 돌리면 핀치 상태 초기화 (조건 미충족 시 방패 전개로 분기 허용)
            isReadyForPinch = false;
            ignoreCurrentPinch = false;
        }

        wasPinching = isPinching;
    }

    private Vector3 GetPalmNormal()
    {
        // 손목 모델의 축 방향에 따라 손바닥 수직 벡터 반환 (기존 코드 유지)
        switch (palmAxis)
        {
            case PalmAxis.MinusUp: return -leftHand.transform.up;
            case PalmAxis.MinusForward: return -leftHand.transform.forward;
            case PalmAxis.Up: return leftHand.transform.up;
            case PalmAxis.Forward: return leftHand.transform.forward;
            default: return -leftHand.transform.up;
        }
    }
}