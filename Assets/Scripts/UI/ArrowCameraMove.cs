using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class ArrowCameraMove : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{


    [Header("Dirección de movimiento (X, Y)")]
    public Vector2 direction = Vector2.zero; // ej: (1,0)=derecha, (-1,0)=izquierda, (0,1)=arriba

    [Header("Referencia a la cámara")]
    public Camera cameraToMove;

    [Header("Velocidad de movimiento")]
    public float moveSpeed = 10f;

    [Header("Límites del mapa")]
    public Vector2 minBounds;
    public Vector2 maxBounds;

    private Camera cam;
    private bool isHovering = false;

    void Start()
    {
        if (cameraToMove == null)
            cameraToMove = Camera.main;

        cam = cameraToMove;
        if (cam == null)
            Debug.LogError("No hay cámara asignada ni Main Camera encontrada.");

        cam.orthographic = true;
    }

    void Update()
    {
        if (!isHovering) return;

        Vector3 move = new Vector3(direction.x, direction.y, 0).normalized * moveSpeed * Time.deltaTime;
        cam.transform.position += move;

        ClampCamera();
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

    // Eventos de hover
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }
}


