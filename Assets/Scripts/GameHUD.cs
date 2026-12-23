using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI lumbungText;
    [SerializeField] private TextMeshProUGUI skorText;

    private void Update()
    {
        if (GameManager.Instance == null) return;

        // Format waktu jadi Menit:Detik (contoh 02:59)
        float waktu = GameManager.Instance.SisaWaktu;
        int menit = Mathf.FloorToInt(waktu / 60f);
        int detik = Mathf.FloorToInt(waktu % 60f);
        timerText.text = $"Waktu: {menit:00}:{detik:00}";

        lumbungText.text = $"Lumbung: {GameManager.Instance.IsiLumbung}";
        skorText.text = $"Skor: {GameManager.Instance.Skor}";
    }
}