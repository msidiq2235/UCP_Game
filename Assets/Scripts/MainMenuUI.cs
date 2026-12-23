using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private void Start()
    {
        if (GameManager.Instance != null && bestScoreText != null)
        {
            bestScoreText.text = $"Best Score: {GameManager.Instance.BestScore}";
        }
    }

    public void MulaiGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.MulaiGame();
        }
        SceneManager.LoadScene("Game");
    }

    public void KeluarGame()
    {
        Application.Quit();
    }
}