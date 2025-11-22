using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FaceManager : MonoBehaviour
{
    [Header("Componentes")]
    [SerializeField] private Image faceImage;

    [Header("Caras Default por Estado")]
    [SerializeField] private Sprite happyDefault;
    [SerializeField] private Sprite calmDefault;
    [SerializeField] private Sprite alertDefault;
    [SerializeField] private Sprite tiredDefault;
    [SerializeField] private Sprite dyingDefault;

    [Header("Expresiones")]
    [SerializeField] private Sprite smileExpression;
    [SerializeField] private Sprite angryExpression;
    [SerializeField] private Sprite shockExpression;
    [SerializeField] private Sprite sadExpression;

    private Coroutine temporaryRoutine;
    private Sprite currentDefault;
    private float expressionDuration = 0.5f;

    public bool isExpressionActive = false;

    public enum GeneralState
    {
        Happy,
        Calm,
        Alert,
        Tired,
        Dying
    }

    private GeneralState currentState;

   

    private void Start()
    {
        SetGeneralState(GeneralState.Calm);
    }


    // Cambia el estado general y asigna la cara default correspondiente
   
    public void SetGeneralState(GeneralState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case GeneralState.Happy: currentDefault = happyDefault; break;
            case GeneralState.Calm: currentDefault = calmDefault; break;
            case GeneralState.Alert: currentDefault = alertDefault; break;
            case GeneralState.Tired: currentDefault = tiredDefault; break;
            case GeneralState.Dying: currentDefault = dyingDefault; break;
        }

        faceImage.sprite = currentDefault;
    }

    // Cambiar temporalmente la expresión
    
    public void SetTemporaryExpression(Sprite expression)
    {
        if (temporaryRoutine != null)
            StopCoroutine(temporaryRoutine);

        temporaryRoutine = StartCoroutine(TemporaryExpressionRoutine(expression, expressionDuration));
    }




    private IEnumerator TemporaryExpressionRoutine(Sprite expression, float t)
    {
        isExpressionActive = true;
        faceImage.sprite = expression;
        yield return new WaitForSeconds(t);
        faceImage.sprite = currentDefault; // volver a la default actual
        isExpressionActive = false;
        temporaryRoutine = null;
    }

    //  Métodos específicos con nombres indicativos
    public void ExpressionSmile()
    {
        SetTemporaryExpression(smileExpression);
        Debug.Log("Smile expression set");
    }

    public void ExpressionAngry()
    {
        SetTemporaryExpression(angryExpression);
        Debug.Log("Angry expression set");
    }

    public void ExpressionShock()
    {
        SetTemporaryExpression(shockExpression);
    }

    public void ExpressionSad()
    {
        SetTemporaryExpression(sadExpression);
    }
}
