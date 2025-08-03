using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Game Over Group")]
    [SerializeField] private GameObject gameOverGroup;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button quitButton;

    [Header("Win Group")]
    [SerializeField] private GameObject winGroup;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button winRetryButton;
    [SerializeField] private Button winQuitButton;

    void Start()
    {
        winGroup.SetActive(false);
        gameOverGroup.SetActive(false);
        retryButton.onClick.AddListener(Retry);
        quitButton.onClick.AddListener(Quit);

        nextButton.onClick.AddListener(Next);
        winRetryButton.onClick.AddListener(Retry);
        winQuitButton.onClick.AddListener(Quit);
    }

    void Retry()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
    }

    void Quit()
    {
        SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
    }

    void Next()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1, LoadSceneMode.Single);
    }
}
