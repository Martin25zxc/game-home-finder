using UnityEngine;
using UnityEngine.UI;

public class MusicToggleButton : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MusicManager musicManager;
    [SerializeField] private Button button;

    [Header("Icono (opcional)")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite iconMusicOn;
    [SerializeField] private Sprite iconMusicOff;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        // Si te olvidaste de arrastrar el MusicManager, intenta encontrar uno en la escena
        if (musicManager == null)
            musicManager = FindFirstObjectByType<MusicManager>();

        if (button != null)
            button.onClick.AddListener(OnClick);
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
        if (iconImage == null || musicManager == null) return;

        bool muted = musicManager.IsMuted;
        if (iconMusicOn != null && iconMusicOff != null)
            iconImage.sprite = muted ? iconMusicOff : iconMusicOn;
    }
}
