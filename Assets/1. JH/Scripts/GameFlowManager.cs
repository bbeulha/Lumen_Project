using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Meta.XR.MRUtilityKit; // ⭐ 메타 MRUK 공간 인식 사용!

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance;

    [Header("1. UI 텍스트 연결")]
    public Canvas introCanvas;          // 아까 만든 Intro_Canvas
    public TextMeshProUGUI introText;   // 캔버스 안의 TextMeshPro
    public float typingSpeed = 0.05f;   // 타자 속도 (0.05초당 1글자)

    [Header("2. 스토리 & 안내 대사 설정")]
    [TextArea(2, 4)] public string storyText = "차원의 균열이 열렸습니다.\n이곳을 침공하는 적들을 막아내야 합니다.";
    [TextArea(2, 4)] public string tutorialText = "조작 가이드\n오른손 그립: 무기 잡기\n트리거: 공격 / 왼손 핀치: 메뉴";
    [TextArea(1, 2)] public string startMsg = "적이 나타나기 시작합니다.\n행운을 빕니다!";

    [Header("3. 적 출현 & 보스 설정")]
    public MonoBehaviour enemySpawner;  // 일반 적 스포너
    public float timeToBoss = 60f;      // 보스 출현 시간 (초)
    public int killsToBoss = 15;        // 보스 출현 킬수
    private float currentTimer = 0f;
    private int currentKills = 0;
    private bool bossSpawned = false;

    [Header("4. 보스 프리팹")]
    public GameObject bossPrefab;       // 1.5배 뻥튀기 보스 몬스터

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (enemySpawner != null) enemySpawner.enabled = false;
        if (introCanvas != null) introCanvas.gameObject.SetActive(true);

        StartCoroutine(GameIntroRoutine());
    }

    IEnumerator GameIntroRoutine()
    {
        yield return StartCoroutine(TypeTextRoutine(storyText));
        yield return new WaitForSeconds(3f);

        yield return StartCoroutine(TypeTextRoutine(tutorialText));
        yield return new WaitForSeconds(5f);

        introText.color = Color.yellow;
        yield return StartCoroutine(TypeTextRoutine(startMsg));
        yield return new WaitForSeconds(2f);

        if (introCanvas != null) introCanvas.gameObject.SetActive(false);
        if (enemySpawner != null) enemySpawner.enabled = true;

        // ⭐ 전투 시작과 동시에 일반 전투 BGM 재생!
        if (SoundManager.Instance != null && SoundManager.Instance.battleBgm != null)
        {
            SoundManager.Instance.PlayBGM(SoundManager.Instance.battleBgm);
        }

        Debug.Log("🚀 인트로 종료! 적 전투 가동!");
    }

    // ⭐ [핵심 해결] 글자가 절대 깨지지 않는 TMP 공식 타자 효과 코드!
    IEnumerator TypeTextRoutine(string textToType)
    {
        if (introText == null) yield break;

        introText.text = textToType;        // 1. 처음에 완성된 전체 문장을 한 번에 입력 (그래픽 깨짐 원천 차단!)
        introText.maxVisibleCharacters = 0; // 2. 화면에 보이는 글자 수를 0개로 숨김!

        int totalChars = textToType.Length;
        for (int i = 0; i <= totalChars; i++)
        {
            introText.maxVisibleCharacters = i; // 3. 숨겨둔 글자를 한 글자씩 순서대로 켜줌!
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    void Update()
    {
        if (bossSpawned || enemySpawner == null || !enemySpawner.enabled) return;

        currentTimer += Time.deltaTime;
        if (currentTimer >= timeToBoss || currentKills >= killsToBoss)
        {
            SpawnBoss();
        }
    }

    public void AddKillCount()
    {
        if (bossSpawned) return;
        currentKills++;
    }

    // 🎬 보스 소환 & 씬 안에 숨어있는 모든 배틀 BGM 스피커 강제 사살!!
    void SpawnBoss()
    {
        // ⭐ [1차 철통 방어] 이미 보스가 소환됐으면 0.001초도 안 기다리고 바로 쫓아냅니다!
        if (bossSpawned) return;
        bossSpawned = true;

        if (enemySpawner != null) enemySpawner.enabled = false;

        // ⭐ [새벽 1시 무적 핵폭탄] 씬 전체를 스캔해서 몰래 전투 BGM을 틀고 있는 "모든" 스피커를 찾아냅니다!
        AudioSource[] allSpeakers = FindObjectsOfType<AudioSource>();
        foreach (AudioSource speaker in allSpeakers)
        {
            // 현재 소리 내고 있는 스피커는 일단 다 입을 막습니다!
            speaker.Stop();

            // ⭐ 특히 무한 반복(Loop) 중인 스피커라면(배경음악이라면) 다시는 켜지지 못하게 아예 전원을 꺼버립니다!!
            if (speaker.loop)
            {
                speaker.enabled = false;
                Debug.Log($"🔇 몰래 숨어서 배틀 BGM 틀던 스피커 색출 및 강제 종료: {speaker.gameObject.name}");
            }
        }

        // ⭐ [MRUK 방 정중앙 소환 기존 로직 그대로 유지]
        Vector3 spawnPosition = Vector3.zero;
        bool foundRoomCenter = false;

        if (MRUK.Instance != null && MRUK.Instance.GetCurrentRoom() != null)
        {
            MRUKRoom room = MRUK.Instance.GetCurrentRoom();
            if (room.FloorAnchor != null)
            {
                spawnPosition = room.FloorAnchor.transform.position;
                foundRoomCenter = true;
            }
            else
            {
                spawnPosition = room.GetRoomBounds().center;
                spawnPosition.y = 0f;
                foundRoomCenter = true;
            }
        }

        if (!foundRoomCenter) spawnPosition = Vector3.zero;

        // ⭐ [보스 눕방 완벽 해결!] 발밑이 바닥에 파묻히지 않도록 높이(y)를 1.2m 공중으로 띄웁니다!
        spawnPosition.y = 1.2f;

        // ⭐ 보스 생성! (모든 배틀 음악이 죽은 상태에서, 보스 몸통에 달린 오디오만 단독으로 보스 BGM을 재생합니다!)
        if (bossPrefab != null)
        {
            Instantiate(bossPrefab, spawnPosition, Quaternion.identity);
            Debug.Log("🚨 보스 단 1마리 소환 완료! (높이 1.2m 띄움 - 안 눕습니다!)");
        }

        // ⭐ [2차 철통 방어 - 핵심!] 보스를 불렀으니 이 매니저 스크립트의 Update 루프를 물리적으로 완전히 꺼버립니다!!
        this.enabled = false;
    }
    // 🎬 보스 처치 시 (엔딩 이동)
    public void OnBossCleared()
    {
        Time.timeScale = 1f;

        // 1. 꺼뒀던 사운드 매니저 스피커를 다시 켜줍니다!
        if (SoundManager.Instance != null && SoundManager.Instance.bgmSource != null)
        {
            SoundManager.Instance.bgmSource.enabled = true;

            // ⭐ [핵심 빠졌던 코드!!] 스피커를 켰으니 즉시 엔딩 BGM을 강제로 틀어줍니다!!
            if (SoundManager.Instance.endingBgm != null)
            {
                SoundManager.Instance.ForcePlayBGM(SoundManager.Instance.endingBgm);
                Debug.Log("🎵 엔딩 BGM으로 교체 완료!");
            }
        }

        // 2. 엔딩 씬으로 이동!
        SceneManager.LoadScene("EndingScene");
    }
}