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

    [Header("SFX - 무기 & 방패 (Force Field 에셋)")]
    public AudioClip laserShootClip;
    public AudioClip shieldBlockClip;
    public AudioClip spawnWarningClip;

    [Header("SFX - 타격 & 몬스터 (Deadly Kombat 에셋)")]
    public AudioClip enemyHitClip;
    public AudioClip meleeAttackClip;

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

    // ⭐ BGM을 교체하는 함수 (기존 음악과 같으면 유지)
    public void PlayBGM(AudioClip newClip)
    {
        if (bgmSource == null || newClip == null) return;
        if (bgmSource.clip == newClip && bgmSource.isPlaying) return;

        bgmSource.Stop();
        bgmSource.clip = newClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // ⭐ [핵심 추가] 보스전/엔딩전처럼 무조건 음악을 새로 갈아치워야 할 때 쓰는 강제 재생 함수!
    public void ForcePlayBGM(AudioClip newClip)
    {
        if (bgmSource == null || newClip == null) return;

        bgmSource.Stop();
        bgmSource.clip = newClip;
        bgmSource.loop = true;
        bgmSource.Play();
        Debug.Log($"🎵 BGM 강제 교체 완료: {newClip.name}");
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