using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    [Header("Texturas de cursores personalizados")]
    public Texture2D cursorDefault;
    public Texture2D cursorHouse;
    public Texture2D cursorUI;
    public Texture2D cursorBlocked;
    public Texture2D cursorCardHover;
    public Texture2D cursorCardGrab;

    public Texture2D cursorUIClick;

    [Header("Configuración general")]
    public Vector2 hotspot = Vector2.zero;
    public CursorMode cursorMode = CursorMode.Auto;
    public bool hideSystemCursor = false;

    private bool isDragging = false;

    private void Awake()
    {
        // Singleton: solo uno en toda la aplicación
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // Ocultar cursor del sistema si está configurado
        if (hideSystemCursor)
        {
            Cursor.visible = false;
        }
        else
        {
            SetDefault();
        }
    }

    // Métodos para cambiar el cursor
    public void SetDefault()
    {
        Cursor.SetCursor(cursorDefault, hotspot, cursorMode);
    }

    // Hover sobre una casa
    public void SetHouseHover()
    {
        if (isDragging) return;
        Cursor.SetCursor(cursorHouse, hotspot, cursorMode);
    }

    public void SetHouseExit()
    {
        if (isDragging) return;
        SetDefault();
    }

    public void SetUI()
    {
        Cursor.SetCursor(cursorUI, hotspot, cursorMode);
    }

    public void SetBlocked()
    {
        Cursor.SetCursor(cursorBlocked, hotspot, cursorMode);
    }

    // Hover sobre una carta de cliente
    public void SetCardHover()
    {
        Cursor.SetCursor(cursorCardHover, hotspot, cursorMode);
    }
    // Al agarrar una carta de cliente
    public void SetCardGrab()
    {
        isDragging = true;
        Cursor.SetCursor(cursorCardGrab, hotspot, cursorMode);
    }
    // Al soltar una carta de cliente
    public void ReleaseCard()
    {
        isDragging = false;
        SetCardHover();
    }
    // Al hacer click en UI
    public void SetUIClick()
    {
        Cursor.SetCursor(cursorUIClick, hotspot, cursorMode);
    }
    public void HideCursor(bool state)
    {
        Cursor.visible = !state;
    }
}
