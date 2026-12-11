using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace AudioSystem
{
    public class SoundBuilder
    {
        readonly SoundManager soundManager;
        SoundData soundData;
        Vector3 pos = Vector3.zero;
        bool randomPitch;
        
        public SoundBuilder(SoundManager soundManager)
        {
            this.soundManager = soundManager;
        }

        public SoundBuilder WithSoundData(SoundData soundData)
        {
            this.soundData = soundData;
            return this;
        }

        public SoundBuilder WithPosition(Vector3 pos)
        {
            this.pos = pos;
            return this;
        }

        public SoundBuilder WithRandomPitch(bool randomPitch)
        {
            this.randomPitch = randomPitch;
            return this;
        }

        public void Play()
        {
            if (!soundManager.CanPlaySound(soundData)) return;

            SoundEmitter soundEmitter = soundManager.Get();
            soundEmitter.Initialize(soundData);
            soundEmitter.transform.position = pos;
            soundEmitter.transform.parent = SoundManager.Instance.transform;

            if (randomPitch)
            {
                soundEmitter.WithRandomPitch();
            }

            if(soundData.frequentSound)
            {
                soundManager.FrequentSoundEmitters.Enqueue(soundEmitter);
            }
            soundEmitter.Play();
        }
             
    }
}