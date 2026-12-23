using UnityEngine;

[CreateAssetMenu(fileName = "MalingBaru", menuName = "RondaMalam/Maling Data")]
public class MalingData : ScriptableObject
{
    public string namaMaling = "Maling Biasa";
    public float kecepatan = 3.5f;
    public int darah = 1;
    public int jumlahCurian = 10;
    public float waktuMencuri = 2f;
    public int skor = 10;
    public Color warna = Color.red;
}