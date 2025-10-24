using UnityEngine;

public class GameCameraControl : MonoBehaviour

{


    [Header("Zoom")]
    public float zoomSpeed = 50f;
    public float minZoom = 3f;
    public float maxZoom = 15f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("No hay cámara en este objeto.");
        }

        cam.orthographic = true;
        transform.position = new Vector3(transform.position.x, transform.position.y, -10f);
    }

    void LateUpdate()
    {
        HandleZoom();
    }



    void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            float targetSize = cam.orthographicSize - scroll * zoomSpeed * Time.deltaTime;
            cam.orthographicSize = Mathf.Clamp(targetSize, minZoom, maxZoom);
        }
    }

}



