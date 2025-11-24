using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("Prefabs UI")]
    [SerializeField] private GameObject thoughtBubblePrefab;
    [SerializeField] private GameObject infoBubblePrefab;
    [SerializeField] private GameObject bossBubblePrefab;
    [SerializeField] private GameObject invoiceBubblePrefab;

    [Header("Zonas del Canvas")]
    [SerializeField] private RectTransform dialogueCanvas;
    [SerializeField] private RectTransform playAreaZone;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // DontDestroyOnLoad(gameObject);
    }

    // =========================================================
    // API PÚBLICA
    // =========================================================

    /// <summary>
    /// Muestra un dialogo segun su ID.
    /// </summary>
    public void ShowById(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            Debug.LogWarning("[DialogueManager] ShowById llamado con id vacío.");
            return;
        }

        DialogueEntry entry = null;
        foreach (var dialogue in DialogueDatabase.AllDialogues)
        {
            if (dialogue.id == id)
            {
                entry = dialogue;
                break;
            }
        }

        if (entry == null)
        {
            Debug.LogWarning($"[DialogueManager] No se encontró diálogo con id '{id}'.");
            return;
        }

        Show(entry);
    }

    /// <summary>
    /// Elige al azar un dialogo perteneciente a un grupo logico.
    /// </summary>
    public void ShowRandomFromGroup(DialogueGroup group)
    {
        List<DialogueEntry> pool = new List<DialogueEntry>();

        foreach (var dialogue in DialogueDatabase.AllDialogues)
            if (dialogue.group == group)
                pool.Add(dialogue);

        if (pool.Count == 0)
        {
            Debug.LogWarning($"[DialogueManager] No hay diálogos en el grupo '{group}'.");
            return;
        }

        var entry = pool[Random.Range(0, pool.Count)];
        Show(entry);
    }

    /// <summary>
    /// Muestra directamente una entrada de dialogo.
    /// </summary>
    public void Show(DialogueEntry entry)
    {
        if (entry == null)
        {
            Debug.LogWarning("[DialogueManager] Show llamado con entry nula.");
            return;
        }

        GameObject prefab = GetPrefabForSpeaker(entry.speaker);
        if (prefab == null)
        {
            Debug.LogWarning($"[DialogueManager] No hay prefab asignado para speaker {entry.speaker}.");
            return;
        }

        Transform parent;

        if (entry.speaker == DialogueSpeaker.Boss || entry.speaker == DialogueSpeaker.Invoice)
        {
            parent = (playAreaZone != null) ? (Transform)playAreaZone : (Transform)dialogueCanvas;
        }
        else
        {
            parent = (Transform)dialogueCanvas;
        }

        GameObject bubble = Instantiate(prefab, parent);

        // Asignar texto
        TMP_Text txt = bubble.GetComponentInChildren<TMP_Text>();
        if (txt != null)
            txt.text = entry.text;

        RectTransform rt = bubble.GetComponent<RectTransform>();
        PositionBubble(entry.speaker, rt);

        if (entry.speaker == DialogueSpeaker.Invoice)
        {
            var invoice = bubble.GetComponent<DialogueInvoiceUIHandler>();
            if (invoice != null)
                invoice.Init(entry);
        }
        StartCoroutine(AutoDestroy(bubble, entry.duration));
    }

    // =========================================================
    // LÓGICA INTERNA
    // =========================================================

    private GameObject GetPrefabForSpeaker(DialogueSpeaker speaker)
    {
        switch (speaker)
        {
            case DialogueSpeaker.ProtagonistThought: return thoughtBubblePrefab;
            case DialogueSpeaker.Info: return infoBubblePrefab;
            case DialogueSpeaker.Boss: return bossBubblePrefab;
            case DialogueSpeaker.Invoice: return invoiceBubblePrefab;
            default: return null;
        }
    }

    private void PositionBubble(DialogueSpeaker speaker, RectTransform rt)
    {
        if (rt == null) return;

        if (speaker == DialogueSpeaker.Boss || speaker == DialogueSpeaker.Invoice)
        {
            if (playAreaZone == null) return;

            // Rect del área jugable (padre) y del globo
            Rect areaRect = playAreaZone.rect;
            Rect bubbleRect = rt.rect;
            // margen para no quedar pegado al borde
            float margin = 10f;
            float halfW = bubbleRect.width * 0.5f;
            float halfH = bubbleRect.height * 0.5f;

            // limites internos donde el centro del globo puede estar
            float minX = areaRect.xMin + margin + halfW;
            float maxX = areaRect.xMax - margin - halfW;
            float minY = areaRect.yMin + margin + halfH;
            float maxY = areaRect.yMax - margin - halfH;

            float x = Random.Range(minX, maxX);
            float y = Random.Range(minY, maxY);

            // trabajamos en coords locales del PlayAreaZone
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x, y);
        }
    }
    private IEnumerator AutoDestroy(GameObject bubble, float duration)
    {
        if (bubble == null) yield break;

        CanvasGroup cg = bubble.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            // Sin fade, solo esperar y destruir (si nadie la borró antes)
            yield return new WaitForSeconds(duration);
            if (bubble != null) Destroy(bubble);
            yield break;
        }

        cg.alpha = 1f;
        yield return new WaitForSeconds(duration);

        // Fade out
        float t = 0f;
        const float fadeSpeed = 2f;

        while (t < 1f)
        {
            if (bubble == null || cg == null)
                yield break;

            t += Time.deltaTime * fadeSpeed;
            cg.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        if (bubble != null)
            Destroy(bubble);
    }
}
