using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MalingAI : MonoBehaviour
{
    private enum State
    {
        Jalan,
        Mencuri,
        Kabur
    }

    [SerializeField] private MalingData data;
    [SerializeField] private float jarakCuri = 2.5f;

    private NavMeshAgent agent;
    private Transform lumbung;
    private Vector3 titikSpawn;
    private State stateSekarang = State.Jalan;
    private int darahSaatIni;
    private float timerMencuri;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        titikSpawn = transform.position;

        GameObject objLumbung = GameObject.FindGameObjectWithTag("Lumbung");
        if (objLumbung != null)
        {
            lumbung = objLumbung.transform;
        }

        // Terapkan data dari ScriptableObject
        if (data != null)
        {
            agent.speed = data.kecepatan;
            darahSaatIni = data.darah;
            timerMencuri = data.waktuMencuri;

            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = data.warna;
            }
        }
        else
        {
            darahSaatIni = 1;
            timerMencuri = 2f;
        }

        if (lumbung != null)
        {
            agent.SetDestination(lumbung.position);
        }
    }

    private void Update()
    {
        switch (stateSekarang)
        {
            case State.Jalan:
                if (lumbung != null && Vector3.Distance(transform.position, lumbung.position) <= jarakCuri)
                {
                    stateSekarang = State.Mencuri;
                    agent.isStopped = true;
                }
                break;

            case State.Mencuri:
                timerMencuri -= Time.deltaTime;
                if (timerMencuri <= 0f)
                {
                    // Nanti di sini kurangi isi lumbung lewat GameManager
                    Debug.Log("Lumbung dicuri!");

                    stateSekarang = State.Kabur;
                    agent.isStopped = false;
                    agent.SetDestination(titikSpawn);
                }
                break;

            case State.Kabur:
                if (Vector3.Distance(transform.position, titikSpawn) <= 1f)
                {
                    Destroy(gameObject);
                }
                break;
        }
    }

    public void KenaSandal()
    {
        darahSaatIni--;
        if (darahSaatIni <= 0)
        {
            // Nanti di sini tambah skor lewat GameManager
            Destroy(gameObject);
        }
    }

    public void SetData(MalingData dataBaru)
    {
        data = dataBaru;
    }

}