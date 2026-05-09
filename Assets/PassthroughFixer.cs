using UnityEngine;

public class PassthroughFixer : MonoBehaviour
{
    void Start()
    {
        // 1. 카메라 설정 강제 고정
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0); // 완전 투명
        }

        // 2. 메타 오큘러스 매니저에게 패스스루 강제 명령
        var manager = FindFirstObjectByType<OVRManager>();
        if (manager != null)
        {
            manager.isInsightPassthroughEnabled = true;
        }
    }
}