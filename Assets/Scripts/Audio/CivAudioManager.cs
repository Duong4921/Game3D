using UnityEngine;
using System.Collections.Generic;

namespace MiniCiv
{
    public class CivAudioManager : MonoBehaviour
    {
        public static CivAudioManager Instance;

        [Header("BGM")]
        public AudioClip bgmClip;
        private AudioSource _bgmSource;

        [Header("SFX")]
        public AudioClip sfxExplosion;
        public AudioClip sfxCannon;
        
        private List<AudioSource> _sfxPool = new List<AudioSource>();

        void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else Instance = this;
            
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.volume = 0.4f; // Giảm âm lượng nhạc nền xuống một chút để đỡ ồn
        }

        void Start()
        {
            if (bgmClip != null)
            {
                _bgmSource.clip = bgmClip;
                _bgmSource.Play();
            }
        }

        public void PlayExplosion()
        {
            if (sfxExplosion != null) PlaySFX(sfxExplosion);
        }

        public void PlayCannon()
        {
            if (sfxCannon != null) PlaySFX(sfxCannon);
        }

        private void PlaySFX(AudioClip clip)
        {
            AudioSource source = GetAvailableSFXSource();
            source.clip = clip;
            source.pitch = Random.Range(0.9f, 1.1f); // Đổi tone chút xíu cho đỡ nhàm chán
            source.Play();
        }

        private AudioSource GetAvailableSFXSource()
        {
            foreach (var s in _sfxPool)
            {
                if (!s.isPlaying) return s;
            }

            var newSource = gameObject.AddComponent<AudioSource>();
            newSource.volume = 0.8f;
            _sfxPool.Add(newSource);
            return newSource;
        }
    }
}
