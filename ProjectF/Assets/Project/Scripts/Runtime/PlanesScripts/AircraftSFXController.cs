using UnityEngine;
using UnityEngine.Audio;

public class AircraftSFXController : MonoBehaviour
{
    [SerializeField] private AudioClip engineClip;
    private AudioSource AudioSource;
    private AircraftControler aircraftController;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        AudioSource = GetComponent<AudioSource>();
        if (AudioSource == null)
        {
            Debug.LogError("AudioSource component is missing on the AircraftSFXController GameObject.");
        }

        aircraftController = GetComponent<AircraftControler>();
        if (aircraftController == null)
        {
            Debug.LogError("AircraftControler component is missing on the AircraftSFXController GameObject.");
        }

        AudioSource.clip = engineClip;
    }

    private void Update()
    {
        if (AudioSource == null || aircraftController == null)
            return;

        float throttle = Mathf.Clamp01(
            aircraftController.throttle / 110f
        );

        // Start engine sound
        if (throttle > 0f && !AudioSource.isPlaying)
            AudioSource.Play();

        // Stop engine sound
        if (throttle <= 0f && AudioSource.isPlaying)
            AudioSource.Stop();

        if (!AudioSource.isPlaying)
            return;

        float targetPitch = Mathf.Lerp(0.7f, 1.5f, throttle);
        float targetVolume = Mathf.Lerp(0.1f, 1f, throttle);

        AudioSource.pitch = Mathf.Lerp(
            AudioSource.pitch, targetPitch, Time.deltaTime * 3f
        );

        AudioSource.volume = Mathf.Lerp(
            AudioSource.volume, targetVolume, Time.deltaTime * 3f
        );
    }
}
