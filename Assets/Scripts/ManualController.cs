using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ManualController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image pageImage;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;

    [Header("Paginas")]
    [SerializeField] private List<Sprite> pages;

    [Header("Escena al salir")]
    [SerializeField] private string sceneToLoadOnExit = "MainMenu";

    private int currentIndex = 0;

    private void Start()
    {
        if (pages == null || pages.Count == 0)
        {
            Debug.LogWarning("[ManualController] No hay paginas asignadas.");
            return;
        }

        ShowPage(0);
    }

    public void OnNextPage()
    {
        if (currentIndex < pages.Count - 1)
        {
            ShowPage(currentIndex + 1);
        }
    }

    public void OnPrevPage()
    {
        if (currentIndex > 0)
        {
            ShowPage(currentIndex - 1);
        }
    }

    public void OnExit()
    {
        if (!string.IsNullOrEmpty(sceneToLoadOnExit))
        {
            SceneManager.LoadScene(sceneToLoadOnExit);
        }
    }

    private void ShowPage(int index)
    {
        currentIndex = Mathf.Clamp(index, 0, pages.Count - 1);

        if (pageImage != null)
            pageImage.sprite = pages[currentIndex];

        if (prevButton != null)
            prevButton.interactable = currentIndex > 0;

        if (nextButton != null)
            nextButton.interactable = currentIndex < pages.Count - 1;
    }
}
