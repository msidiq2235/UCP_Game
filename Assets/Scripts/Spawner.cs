using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private MalingAI malingPrefab;
    [SerializeField] private MalingData[] daftarMaling;
    [SerializeField] private Transform[] titikSpawn;
    [SerializeField] private float intervalSpawn = 3f;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervalSpawn);
            SpawnMaling();
        }
    }

    private void SpawnMaling()
    {
        if (malingPrefab == null || daftarMaling.Length == 0 || titikSpawn.Length == 0)
            return;

        Transform titik = titikSpawn[Random.Range(0, titikSpawn.Length)];
        MalingData dataAcak = daftarMaling[Random.Range(0, daftarMaling.Length)];

        MalingAI malingBaru = Instantiate(malingPrefab, titik.position, Quaternion.identity);
        malingBaru.SetData(dataAcak);
        if (AudioManager.Instance != null)
            AudioManager.Instance.MainkanKentongan();
    }
}