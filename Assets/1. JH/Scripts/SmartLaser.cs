using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class SmartLaser : MonoBehaviour
{
    [Header("⭐ RightHandAnchor 연결 필수!")]
    public Transform rightHandAnchor;

    [Header("레이저 설정")]
    public LineRenderer lineRenderer;
    public float maxDistance = 5.0f;

    private bool wasPinching = false;

    void Start()
    {
        if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();

        if (lineRenderer != null)
        {
            lineRenderer.useWorldSpace = true;
            lineRenderer.startWidth = 0.005f;
            lineRenderer.endWidth = 0.005f;
        }
    }

    void LateUpdate()
    {
        if (rightHandAnchor == null || lineRenderer == null) return;

        lineRenderer.enabled = true;

        Vector3 startPos = rightHandAnchor.position;
        Vector3 forwardDir = rightHandAnchor.forward;

        lineRenderer.SetPosition(0, startPos);

        Ray ray = new Ray(startPos, forwardDir);
        Vector3 finalHitPoint = startPos + forwardDir * maxDistance;

        // 1. 유니티 UI 시스템(EventSystem)을 통해 레이저가 닿는 정확한 UI 오브젝트 감지
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = new Vector2(Screen.width / 2f, Screen.height / 2f); // 화면 중앙 기준 레이캐스트

        List<RaycastResult> uiResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, uiResults);

        GameObject hitUIObject = null;

        if (uiResults.Count > 0)
        {
            // UI에 명확히 닿았을 때, 선의 끝점을 그 UI의 월드 좌표로 정확히 일치시킴! (오차 완전 제로)
            hitUIObject = uiResults[0].gameObject;
            finalHitPoint = hitUIObject.transform.position;
        }
        else
        {
            // UI가 아니면 일반 3D 오브젝트/벽 검사
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, maxDistance, ~LayerMask.GetMask("Ignore Raycast"), QueryTriggerInteraction.Collide))
            {
                finalHitPoint = hit.point;
                hitUIObject = hit.collider.gameObject;
            }
        }

        // 선의 끝점을 맞춤형 좌표로 고정
        lineRenderer.SetPosition(1, finalHitPoint);

        // 2. ⭐ [핀치 클릭 강제 처리] 
        // 퀘스트 맨손 핀치 동작이 감지되었을 때(또는 현재 핀치 중일 때) UI의 OnClick을 강제로 실행!
        bool currentPinch = IsPinching();

        if (hitUIObject != null && currentPinch && !wasPinching)
        {
            // 버튼 컴포넌트가 있거나 클릭 가능한 오브젝트라면 마우스 클릭 이벤트를 강제로 때려 박음
            ExecuteEvents.Execute(hitUIObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);

            // 버튼 색상(Pressed Color)이 바뀌도록 다운 이벤트도 같이 전달
            ExecuteEvents.Execute(hitUIObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
        }
        else if (hitUIObject != null && !currentPinch && wasPinching)
        {
            ExecuteEvents.Execute(hitUIObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerUpHandler);
        }

        wasPinching = currentPinch;
    }

    // 퀘스트 맨손 핀치 제스처를 감지하는 판정부 (현재 사용 중인 인풋 시스템에 맞춰 반환값 설정 가능)
    bool IsPinching()
    {
        // 만약 OVRInput을 쓰고 있다면: OVRInput.Get(OVRInput.Button.SecondaryIndexTrigger) 또는 핀치 제스처 값
        // 당장 테스트를 원하시면 Input.GetMouseButton(0) (마우스 클릭)이나 특정 키로 테스트해 보실 수 있습니다.

        // ⭐ 예시 (유니티 New Input System 또는 일반 핀치 액션 연동 구간):
        return Input.GetKey(KeyCode.Space) || OVRInput.Get(OVRInput.Axis1D.SecondaryHandTrigger) > 0.8f;
    }
}