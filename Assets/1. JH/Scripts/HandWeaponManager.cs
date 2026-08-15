using UnityEngine;
using OVR;

public class HandWeaponManager : MonoBehaviour
{
    public OVRHand rightHand;
    public GameObject bladeObject;
    public LineRenderer laserLine;
    public PlayerWeapon playerWeapon;

    [Header("Audio Settings")]
    public AudioSource laserAudioSource; // ⭐ 여기 Inspector에 Audio Source를 넣어주면 됩니다!

    [Header("Weapon Stats")]
    public int laserDamage = 15;
    public int bladeDamage = 35;
    public float laserThickness = 0.02f;

    [Header("Laser Settings")]
    public float laserAttackInterval = 0.5f;
    private float laserTimer = 0f;

    [HideInInspector] public bool isPinching;
    private bool wasPinching = false; // ⭐ 이전 프레임의 핀치 상태 기억용

    void Start()
    {
        if (laserLine != null)
        {
            laserLine.startWidth = laserThickness;
            laserLine.endWidth = laserThickness;
            laserLine.enabled = false;
        }
    }

    void Update()
    {
        laserTimer += Time.deltaTime;

        if (rightHand != null && rightHand.IsTracked)
        {
            transform.position = rightHand.transform.position;
            transform.rotation = rightHand.transform.rotation * Quaternion.Euler(0, 0, 90);

            isPinching = rightHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

            if (bladeObject != null) bladeObject.SetActive(!isPinching);
            if (laserLine != null) laserLine.enabled = isPinching;

            laserLine.startWidth = laserThickness;
            laserLine.endWidth = laserThickness;

            // ⭐ [소리 칼같이 끊는 핵심 로직!]
            if (isPinching && !wasPinching)
            {
                // 핀치를 방금 시작함 -> 지이잉 소리 켜기!
                if (laserAudioSource != null && !laserAudioSource.isPlaying) laserAudioSource.Play();
            }
            else if (!isPinching && wasPinching)
            {
                // 핀치를 방금 놓음 -> 소리 즉시 끄기!
                if (laserAudioSource != null) laserAudioSource.Stop();
            }
            wasPinching = isPinching; // 상태 업데이트

            // --- (이하 레이저 발사 및 타격 로직 동일) ---
            if (isPinching && laserLine != null)
            {
                laserLine.SetPosition(0, rightHand.PointerPose.position);
                RaycastHit hit;

                if (Physics.Raycast(rightHand.PointerPose.position, rightHand.PointerPose.forward, out hit, 10f))
                {
                    laserLine.SetPosition(1, hit.point);
                    if (hit.collider.CompareTag("Enemy"))
                    {
                        EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
                        if (enemy != null && laserTimer >= laserAttackInterval)
                        {
                            playerWeapon.DealDamage(enemy);
                            laserTimer = 0f;
                        }
                    }
                }
                else
                {
                    laserLine.SetPosition(1, rightHand.PointerPose.position + rightHand.PointerPose.forward * 10f);
                }
            }
        }
        else
        {
            // 손 인식 끊기면 소리도 안전하게 끄기
            if (laserAudioSource != null && laserAudioSource.isPlaying) laserAudioSource.Stop();
            wasPinching = false;
        }
    }
}