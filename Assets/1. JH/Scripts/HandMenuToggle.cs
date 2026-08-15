using UnityEngine;
using OVR;

public class HandMenuToggle : MonoBehaviour
{
    public GameObject menuPanel;
    public OVRHand leftHand; // 왼손을 인스펙터에서 드래그

    void Update()
    {
        if (leftHand != null && leftHand.IsTracked)
        {
            // 손바닥이 위를 향하고 있는지 계산
            Vector3 palmNormal = leftHand.PointerPose.up; // 손바닥 방향
            Vector3 toCamera = Camera.main.transform.position - leftHand.transform.position;

            // 손바닥이 카메라(내 얼굴)를 향하고 있으면 메뉴 토글
            if (Vector3.Dot(palmNormal.normalized, toCamera.normalized) > 0.8f)
            {
                if (!menuPanel.activeSelf) menuPanel.SetActive(true);
            }
            else
            {
                if (menuPanel.activeSelf) menuPanel.SetActive(false);
            }
        }
    }
}