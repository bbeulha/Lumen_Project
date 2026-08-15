using UnityEngine;

public class WristMenuController : MonoBehaviour
{
    [Header("연결 설정")]
    public Transform playerHead; // 플레이어의 시선 (CenterEyeAnchor)
    public GameObject menuCanvas; // 켜고 끌 손목 UI 캔버스

    [Header("인식 각도")]
    public float showAngle = 45f; // 손등과 시선이 마주보는 허용 각도

    void Update()
    {
        if (playerHead == null || menuCanvas == null) return;

        // 왼손(현재 오브젝트)의 위쪽 방향과, 카메라가 바라보는 방향 사이의 각도를 계산합니다.
        float angle = Vector3.Angle(transform.up, playerHead.forward);

        // 시계를 보듯 손등을 눈앞으로 들어올려서 마주보면 (각도가 45도 이내로 좁혀지면)
        if (angle < showAngle)
        {
            menuCanvas.SetActive(true); // 켜기
        }
        else
        {
            menuCanvas.SetActive(false); // 끄기
        }
    }
}