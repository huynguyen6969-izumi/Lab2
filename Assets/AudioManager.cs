using UnityEngine;

namespace L01
{
    public class AudioManager3D : MonoBehaviour
    {
        public static AudioManager3D Instance { get; private set; }

        [Header("Audio Source")]
        [SerializeField] private AudioSource _sfxSource;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip _shootClip;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _gameOverClip;

        [Header("Volumes")]
        [Range(0f, 1f)][SerializeField] private float _shootVolume = 0.6f;
        [Range(0f, 1f)][SerializeField] private float _hitVolume = 0.8f;
        [Range(0f, 1f)][SerializeField] private float _gameOverVolume = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (_sfxSource == null)
            {
                _sfxSource = GetComponent<AudioSource>();
            }
        }

        public void PlayShoot()
        {
            PlayClip(_shootClip, _shootVolume);
        }

        public void PlayHit()
        {
            PlayClip(_hitClip, _hitVolume);
        }

        public void PlayGameOver()
        {
            PlayClip(_gameOverClip, _gameOverVolume);
        }

        private void PlayClip(AudioClip clip, float volume)
        {
            if (_sfxSource == null || clip == null) return;
            _sfxSource.PlayOneShot(clip, volume);
        }
    }
}
