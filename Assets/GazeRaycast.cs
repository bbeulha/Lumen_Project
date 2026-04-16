using UnityEngine;

public class GazeRaycast : MonoBehaviour
{
    public float lightRange = 25f; // 조명이 닿는 거리
    public LayerMask enemyLayer;   // 적군만 골라낼 레이어
    private GameObject lastTarget; // 직전에 비췄던 적 저장
    public float sphereRadius = 3.0f; // 시선의 두께

    void Update()
    {
        // 시선 방향으로 레이를 쏩니다.
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.SphereCast(ray, sphereRadius, out hit, lightRange, enemyLayer))
        {
            // 적을 발견했을 때
            GameObject currentTarget = hit.collider.gameObject;

            // 새로운 적이라면 실체화 함수 호출
            if (currentTarget != lastTarget)
            {
                currentTarget.SendMessage("Materialize", SendMessageOptions.DontRequireReceiver);
                lastTarget = currentTarget;
            }
        }
        else if (lastTarget != null)
        {
            // 시선을 돌렸을 때 다시 은신(Dissolve) 처리
            lastTarget.SendMessage("Dissolve", SendMessageOptions.DontRequireReceiver);
            lastTarget = null;
        }
    }
}