using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    [Header("Texturas de cursores personalizados")]
    public Texture2D cursorDefault;
    public Texture2D cursorHouse;
    public Texture2D cursorUI;
    public Texture2D cursorBlocked;

    [Header("Configuración general")]
    public Vector2 hotspot = Vector2.zero;
    public CursorMode cursorMode = CursorMode.Auto;
    public bool hideSystemCursor = false;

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
        if (hideSystemCursor)
        {
            Cursor.visible = false;
        }
        else
        {
            SetDefault();
        }
    }

    public void SetDefault()
    {
        Cursor.SetCursor(cursorDefault, hotspot, cursorMode);
    }

    public void SetInteractWithHouse()
    {
        Cursor.SetCursor(cursorHouse, hotspot, cursorMode);
    }

    public void SetUI()
    {
        Cursor.SetCursor(cursorUI, hotspot, cursorMode);
    }

    public void SetBlocked()
    {
        Cursor.SetCursor(cursorBlocked, hotspot, cursorMode);
    }

    public void HideCursor(bool state)
    {
        Cursor.visible = !state;
    }
}
