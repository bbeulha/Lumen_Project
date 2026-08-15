using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        // 씬에 있는 메인 카메라(퀘스트 플레이어의 눈)를 자동으로 찾습니다.
        cam = Camera.main.transform;
    }

    void Update()
    {
        if (cam != null)
        {
            // 글씨가 거울처럼 뒤집히지 않도록, 카메라의 반대 방향을 정면으로 삼습니다!
            transform.rotation = Quaternion.LookRotation(transform.position - cam.position);
        }
    }
}