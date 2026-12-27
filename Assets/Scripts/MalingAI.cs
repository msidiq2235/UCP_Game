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
    [SerializeField] private float jarakCuri = 1.5f;

    private NavMeshAgent agent;
    private Transform lumbung;
    private Vector3 titikSpawn;
    private Vector3 titikTujuan;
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
            Collider lumbungCol = lumbung.GetComponent<Collider>();
            titikTujuan = lumbungCol != null
                ? lumbungCol.ClosestPoint(transform.position)
                : lumbung.position;

            agent.SetDestination(titikTujuan);
        }
    }

    private void Update()
    {
        switch (stateSekarang)
        {
            case State.Jalan:
                if (lumbung != null && Vector3.Distance(transform.position, titikTujuan) <= jarakCuri)
                {
                    stateSekarang = State.Mencuri;
                    agent.isStopped = true;
                }
                break;

            case State.Mencuri:
                timerMencuri -= Time.deltaTime;
                if (timerMencuri <= 0f)
                {
                    int curian = data != null ? data.jumlahCurian : 10;
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.KurangiLumbung(curian);
                    }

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
            int dapatSkor = data != null ? data.skor : 10;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TambahSkor(dapatSkor);
            }

            Destroy(gameObject);
        }
    }

    public void SetData(MalingData dataBaru)
    {
        data = dataBaru;
    }
}