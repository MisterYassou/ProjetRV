using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public int targetsRequired = 5;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;
    public float feedbackDuration = 1.5f;

    private int score = 0;
    private float feedbackTimer = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
        if (feedbackText != null) feedbackText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;
            if (feedbackTimer <= 0f && feedbackText != null)
                feedbackText.gameObject.SetActive(false);
        }
    }

    public void RegisterHit(bool isBullseye)
    {
        score += isBullseye ? 2 : 1;
        UpdateUI();
        ShowFeedback(isBullseye ? "Bullseye !" : "Touché !");
        if (score >= targetsRequired)
            GameManager.Instance?.OnObjectiveReached();
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = score + " / " + targetsRequired + " pts";
    }

    private void ShowFeedback(string msg)
    {
        if (feedbackText == null) return;
        feedbackText.text = msg;
        feedbackText.gameObject.SetActive(true);
        feedbackTimer = feedbackDuration;
    }

    public void ResetScore()
    {
        score = 0;
        UpdateUI();
    }
}