using UnityEngine;
using System.Collections;

public class DialogueTimer : MonoBehaviour
{
    private readonly float firstDelay = 8f;
    private readonly float secondDelay = 13f;
    private readonly float thirdDelay = 18f;
    private readonly float fourthDelay = 23f;
    private readonly float fifthDelay = 28f;

    private readonly float firstBossDelay = 35f;
    private readonly float bossMinInterval = 10f;
    private readonly float bossMaxInterval = 45f;

    private readonly string firstDialogueId = "tutorial_01";
    private readonly string secondDialogueId = "tutorial_02";
    private readonly string thirdDialogueId = "tutorial_03";
    private readonly string fourthDialogueId = "tutorial_04";
    private readonly string fifthDialogueId = "tutorial_05";

    private bool hasStarted;

    private void Start()
    {
        // por si se recarga la escena o algo raro
        if (!hasStarted)
        {
            hasStarted = true;
            StartCoroutine(RunTutorial());


            StartCoroutine(BossLoop());
        }
    }
    private IEnumerator BossLoop()
    {
        // esperar antes del primer dialogo del jefe
        yield return new WaitForSeconds(firstBossDelay);

        while (true)
        {
            // por si la escena cambia o destruyen el manager
            if (DialogueManager.Instance != null)
            {
                if (StatsManager.Instance.GetPercent01(StatType.BossApproval) < 0.7f)
                {
                    DialogueManager.Instance.ShowRandomFromGroup(DialogueGroup.JefePresion);
                }
            }

            // esperar un intervalo random
            float wait = Random.Range(bossMinInterval, bossMaxInterval);
            yield return new WaitForSeconds(wait);
        }
    }
    private IEnumerator RunTutorial()
    {
        yield return new WaitForSeconds(firstDelay);
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowById(firstDialogueId);

        yield return new WaitForSeconds(secondDelay);
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowById(secondDialogueId);

        yield return new WaitForSeconds(thirdDelay);
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowById(thirdDialogueId);

        yield return new WaitForSeconds(fourthDelay);
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowById(fourthDialogueId);

        yield return new WaitForSeconds(fifthDelay);
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowById(fifthDialogueId);
    }
}