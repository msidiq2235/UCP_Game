using UnityEngine;

public class ItemBonus : MonoBehaviour
{
    [SerializeField] private int tambahIsiLumbung = 20;
    [SerializeField] private int tambahSkor = 50;
    [SerializeField] private float lifeTime = 8f;

    private void Start()
    {
        // Kalau nggak diambil selama 8 detik, otomatis hilang biar nggak numpuk
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TambahIsiLumbung(tambahIsiLumbung);
                GameManager.Instance.TambahSkor(tambahSkor);
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.MainkanKena(); // Sementara pakai sfx yang ada
            }

            Destroy(gameObject);
        }
    }
}