using UnityEngine;

public class SimpleEnemyAI : MonoBehaviour
{
    public GameObject bulletPrefab; 
    public float bulletSpeed = 2f;

    private Transform playerCamera;
    private float timer = 0f;

    void Start()
    {
        // 씬에서 플레이어 카메라 찾기
        if (Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }
    }

    void Update()
    {
        if (playerCamera != null)
        {
            // 1. 플레이어 바라보기
            transform.LookAt(playerCamera);

            // 2. 3초마다 총알 쏘기
            timer += Time.deltaTime;
            if (timer > 3f)
            {
                Shoot();
                timer = 0f;
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null)
        {
            // 총알 생성
            GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
            // 총알 앞으로 날리기 (Bullet 오브젝트에 Rigidbody가 꼭 있어야 합니다!)
            bullet.GetComponent<Rigidbody>().velocity = transform.forward * bulletSpeed;
        }
    }
}