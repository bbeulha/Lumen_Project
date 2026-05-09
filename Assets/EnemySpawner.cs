using UnityEngine;
using Meta.XR.MRUtilityKit; // 최신 버전 MRUK 네임스페이스

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; // 여기에 아까 만든 Enemy_Drone 프리팹을 넣을 겁니다!

    void Start()
    {
        // 방 데이터 로딩이 끝나면 SpawnEnemyOnDesk 함수를 실행
        MRUK.Instance.RegisterSceneLoadedCallback(SpawnEnemyOnDesk);
    }

    void SpawnEnemyOnDesk()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        // 방 안의 모든 앵커(사물)를 검색
        foreach (var anchor in room.Anchors)
        {
            // 라벨이 "TABLE"인 사물을 찾았다면?
            if (anchor.HasLabel("TABLE"))
            {
                // 1. 책상의 중앙 좌표를 가져옵니다.
                Vector3 tablePos = anchor.transform.position;

                // 2. 책상 표면보다 30cm(0.3f) 위로 띄워서 소환할 위치를 계산합니다.
                Vector3 spawnPos = new Vector3(tablePos.x, tablePos.y + 0.3f, tablePos.z);

                // 3. 적 프리팹을 해당 위치에 생성!
                Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

                Debug.Log("책상 위에 적 소환 완료!");
                break; // 하나만 소환하고 끝냅니다.
            }
        }
    }
}