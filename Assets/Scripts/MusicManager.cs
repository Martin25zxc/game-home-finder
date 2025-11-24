using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour, IToggleMuted
{
    [Header("Setup")]
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool loop = true;


    [Header("Volume")]
    [SerializeField, Range(0f, 1f)]
    private float volume01 = 1f;
    private AudioSource source;
    private AudioMixer audioMixer;
    private const string musicVolumeParam = "MusicVolume";

    private void Awake()
    {
        EnsureSource();
        ConfigureSource();
        ApplyVolume();

        if (playOnStart && musicClip != null)
            source.Play();
    }

    // Para que al mover el slider en el inspector se vea el cambio sin entrar al Play
    private void OnValidate()
    {
        if (source == null)
            source = GetComponent<AudioSource>();

        if (source != null)
        {
            ConfigureSource();
            ApplyVolume();
        }
    }

    private void EnsureSource()
    {
        if (source == null)
        {
            source = GetComponent<AudioSource>();
            if (source == null)
                source = gameObject.AddComponent<AudioSource>();
        }
    }

    private void ConfigureSource()
    {
        source.clip = musicClip;
        source.loop = loop;
        source.playOnAwake = false;
    }

    private void ApplyVolume()
    {
        if (audioMixer != null && !string.IsNullOrEmpty(musicVolumeParam))
        {
            float dB = Mathf.Lerp(-70f, 0f, volume01);
            audioMixer.SetFloat(musicVolumeParam, dB);
        }
        else
        {
            source.volume = volume01;
        }
    }
    public bool IsMuted
    {
        get => source != null && source.mute;
    }

    public void SetMuted(bool muted)
    {
        if (source == null) return;
        source.mute = muted;
    }

    public void ToggleMuted()
    {
        if (source == null) return;
        source.mute = !source.mute;
    }

}
