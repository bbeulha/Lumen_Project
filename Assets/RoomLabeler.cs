using UnityEngine;
using TMPro; // 텍스트 제어용
using Meta.XR.MRUtilityKit;

public class RoomLabeler : MonoBehaviour
{
    public GameObject nameTagPrefab; // 아까 만든 NameTag 프리팹 넣을 곳

    void Start()
    {
        // 방 스캔 데이터가 불러와지면 라벨 붙이기 시작!
        MRUK.Instance.RegisterSceneLoadedCallback(AttachLabelsToFurniture);
    }

    void AttachLabelsToFurniture()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        foreach (var anchor in room.Anchors)
        {
            // 바닥(FLOOR), 천장(CEILING), 벽(WALL_FACE)에는 이름표를 안 붙임
            if (anchor.HasLabel("FLOOR") || anchor.HasLabel("CEILING") || anchor.HasLabel("WALL_FACE"))
                continue;

            // 1. 퀘스트가 인식한 사물의 라벨(이름) 가져오기
            string itemName = anchor.Label.ToString();

            // 2. 사물의 정중앙에서 위로 50cm(0.5f) 띄운 위치 계산
            Vector3 spawnPos = anchor.transform.position + new Vector3(0, 0.5f, 0);

            // 3. 이름표 생성!
            GameObject labelObj = Instantiate(nameTagPrefab, spawnPos, Quaternion.identity);

            // 4. 생성된 이름표의 글자를 실제 사물 이름으로 바꾸기
            labelObj.GetComponentInChildren<TextMeshPro>().text = itemName;

            Debug.Log(itemName + " 위에 이름표 부착 완료!");
        }
    }
}