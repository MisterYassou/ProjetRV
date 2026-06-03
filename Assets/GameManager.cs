using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameObject instructionsPanel;
    public GameObject hudPanel;
    public GameObject finishedPanel;
    public Button startButton;
    public Button nextButton;
    public Button replayButton;
    public float sceneChangeDelay = 2f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        if (startButton != null) startButton.onClick.AddListener(StartGame);
        if (nextButton != null) nextButton.onClick.AddListener(LoadNextScene);
        if (replayButton != null) replayButton.onClick.AddListener(ReloadScene);

        if (instructionsPanel != null) instructionsPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (finishedPanel != null) finishedPanel.SetActive(false);
    }

    public void StartGame()
    {
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
        ScoreManager.Instance?.ResetScore();
    }

    public void OnObjectiveReached()
    {
        if (hudPanel != null) hudPanel.SetActive(false);
        if (finishedPanel != null) finishedPanel.SetActive(true);
        StartCoroutine(AutoLoadNext());
    }

    private IEnumerator AutoLoadNext()
    {
        yield return new WaitForSeconds(sceneChangeDelay);
        LoadNextScene();
    }

    public void LoadNextScene()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(next < SceneManager.sceneCountInBuildSettings ? next : 0);
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}