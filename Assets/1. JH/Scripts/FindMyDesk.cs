using UnityEngine;
using Meta.XR.MRUtilityKit;

public class FindMyDesk : MonoBehaviour
{
    void Start()
    {
        // 방 데이터 로딩이 끝나면 SearchForDesk 함수를 실행
        MRUK.Instance.RegisterSceneLoadedCallback(SearchForDesk);
    }

    void SearchForDesk()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        // 🚨 수정된 부분: GetRoomElements() 대신 Anchors 리스트를 사용합니다!
        foreach (var anchor in room.Anchors)
        {
            // 라벨에 "TABLE" (책상)이 포함되어 있는지 확인합니다.
            if (anchor.HasLabel("TABLE"))
            {
                // 책상을 찾으면 콘솔창에 위치를 띄웁니다!
                Debug.Log("야호! 내 책상을 찾았다! 위치는: " + anchor.transform.position);

                // 하나 찾았으니 반복문을 종료합니다.
                break;
            }
        }
    }
}