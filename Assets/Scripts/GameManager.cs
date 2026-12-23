using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class SaveData
{
    public int bestScore;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Pengaturan Game")]
    [SerializeField] private float durasiGame = 60f; // 1 menit (60 detik)
    [SerializeField] private int isiLumbungAwal = 100;

    // Status yang dipakai lintas scene (Game -> Result)
    public float SisaWaktu { get; private set; }
    public int IsiLumbung { get; private set; }
    public int Skor { get; private set; }
    public int BestScore { get; private set; }
    public bool Menang { get; private set; }
    public bool SedangMain { get; private set; }

    private string filePath;

    private void Awake()
    {
        MulaiGame();
        // Singleton: cuma boleh ada 1 GameManager yang hidup lintas scene
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        filePath = Path.Combine(Application.persistentDataPath, "save.json");
        LoadBestScore();
    }

    private void Update()
    {
        if (!SedangMain) return;

        SisaWaktu -= Time.deltaTime;
        if (SisaWaktu <= 0f)
        {
            SisaWaktu = 0f;
            AkhiriGame(true); // Menang karena berhasil bertahan 3 menit
        }
    }

    public void MulaiGame()
    {
        SisaWaktu = durasiGame;
        IsiLumbung = isiLumbungAwal;
        Skor = 0;
        Menang = false;
        SedangMain = true;
    }

    public void TambahSkor(int jumlah)
    {
        if (!SedangMain) return;
        Skor += jumlah;
    }

    public void KurangiLumbung(int jumlah)
    {
        if (!SedangMain) return;

        IsiLumbung -= jumlah;
        if (IsiLumbung <= 0)
        {
            IsiLumbung = 0;
            AkhiriGame(false); // Kalah karena isi lumbung habis
        }
    }

    public void TambahIsiLumbung(int jumlah)
    {
        if (!SedangMain) return;
        IsiLumbung += jumlah;
        if (IsiLumbung > isiLumbungAwal)
        {
            IsiLumbung = isiLumbungAwal; // Biar nggak lewat dari 100
        }
    }

    private void AkhiriGame(bool hasilMenang)
    {
        SedangMain = false;
        Menang = hasilMenang;

        if (Skor > BestScore)
        {
            BestScore = Skor;
            SaveBestScore();
        }

        // Nanti pindah ke scene "Result"
        Debug.Log(Menang ? "MENANG! Skor: " + Skor : "KALAH! Skor: " + Skor);
    }

    private void SaveBestScore()
    {
        SaveData data = new SaveData { bestScore = BestScore };
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);
    }

    private void LoadBestScore()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            BestScore = data.bestScore;
        }
    }
}