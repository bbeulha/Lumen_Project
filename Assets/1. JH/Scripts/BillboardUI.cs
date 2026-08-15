using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    private Transform mainCamera;

    void Start()
    {
        // VR 메인 카메라(플레이어의 눈)를 자동으로 찾습니다.
        if (Camera.main != null)
        {
            mainCamera = Camera.main.transform;
        }
    }

    // 모든 이동이 끝난 후(LateUpdate)에 카메라를 바라보도록 회전시킵니다.
    void LateUpdate()
    {
        if (mainCamera != null)
        {
            // UI 캔버스가 항상 플레이어의 카메라 방향을 똑바로 향하게 180도 회전 보정!
            transform.LookAt(transform.position + mainCamera.forward);
        }
    }
}