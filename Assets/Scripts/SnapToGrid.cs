using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways] // Hace que funcione también en modo Editor
public class SnapToGrid : MonoBehaviour
{
    [Header("Grid de referencia (si se deja vacío, usa el padre)")]
    public Grid targetGrid;

    [Tooltip("Si está activo, el objeto se mantiene centrado en la celda")]
    public bool snapInEditor = true;

    void Start()
    {
        // Si no se asignó, intenta encontrar un Grid en el padre
        if (targetGrid == null)
            targetGrid = GetComponentInParent<Grid>();

        if (targetGrid == null)
        {
            Debug.LogWarning($"{name} no encontró un Grid en el padre.");
            return;
        }

        SnapNow();
    }

#if UNITY_EDITOR
    void Update()
    {
        // En el editor, hace el snap en tiempo real al mover el objeto
        if (!Application.isPlaying && snapInEditor && targetGrid != null)
        {
            SnapNow();
        }
    }
#endif

    public void SnapNow()
    {
        Vector3Int cellPos = targetGrid.WorldToCell(transform.position);
        Vector3 cellCenter = targetGrid.GetCellCenterWorld(cellPos);
        transform.position = new Vector3(cellCenter.x, cellCenter.y, transform.position.z);
    }
}
