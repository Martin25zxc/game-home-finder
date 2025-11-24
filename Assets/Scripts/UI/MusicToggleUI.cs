using UnityEngine;
using UnityEngine.UI;

public class MusicToggleButton : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MonoBehaviour targetManager;
    [SerializeField] private Button buttonMusic;

    [Header("Icono (opcional)")]
    [SerializeField] private Image iconMusicImage;
    [SerializeField] private Sprite iconMusicOn;
    [SerializeField] private Sprite iconMusicOff;
    private IToggleMuted musicManager;
    private void Awake()
    {
        musicManager = targetManager as IToggleMuted;
        if (musicManager == null)
        {
            Debug.LogError($"{name}: el componente asignado en 'targetManager' no implementa IToggleMuted");
        }

        if (buttonMusic == null)
            buttonMusic = GetComponent<Button>();

        // Si te olvidaste de arrastrar el MusicManager, intenta encontrar uno en la escena
        if (targetManager == null)
            targetManager = FindFirstObjectByType<MusicManager>();

        if (buttonMusic != null)
            buttonMusic.onClick.AddListener(OnClick);
    }

    private void Start()
    {
        RefreshIcon();
    }

    private void OnClick()
    {
        if (musicManager == null) return;

        musicManager.ToggleMuted();
        RefreshIcon();
    }

    private void RefreshIcon()
    {
        if (iconMusicImage == null || musicManager == null) return;

        bool muted = musicManager.IsMuted;
        if (iconMusicOn != null && iconMusicOff != null)
            iconMusicImage.sprite = muted ? iconMusicOff : iconMusicOn;
    }
}
