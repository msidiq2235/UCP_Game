using System.Collections;
using UnityEngine;

public class ItemBonusSpawner : MonoBehaviour
{
    [SerializeField] private ItemBonus itemPrefab;
    [SerializeField] private float intervalSpawn = 12f;
    [SerializeField] private float batasArea = 10f; // Radius acak di atas lantai

    private void Start()
    {
        StartCoroutine(SpawnBonusLoop());
    }

    private IEnumerator SpawnBonusLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervalSpawn);

            if (itemPrefab != null)
            {
                Vector3 posisiAcak = new Vector3(
                    Random.Range(-batasArea, batasArea),
                    0.5f,
                    Random.Range(-batasArea, batasArea)
                );
                Instantiate(itemPrefab, posisiAcak, Quaternion.identity);
            }
        }
    }
}