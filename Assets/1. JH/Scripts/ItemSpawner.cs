using UnityEngine;
using Meta.XR.MRUtilityKit;
using System.Collections.Generic;
using System.Collections;

public class ItemSpawner : MonoBehaviour
{
    [Header("아이템 프리팹들")]
    public GameObject[] itemPrefabs;

    [Header("시각적 예고 마커 (빛기둥 프리팹)")]
    public GameObject portalMarkerPrefab; // ⭐ 가구 위에 3초 동안 세워둘 빛기둥 오브젝트!

    [Header("스폰 설정")]
    public float spawnInterval = 20f;     // 20초 주기
    public int maxItemsOnMap = 3;
    public float warningDuration = 3f;    // 빛기둥 예고 시간 (3초)

    private bool isRoomReady = false;
    private float timer = 0f;

    void Start()
    {
        if (MRUK.Instance != null)
        {
            MRUK.Instance.RegisterSceneLoadedCallback(OnRoomLoaded);
        }
        else
        {
            isRoomReady = true;
        }
    }

    void OnRoomLoaded() => isRoomReady = true;

    void Update()
    {
        if (!isRoomReady || itemPrefabs == null || itemPrefabs.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            StartCoroutine(SpawnPortalRoutine());
            timer = 0f;
        }
    }

    IEnumerator SpawnPortalRoutine()
    {
        if (GameObject.FindGameObjectsWithTag("Item").Length >= maxItemsOnMap) yield break;
        if (MRUK.Instance == null || MRUK.Instance.GetCurrentRoom() == null) yield break;

        MRUKRoom room = MRUK.Instance.GetCurrentRoom();
        List<MRUKAnchor> candidateAnchors = new List<MRUKAnchor>();

        foreach (var anchor in room.Anchors)
        {
            if (anchor.HasLabel("TABLE") || anchor.HasLabel("COUCH") || anchor.HasLabel("BED"))
                candidateAnchors.Add(anchor);
        }

        if (candidateAnchors.Count == 0) yield break;

        // 1. 타겟 가구 선정
        MRUKAnchor targetAnchor = candidateAnchors[Random.Range(0, candidateAnchors.Count)];
        Vector3 spawnPos = targetAnchor.transform.position + (Vector3.up * 0.25f);

        // 2. [빛기둥 생성] 가구 위치에 하이테크 빛기둥 꽂기!
        GameObject beamInstance = null;
        if (portalMarkerPrefab != null)
        {
            // 가구 위치에 빛기둥 생성 (빛기둥이 길쭉하다면 가구 중앙에 예쁘게 꽂히도록 높이 조절 가능)
            beamInstance = Instantiate(portalMarkerPrefab, targetAnchor.transform.position, Quaternion.identity);
        }

        // 3. [3D 공간 경고음] 소리가 나는 방향을 고개 돌려 찾게 만듦!
        if (SoundManager.Instance != null && SoundManager.Instance.spawnWarningClip != null)
        {
            SoundManager.Instance.PlaySFX(SoundManager.Instance.spawnWarningClip, spawnPos, 1.5f);
        }
        Debug.Log($"⚠️ [빛기둥 예고] '{targetAnchor.name}' 가구 위로 3초 뒤 보급품 투하 시작!");

        // 4. 3초 동안 대기
        float elapsed = 0f;
        while (elapsed < warningDuration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 5. [빛기둥 제거] 아이템이 떨어질 시간이 되면 빛기둥 싹 소멸!
        if (beamInstance != null)
        {
            Destroy(beamInstance);
        }

        // 6. [실제 아이템 투하] 정확히 그 가구 위에 아이템 생성!
        GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
        if (prefab != null)
        {
            GameObject item = Instantiate(prefab, spawnPos, Quaternion.identity);
            item.tag = "Item";

            if (SoundManager.Instance != null && SoundManager.Instance.shieldBlockClip != null)
            {
                SoundManager.Instance.PlaySFX(SoundManager.Instance.shieldBlockClip, spawnPos, 1.0f);
            }

            Debug.Log($"🎁 [포탈 투하 완료!] '{targetAnchor.name}' 가구 위에 아이템 등장!");
        }
    }
}