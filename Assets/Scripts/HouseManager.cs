using UnityEngine;

public class HouseManager : MonoBehaviour
{
   private bool isOccupied;
    [SerializeField] public HouseData houseData;


    public bool IsOccupied => isOccupied;
    public void OccupyHouse()
    {
        isOccupied = true;
    }

    public void VacateHouse()
    {
        isOccupied = false;
    }
}
