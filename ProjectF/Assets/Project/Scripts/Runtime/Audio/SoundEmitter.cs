using UnityEngine;
using System.Collections;
using System;
using Random = UnityEngine.Random;

namespace AudioSystem
{
    public class SoundEmitter : MonoBehaviour
    {
        public SoundData SoundData { get; private set; }
        AudioSource audioSource;
        Coroutine playingCoroutine;

        void Awake()
        {
            audioSource = gameObject.GetOrAdd<AudioSource>();
        }

        public void Play()
        {
            if (playingCoroutine != null)
            {
                StopCoroutine(playingCoroutine);
            }

            audioSource.Play();
            playingCoroutine = StartCoroutine(WaitForSoundToEnd());
        }

        IEnumerator WaitForSoundToEnd()
        {
            yield return new WaitWhile(() => audioSource.isPlaying);
            SoundManager.Instance.ReturnToPool(this);
        }

        public void Stop()
        {
            if(playingCoroutine != null)
            {
                StopCoroutine(playingCoroutine);
                playingCoroutine = null;
            }
            audioSource.Stop();
            SoundManager.Instance.ReturnToPool(this);
        }

        public void Initialize(SoundData data)
        {
            SoundData = data;
            audioSource.clip = data.clip;
            audioSource.outputAudioMixerGroup = data.mixerGroup;
            audioSource.loop = data.loop;
            audioSource.playOnAwake = data.playOnAwake;
        }

        public void WithRandomPitch(float minPitch = 0.05f, float maxPitch = 0.05f)
        {
            audioSource.pitch += Random.Range(minPitch, maxPitch);
        }


    }
}
