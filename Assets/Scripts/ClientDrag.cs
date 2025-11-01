using UnityEngine;
using UnityEngine.Rendering;

public class ClientDrag : MonoBehaviour
{
    private bool isDragging = false;
    private Collider2D lastHouse;
    private Vector3 offset;

    private Vector3 initialPosition;
    [SerializeField] Camera main;


    void Start()
    {
        initialPosition = transform.position;
    }

    void OnMouseDown()
    {
        //Toma el offset entre la posicion del mouse y la del objeto
        Debug.Log("Mouse Down on Client");
        Vector3 mouseWold = main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mouseWold.x, mouseWold.y, 0);
        isDragging = true;
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;
        //Actualiza la posicion del objeto segun el mouse y el offset
        Vector3 mouseWold = main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mouseWold.x, mouseWold.y, 0) + offset;
    }

    void OnMouseUp()
    {
        //Deja de arrastrar y si hay una casa valida, se posiciona en ella
        isDragging = false;
        if (lastHouse != null)
        {
            transform.position = lastHouse.transform.position;


            //Obtiene y notifica al analizador de casas
            float matchResult = 0f;
            AnalyseHouse analyseHouse = GetComponent<AnalyseHouse>();
            if (analyseHouse != null)
            {
                matchResult = analyseHouse.onClientMoved(lastHouse);
            }

            if (matchResult > 0f)
            {
                //Marca la casa como ocupada
                HouseManager houseManager = lastHouse.GetComponent<HouseManager>();
                houseManager.OccupyHouse();
            }

            //Opcional: hacer al cliente hijo de la casa
            //transform.SetParent(lastHouse.transform);
        }
        else
        {
            //Si no hay casa valida, vuelve a la posicion inicial
            transform.position = initialPosition;
            lastHouse = null;
        }

    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("House"))
        {
            //Verifica si la casa no esta ocupada
            HouseManager houseManager = collision.GetComponent<HouseManager>();
            if (houseManager != null && !houseManager.IsOccupied)
            {

                lastHouse = collision;
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("House"))
        {
            //Si sale de la casa, limpia la referencia y marca la casa como no ocupada
            if (lastHouse == collision)
            {
                HouseManager houseManager = collision.GetComponent<HouseManager>();
                houseManager.VacateHouse();
                lastHouse = null;
            }
        }
    }
}
