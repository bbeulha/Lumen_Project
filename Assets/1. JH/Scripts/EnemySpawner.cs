using UnityEngine;
using Meta.XR.MRUtilityKit;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject[] enemyPrefabs;
    public GameObject warningEffect;
    public float spawnInterval = 5f;

    private bool isRoomReady = false;
    private float timer = 0f;

    void Start()
    {
        MRUK.Instance.RegisterSceneLoadedCallback(OnRoomLoaded);
    }

    void OnRoomLoaded()
    {
        isRoomReady = true;
    }

    void Update()
    {
        if (!isRoomReady || enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemyOnFurniture();
            timer = 0f;
        }
    }

    void SpawnEnemyOnFurniture()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();
        if (room == null) return;

        List<MRUKAnchor> validAnchors = new List<MRUKAnchor>();
        foreach (var anchor in room.Anchors)
        {
            if (anchor.HasLabel("TABLE") || anchor.HasLabel("WALL_ART") || anchor.HasLabel("WINDOW"))
            {
                validAnchors.Add(anchor);
            }
        }

        if (validAnchors.Count > 0)
        {
            MRUKAnchor selectedAnchor = validAnchors[Random.Range(0, validAnchors.Count)];
            Vector3 rawPos = selectedAnchor.transform.position + (selectedAnchor.transform.forward * 0.2f);

            Vector3 safePos = GetSafeSpawnPosition(rawPos);
            StartCoroutine(SpawnWithWarning(safePos));
        }
    }

    IEnumerator SpawnWithWarning(Vector3 pos)
    {
        GameObject marker = null;
        if (warningEffect != null)
        {
            marker = Instantiate(warningEffect, pos, Quaternion.identity);
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlaySFX(SoundManager.Instance.spawnWarningClip, pos);
        }

        yield return new WaitForSeconds(1.5f);

        if (marker != null) Destroy(marker);

        // 1. 적 소환! (Instantiate 결과를 enemy 변수에 담음)
        GameObject prefabToSpawn = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        GameObject enemy = Instantiate(prefabToSpawn, pos, Quaternion.identity);

        // ⭐ 2. [벽 부수기 파편 이펙트 실행!] (여기가 추가된 부분입니다!)
        WallBreakEffect breakEffect = GetComponent<WallBreakEffect>();
        if (breakEffect != null && Camera.main != null)
        {
            // 적이 나온 위치(pos)에서 내 카메라(방 중앙) 쪽으로 파편 8개를 콰쾅 튀깁니다!
            breakEffect.Explode(pos, Camera.main.transform.position);
        }
    }

    Vector3 GetSafeSpawnPosition(Vector3 originalPos)
    {
        Vector3 safePos = originalPos;
        int maxAttempts = 10;

        for (int i = 0; i < maxAttempts; i++)
        {
            if (!Physics.CheckSphere(safePos, 0.6f))
            {
                return safePos;
            }

            float randomX = Random.Range(-0.8f, 0.8f);
            float randomZ = Random.Range(-0.8f, 0.8f);
            safePos += new Vector3(randomX, 0f, randomZ);
        }

        return safePos;
    }
}