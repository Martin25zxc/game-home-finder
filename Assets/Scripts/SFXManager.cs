using UnityEngine;

public class SFXManager : MonoBehaviour, IToggleMuted
{
    public static SFXManager Instance;

    private AudioSource audioSource;

    [Header("Lista de sonidos disponibles")]
    public AudioClip[] sfxClips;

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    /// <summary>
    /// Reproduce un sonido por nombre (debe existir en el array sfxClips).
    /// </summary>
    public void PlaySFX(string clipName, float volume = 1f)
    {
        AudioClip clip = GetClipByName(clipName);

        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
        else
        {
            Debug.LogWarning("SFX no encontrado: " + clipName);
        }
    }

    private AudioClip GetClipByName(string name)
    {
        foreach (var clip in sfxClips)
        {
            if (clip != null && clip.name == name)
                return clip;
        }
        return null;
    }
    public bool IsMuted
    {
        get => audioSource != null && audioSource.mute;
    }
    public void ToggleMuted()
    {
        if (audioSource == null) return;
        audioSource.mute = !audioSource.mute;
    }
}
