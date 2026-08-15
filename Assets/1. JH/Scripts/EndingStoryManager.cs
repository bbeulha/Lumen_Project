using UnityEngine;
using TMPro;
using System.Collections;

public class EndingStoryManager : MonoBehaviour
{
    [Header("패널 연결")]
    public GameObject storyPanel;
    public GameObject endingPanel;

    [Header("스토리 텍스트 설정")]
    public TextMeshProUGUI storyText;

    [Tooltip("여기에 스토리 대사들을 한 줄씩 적어주세요!")]
    [TextArea(2, 5)]
    public string[] storyLines;

    public float typingSpeed = 0.06f;
    public float timeBetweenLines = 2.5f;

    [Header("⭐ 페이드 전환 설정 (NEW!)")]
    [Tooltip("화면이 서서히 사라지고 나타나는 시간 (초 단위)")]
    public float fadeDuration = 1.2f; // 1.2초 동안 부드럽게 전환!

    private CanvasGroup storyCanvasGroup;
    private CanvasGroup endingCanvasGroup;

    void Start()
    {
        Time.timeScale = 1f;
        // 1. 패널에 CanvasGroup 컴포넌트가 없으면 스크립트가 알아서 자동으로 붙여줍니다!
        storyCanvasGroup = GetOrAddCanvasGroup(storyPanel);
        endingCanvasGroup = GetOrAddCanvasGroup(endingPanel);

        // 2. 초기 상태 설정 (스토리는 선명하게, 엔딩은 완전 투명하게 숨김)
        if (storyPanel != null)
        {
            storyPanel.SetActive(true);
            storyCanvasGroup.alpha = 1f;
        }
        if (endingPanel != null)
        {
            endingPanel.SetActive(false);
            endingCanvasGroup.alpha = 0f;
        }

        // 스토리 연출 시작
        StartCoroutine(PlayStorySequence());
    }

    IEnumerator PlayStorySequence()
    {
        for (int i = 0; i < storyLines.Length; i++)
        {
            storyText.text = "";

            foreach (char c in storyLines[i].ToCharArray())
            {
                storyText.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }

            yield return new WaitForSeconds(timeBetweenLines);
        }

        // ⭐ 모든 스토리가 끝나면 부드러운 페이드 전환 코루틴 시작!
        StartCoroutine(FadeTransition());
    }

    // ⭐ 스킵(Skip) 버튼을 눌렀을 때도 부드럽게 전환됩니다!
    public void TransitionToEnding()
    {
        StopAllCoroutines(); // 진행 중인 타이핑 중단
        StartCoroutine(FadeTransition());
    }

    // 🎬 서서히 사라지고(Fade Out) 서서히 나타나는(Fade In) 마법의 코루틴!
    IEnumerator FadeTransition()
    {
        // 1. 스토리 패널이 1.2초 동안 서서히 어두워지며 사라집니다 (Fade Out)
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            if (storyCanvasGroup != null)
                storyCanvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            yield return null;
        }

        if (storyPanel != null) storyPanel.SetActive(false);

        // 2. 엔딩 패널을 켜고, 1.2초 동안 서서히 밝아지며 나타납니다 (Fade In)
        if (endingPanel != null)
        {
            endingPanel.SetActive(true);
            if (endingCanvasGroup != null) endingCanvasGroup.alpha = 0f;
        }

        timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            if (endingCanvasGroup != null)
                endingCanvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }

        // 완벽하게 선명한 상태로 고정
        if (endingCanvasGroup != null) endingCanvasGroup.alpha = 1f;
    }

    // 편의 기능: 오브젝트에 CanvasGroup이 없으면 자동으로 생성해 주는 함수
    private CanvasGroup GetOrAddCanvasGroup(GameObject obj)
    {
        if (obj == null) return null;
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();
        return cg;
    }
}