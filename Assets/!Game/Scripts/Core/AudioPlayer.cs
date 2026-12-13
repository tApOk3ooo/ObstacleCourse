using UnityEngine;

namespace ObstacleCourse.Core
{
    public class AudioPlayer : MonoBehaviour
    {
        [SerializeField] private AudioBankData _audioBank;
        [SerializeField] private AudioSource _ambientSource;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private bool _playMenuAmbientOnStart;

        private void Awake()
        {
            AudioListener.volume = GameProgressService.GetVolume();
            _ambientSource.playOnAwake = false;
            _ambientSource.loop = true;
            _sfxSource.playOnAwake = false;
            _sfxSource.loop = false;
        }

        private void Start()
        {
            if (_playMenuAmbientOnStart)
            {
                StartAmbient(AudioIndex.MenuAmbient);
            }
        }

        public void PlayAudioByIndex(AudioIndex audioIndex)
        {
            _sfxSource.PlayOneShot(_audioBank.GetClip(audioIndex));
        }

        public void StartAmbient(AudioIndex audioIndex)
        {
            AudioClip clip = _audioBank.GetClip(audioIndex);
            if (_ambientSource.isPlaying && _ambientSource.clip == clip)
            {
                return;
            }

            _ambientSource.clip = clip;
            _ambientSource.loop = true;
            _ambientSource.Play();
        }
    }
}
