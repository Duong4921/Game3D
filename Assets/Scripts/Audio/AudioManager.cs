using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Áp dụng Singleton Pattern để có thể gọi âm thanh từ bất kỳ script nào
    public static AudioManager Instance;

    [Header("--- LOA PHÁT THANH ---")]
    [Tooltip("Kéo thả AudioSource dùng để phát nhạc nền vào đây")]
    public AudioSource bgmSource;
    [Tooltip("Kéo thả AudioSource dùng để phát tiếng động (SFX) vào đây")]
    public AudioSource sfxSource;

    [Header("--- BẢN NHẠC ---")]
    public AudioClip backgroundMusic;

    private void Awake()
    {
        // Khởi tạo Singleton và giữ cho Nhạc nền không bị ngắt khi qua Scene khác
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayBGM(backgroundMusic);
    }

    /// <summary>
    /// Phát nhạc nền (Lặp lại liên tục)
    /// </summary>
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource == null) return;
        
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    /// <summary>
    /// Phát âm thanh hiệu ứng (Phát 1 lần, có thể phát chồng chéo nhiều tiếng súng cùng lúc)
    /// </summary>
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null || sfxSource == null) return;
        
        // Dùng PlayOneShot để tiếng súng bắn liên thanh không bị đứt quãng
        sfxSource.PlayOneShot(clip, volume);
    }
}
