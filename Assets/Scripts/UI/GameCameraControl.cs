using UnityEngine;

public class GameCameraControl : MonoBehaviour
{
    [Header("Zoom")]
    public float zoomSpeed = 2f;
    public float minZoom = 3f;
    public float maxZoom = 15f;

    [Header("Velocidad de movimiento")]
    public float moveSpeed = 10f;

    [Header("Límites del mapa")]
    public Vector2 minBounds;
    public Vector2 maxBounds;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("No hay cámara en este objeto.");
            enabled = false;
            return;
        }

        cam.orthographic = true;
        transform.position = new Vector3(transform.position.x, transform.position.y, -10f);
    }

    void Update()
    {
        if (cam == null) return;

        Vector2 direction = GetDirectionFromInput();
        Vector3 move = new Vector3(direction.x, direction.y, 0).normalized * moveSpeed * Time.deltaTime;
        cam.transform.position += move;

        ClampCamera();
        HandleZoom();
    }

    void ClampCamera()
    {
        Vector3 pos = cam.transform.position;
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        pos.x = Mathf.Clamp(pos.x, minBounds.x + camWidth, maxBounds.x - camWidth);
        pos.y = Mathf.Clamp(pos.y, minBounds.y + camHeight, maxBounds.y - camHeight);

        cam.transform.position = new Vector3(pos.x, pos.y, -10f);
    }

    Vector2 GetDirectionFromInput()
    {
        Vector2 dir = Vector2.zero;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) dir.y += 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) dir.y -= 1;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) dir.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) dir.x += 1;

        return dir;
    }

    void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            float targetSize = cam.orthographicSize - scroll * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(targetSize, minZoom, maxZoom);
        }
    }
}
