using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.Input;

public class PalmWatchMenu : MonoBehaviour
{
    [Header("⭐ 필수 연결 오브젝트")]
    public OVRHand leftHand;
    public Transform playerCamera;
    public InGameMenuManager menuManager;

    [Header("⭐ 제스처 인식 설정")]
    [Range(0f, 1f)]
    public float palmFacingThreshold = 0.6f;
    public float maxPinchDuration = 0.4f;
    public float cooldownTime = 0.5f;

    public enum PalmAxis { MinusUp, MinusForward, Up, Forward }
    public PalmAxis palmAxis = PalmAxis.MinusUp;

    private bool isReadyForPinch = false;
    private bool wasPinching = false;
    private float pinchStartTime = 0f;
    private bool ignoreCurrentPinch = false;
    private float lastToggleTime = 0f;

    void Update()
    {
        if (leftHand == null || !leftHand.IsTracked || playerCamera == null || menuManager == null) return;

        if (Time.time - lastToggleTime < cooldownTime)
        {
            wasPinching = leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);
            return;
        }

        Vector3 palmNormal = GetPalmNormal();
        Vector3 directionToCamera = (playerCamera.position - leftHand.transform.position).normalized;
        float dot = Vector3.Dot(palmNormal, directionToCamera);
        bool isLookingAtPalm = dot >= palmFacingThreshold;

        bool isPinching = leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        if (isLookingAtPalm)
        {
            if (!isReadyForPinch && isPinching)
            {
                ignoreCurrentPinch = true;
            }
            else if (!isPinching)
            {
                isReadyForPinch = true;
                ignoreCurrentPinch = false;
            }

            if (isReadyForPinch && !ignoreCurrentPinch)
            {
                if (isPinching && !wasPinching)
                {
                    pinchStartTime = Time.time;
                }
                else if (!isPinching && wasPinching)
                {
                    float pinchDuration = Time.time - pinchStartTime;

                    if (pinchDuration <= maxPinchDuration)
                    {
                        lastToggleTime = Time.time;

                        // ⭐ [핵심 변경] ToggleMenu가 아니라 'OpenMenu'를 호출! (열기만 가능!)
                        menuManager.OpenMenu();
                        Debug.Log($"🟢 [성공] 눈 바라보고 검지 핀치 -> 설정창 열기 성공! (닫기는 돌아가기 버튼 전용)");
                    }
                }
            }
        }
        else
        {
            isReadyForPinch = false;
            ignoreCurrentPinch = false;
        }

        wasPinching = isPinching;
    }

    private Vector3 GetPalmNormal()
    {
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