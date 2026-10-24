using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("배경 음악 (BGM) 플레이어")]
    public AudioSource bgmSource;

    [Header("씬/상황별 BGM 클립들")]
    public AudioClip titleBgm;  // 타이틀 씬 음악
    public AudioClip battleBgm; // 일반 전투 씬 음악
    public AudioClip bossBgm;   // ⭐ 보스전 음악
    public AudioClip endingBgm; // ⭐ 엔딩 씬 음악
    public AudioClip gameOverBgm;

    [Header("SFX - 무기 & 방패 (Force Field 에셋)")]
    public AudioClip laserShootClip;
    public AudioClip shieldBlockClip;
    public AudioClip spawnWarningClip;

    [Header("SFX - 타격 & 몬스터 (Deadly Kombat 에셋)")]
    public AudioClip enemyHitClip;
    public AudioClip meleeAttackClip;

    [Header("기본 BGM 볼륨")]
    public float currentBgmVolume = 1.0f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬이 바뀌어도 파괴되지 않음!
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayBGM(AudioClip newClip)
    {
        if (bgmSource == null || newClip == null) return;
        if (bgmSource.clip == newClip && bgmSource.isPlaying) return;

        // ⭐ 이전 씬에서 코루틴 등으로 꼬인 소리를 강제 초기화!
        StopAllCoroutines();
        bgmSource.volume = currentBgmVolume;
        bgmSource.mute = false;

        bgmSource.Stop();
        bgmSource.clip = newClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void ForcePlayBGM(AudioClip newClip)
    {
        // 1번 용의자: 오디오 소스 자체가 씬 전환 중 파괴됨
        if (bgmSource == null)
        {
            Debug.LogError("🚨 원인 1: bgmSource가 파괴되었거나 연결이 풀렸습니다! (AudioSource가 SoundManager와 같은 오브젝트에 있는지 확인하세요)");
            return;
        }

        // 2번 용의자: 타이틀 씬의 매니저에 BGM이 안 들어있음
        if (newClip == null)
        {
            Debug.LogError("🚨 원인 2: 재생하려는 BGM 클립이 비어있습니다! (반드시 '타이틀 씬'에 있는 SoundManager 인스펙터를 채워야 합니다)");
            return;
        }

        StopAllCoroutines();
        bgmSource.volume = currentBgmVolume;
        bgmSource.mute = false;

        // ⭐ 3번 용의자 (가장 유력): 3D 사운드로 설정되어 거리가 멀어져서 소리가 안 들림!
        // VR 환경에서 씬이 바뀌면 플레이어 좌표가 바뀌므로, BGM이 저 멀리 우주에서 재생되고 있을 수 있습니다. 무조건 귀에 때려 박는 2D 사운드(0f)로 강제 고정합니다.
        bgmSource.spatialBlend = 0f;

        bgmSource.Stop();
        bgmSource.clip = newClip;
        bgmSource.loop = true;
        bgmSource.Play();
        Debug.Log($"🎵 BGM 강제 교체 및 정상 재생 완료: {newClip.name}");
    }

    // ⭐ 3D 효과음 재생 (소리가 난 위치에서 들림)
    public void PlaySFX(AudioClip clip, Vector3 position, float volume = 1.0f)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, position, volume);
        }
    }

    // ⭐ 2D 효과음 재생 (버튼 클릭, 레벨업 등 귀에 바로 들리는 소리)
    public void Play2DSFX(AudioClip clip, float volume = 1.0f)
    {
        if (clip != null && bgmSource != null)
        {
            bgmSource.PlayOneShot(clip, volume);
        }
    }
}