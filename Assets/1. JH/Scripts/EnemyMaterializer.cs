using UnityEngine;

public class EnemyMaterializer : MonoBehaviour
{
    private MeshRenderer meshRenderer;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        // 처음에는 적이 보이지 않도록 설정
        meshRenderer.enabled = false;
    }

    // 시선 조명이 닿았을 때 호출됨
    public void Materialize()
    {
        meshRenderer.enabled = true;
        // 여기에 나중에 실체화 사운드나 이펙트를 추가
    }

    // 시선 조명이 벗어났을 때 호출됨
    public void Dissolve()
    {
        meshRenderer.enabled = false;
    }
}