using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI skorText;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private void Start()
    {
        if (GameManager.Instance == null) return;

        statusText.text = GameManager.Instance.Menang ? "MENANG!" : "KALAH!";
        statusText.color = GameManager.Instance.Menang ? Color.yellow : Color.red;
        skorText.text = $"Skor: {GameManager.Instance.Skor}";
        bestScoreText.text = $"Best Score: {GameManager.Instance.BestScore}";
    }

    public void MainLagi()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.MulaiGame();
        }
        SceneManager.LoadScene("Game");
    }

    public void KeMenuUtama()
    {
        SceneManager.LoadScene("MainMenu");
    }
}