using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Efek Suara (SFX)")]
    [SerializeField] private AudioClip sfxLempar;
    [SerializeField] private AudioClip sfxKena;
    [SerializeField] private AudioClip sfxKentongan;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void MainkanLempar()
    {
        if (sfxLempar != null)
            audioSource.PlayOneShot(sfxLempar);
    }

    public void MainkanKena()
    {
        if (sfxKena != null)
            audioSource.PlayOneShot(sfxKena);
    }

    public void MainkanKentongan()
    {
        if (sfxKentongan != null)
            audioSource.PlayOneShot(sfxKentongan);
    }
}