using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem; // ¡Importante!

// La clase debe implementar estas tres interfaces
public class UIDragCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform; // Para manipular la posición del elemento UI
    private Canvas canvas; // Referencia al Canvas para determinar la escala correcta
    private Collider2D lastHouse;
    private Vector3 initialPosition;
    GameObject parent;


    void Awake()
    {
        // Obtener el RectTransform del componente actual
        rectTransform = GetComponent<RectTransform>();

        // Buscar el componente Canvas más cercano (el padre)
        canvas = GetComponentInParent<Canvas>();
        parent = transform.parent.gameObject;
    }

    // --- IBeginDragHandler ---
    public void OnBeginDrag(PointerEventData eventData)
    {
        // initialPosition = transform.position;
        // Opcional: Puedes hacer que la tarjeta sea temporalmente el último hijo 
        // para que se muestre por encima de otras tarjetas mientras la arrastras.
        transform.SetAsLastSibling();
    }

    // --- IDragHandler (El corazón del arrastre) ---
    public void OnDrag(PointerEventData eventData)
    {
        transform.SetParent(canvas.transform); // Opcional: Mover al Canvas para evitar problemas de recorte
        transform.position = Input.mousePosition;
        // Mueve el RectTransform según el movimiento del ratón/toque.
        // Multiplicamos por la 'Scale Factor' del Canvas para que el movimiento 
        // sea preciso sin importar cómo esté configurado el Canvas (Screen Space, World Space, etc.).
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    // --- IEndDragHandler ---
    public void OnEndDrag(PointerEventData eventData)
    {
        // 1. Obtener la posición del ratón/toque en COORDENADAS DE PANTALLA
        Vector2 screenPosition = eventData.position;

        // 2. Convertir la posición de pantalla a COORDENADAS DEL MUNDO (2D)
        // Esto es esencial para que la física 2D lo entienda
        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(screenPosition);

        // 3. Lanzar el Raycast 2D
        // El Raycast 2D requiere la posición de inicio, la dirección (Vector2.zero si solo es un punto) y la distancia.
        // También puedes usar Physics2D.OverlapPoint(worldPoint) si solo quieres el punto.
        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

        // 4. Verificar si el Raycast 2D golpea algo
        if (hit.collider != null)
        {
            // ¡COLISIÓN DETECTADA!
            Debug.Log("La tarjeta fue soltada sobre el objeto 2D: " + hit.collider.gameObject.name);

            // Ejecutar la lógica del juego
            Handle2DObjectHit(hit.collider.gameObject);
        }
        else
        {
            // No golpeó ningún objeto 2D
            Debug.Log("Soltada fuera de los objetos de destino 2D.");
            // Lógica de retorno, si aplica
            transform.SetParent(parent.transform);
        }
    }
    private void Handle2DObjectHit(GameObject targetObject)
    {
        // ... (Lógica para interactuar con el objeto 2D golpeado) ...
        // Por ejemplo, cambiar su color o activar una función.
        float matchResult = 0f;
        AnalyseHouse analyseHouse = GetComponent<AnalyseHouse>();
        if (analyseHouse != null)
        {
            matchResult = analyseHouse.onClientMoved(targetObject.GetComponent<Collider2D>());
        }

        if (matchResult > 0f)
        {
            //Marca la casa como ocupada
            HouseManager houseManager = targetObject.GetComponent<HouseManager>();
            houseManager.OccupyHouse();
        }
    }

    // void OnTriggerExit2D(Collider2D collision)
    // {
    //     if (collision.CompareTag("House"))
    //     {
    //         //Si sale de la casa, limpia la referencia y marca la casa como no ocupada
    //         if (lastHouse == collision)
    //         {
    //             lastHouse = null;
    //         }
    //     }
    // }
}

/*
using UnityEngine;
using UnityEngine.EventSystems;

public class UIDragCard : MonoBehaviour, IEndDragHandler
{
    // ... (Variables y otros métodos de UI) ...

    // --- IEndDragHandler (Manejo de la colisión con 2D) ---
    public void OnEndDrag(PointerEventData eventData)
    {
        // 1. Obtener la posición del ratón/toque en COORDENADAS DE PANTALLA
        Vector2 screenPosition = eventData.position;

        // 2. Convertir la posición de pantalla a COORDENADAS DEL MUNDO (2D)
        // Esto es esencial para que la física 2D lo entienda
        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(screenPosition);

        // 3. Lanzar el Raycast 2D
        // El Raycast 2D requiere la posición de inicio, la dirección (Vector2.zero si solo es un punto) y la distancia.
        // También puedes usar Physics2D.OverlapPoint(worldPoint) si solo quieres el punto.
        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

        // 4. Verificar si el Raycast 2D golpea algo
        if (hit.collider != null)
        {
            // ¡COLISIÓN DETECTADA!
            Debug.Log("La tarjeta fue soltada sobre el objeto 2D: " + hit.collider.gameObject.name);

            // Ejecutar la lógica del juego
            Handle2DObjectHit(hit.collider.gameObject);
        }
        else
        {
            // No golpeó ningún objeto 2D
            Debug.Log("Soltada fuera de los objetos de destino 2D.");
            // Lógica de retorno, si aplica
        }
    }

    private void Handle2DObjectHit(GameObject targetObject)
    {
        // ... (Lógica para interactuar con el objeto 2D golpeado) ...
        // Por ejemplo, cambiar su color o activar una función.
    }
}*/