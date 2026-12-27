using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Sandal : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifeTime = 2f;

    private void Start()
    {
        // Unity 2022 ke bawah: ganti linearVelocity jadi velocity
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Maling"))
        {
            MalingAI maling = other.GetComponent<MalingAI>();
            if (maling != null)
            {
                maling.KenaSandal();
            }
            else
            {
                Destroy(other.gameObject);
            }

            if (AudioManager.Instance != null)
                AudioManager.Instance.MainkanKena();

            Destroy(gameObject);
        }
        else if (other.CompareTag("Lumbung"))
        {
            // Sandal mental/hancur begitu kena dinding lumbung
            Destroy(gameObject);
        }
    }
}
