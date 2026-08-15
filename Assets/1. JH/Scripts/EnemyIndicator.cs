using UnityEngine;

public class EnemyIndicator : MonoBehaviour
{
    [Header("연결 필수")]
    public Transform playerCamera;
    public GameObject indicatorArrow;

    [Header("설정")]
    public float distanceFromCamera = 1.2f; // 눈앞 1.2m
    public float heightOffset = -0.1f;      // 눈높이 살짝 아래

    void Start()
    {
        if (indicatorArrow != null) indicatorArrow.SetActive(true);
    }

    void LateUpdate() // ⭐ 카메라가 이동한 후 마지막에 따라가도록 LateUpdate 사용!
    {
        if (playerCamera == null || indicatorArrow == null) return;

        GameObject nearestEnemy = FindNearestEnemy();

        if (nearestEnemy != null)
        {
            if (!indicatorArrow.activeSelf) indicatorArrow.SetActive(true);

            // 1. 카메라 정면 눈앞에 위치 완벽 고정
            Vector3 targetPos = playerCamera.position + (playerCamera.forward * distanceFromCamera);
            targetPos += playerCamera.up * heightOffset; // 고개를 숙여도 시야에 맞게 조정
            indicatorArrow.transform.position = targetPos;

            // 2. 가장 가까운 적을 향해 화살표 회전 (바닥/하늘 보지 않도록 Y축 평면 회전)
            Vector3 dirToEnemy = nearestEnemy.transform.position - indicatorArrow.transform.position;
            dirToEnemy.y = 0;

            if (dirToEnemy != Vector3.zero)
            {
                indicatorArrow.transform.rotation = Quaternion.LookRotation(dirToEnemy);
            }
        }
        else
        {
            // 적과 보스가 모두 죽었을 때만 화살표 숨김
            if (indicatorArrow.activeSelf) indicatorArrow.SetActive(false);
        }
    }

    GameObject FindNearestEnemy()
    {
        // ⭐ 일반 적(Enemy)과 보스(Boss)를 모두 찾아냅니다!
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject[] bosses = GameObject.FindGameObjectsWithTag("Boss");

        GameObject nearest = null;
        float minDistance = Mathf.Infinity;

        // 일반 적 검사
        foreach (GameObject enemy in enemies)
        {
            float dist = Vector3.Distance(playerCamera.position, enemy.transform.position);
            if (dist < minDistance) { minDistance = dist; nearest = enemy; }
        }

        // 보스 검사
        foreach (GameObject boss in bosses)
        {
            float dist = Vector3.Distance(playerCamera.position, boss.transform.position);
            if (dist < minDistance) { minDistance = dist; nearest = boss; }
        }

        return nearest;
    }
}