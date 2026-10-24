using UnityEngine;
using OVR;

public class HandWeaponManager : MonoBehaviour
{
    public OVRHand rightHand;
    public GameObject bladeObject;
    public LineRenderer laserLine;
    public PlayerWeapon playerWeapon;

    [Header("Audio Settings")]
    public AudioSource laserAudioSource;

    [Header("Weapon Stats")]
    public int laserDamage = 15;
    public int bladeDamage = 35;
    public float laserThickness = 0.02f;

    [Header("Laser Settings")]
    public float laserAttackInterval = 0.5f;
    private float laserTimer = 0f;

    [HideInInspector] public bool isPinching;
    private bool wasPinching = false;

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

            // ⭐ [소리 로직]
            if (isPinching && !wasPinching)
            {
                if (laserAudioSource != null && !laserAudioSource.isPlaying) laserAudioSource.Play();
            }
            else if (!isPinching && wasPinching)
            {
                if (laserAudioSource != null) laserAudioSource.Stop();
            }
            wasPinching = isPinching;

            // --- ⭐ 레이저 발사 및 타격 로직 ---
            if (isPinching && laserLine != null)
            {
                laserLine.SetPosition(0, rightHand.PointerPose.position);
                RaycastHit hit;

                if (Physics.Raycast(rightHand.PointerPose.position, rightHand.PointerPose.forward, out hit, 10f))
                {
                    laserLine.SetPosition(1, hit.point);

                    // ⭐ 1. 적(Enemy) 또는 보스(Boss) 공격 판정
                    if (hit.collider.CompareTag("Enemy") || hit.collider.CompareTag("Boss"))
                    {
                        EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
                        if (enemy != null && laserTimer >= laserAttackInterval)
                        {
                            playerWeapon.DealDamage(enemy);
                            laserTimer = 0f;
                        }
                    }

                    // ⭐ 2. 아이템(Item) 획득 판정 추가!
                    else if (hit.collider.CompareTag("Item"))
                    {
                        ItemEffect item = hit.collider.GetComponentInParent<ItemEffect>();
                        if (item != null)
                        {
                            // 레이저가 닿으면 ItemEffect.cs 안에 있는 CollectItem() 함수를 호출해서 먹음 처리!
                            // (주의: ItemEffect.cs에서 void CollectItem()을 public void CollectItem()으로 바꿔주셔야 합니다.)
                            item.CollectItem();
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
            if (laserAudioSource != null && laserAudioSource.isPlaying) laserAudioSource.Stop();
            wasPinching = false;
        }
    }
}