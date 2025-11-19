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

    [Header("Expresiones")]
    [SerializeField] private Sprite smileExpression;
    [SerializeField] private Sprite angryExpression;
    [SerializeField] private Sprite shockExpression;
    [SerializeField] private Sprite sadExpression;

    private Coroutine temporaryRoutine;
    private Sprite currentDefault;
    private float expressionDuration = 1.5f;

    public enum GeneralState
    {
        Happy,
        Calm,
        Alert,
        Tired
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
            case GeneralState.Happy: currentDefault = smileExpression; break;
            case GeneralState.Calm: currentDefault = calmDefault; break;
            case GeneralState.Alert: currentDefault = alertDefault; break;
            case GeneralState.Tired: currentDefault = tiredDefault; break;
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
        faceImage.sprite = expression;
        yield return new WaitForSeconds(t);
        faceImage.sprite = currentDefault; // volver a la default actual
        temporaryRoutine = null;
    }

    //  Métodos específicos con nombres indicativos
    public void ExpressionSmile()
    {
        SetTemporaryExpression(smileExpression);
    }

    public void ExpressionAngry()
    {
        SetTemporaryExpression(angryExpression);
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
