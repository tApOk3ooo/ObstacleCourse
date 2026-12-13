using System.Collections.Generic;
using UnityEngine;

namespace ObstacleCourse.Core
{
    [CreateAssetMenu(fileName = "AudioBank_Data", menuName = "ObstacleCourse/Audio Bank Data")]
    public class AudioBankData : ScriptableObject
    {
        [SerializeField] private List<AudioClip> _clips = new List<AudioClip>();

        public AudioClip GetClip(AudioIndex audioIndex)
        {
            return _clips[(int)audioIndex];
        }
    }
}
