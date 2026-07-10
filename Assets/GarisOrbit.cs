// using UnityEngine;

// [RequireComponent(typeof(LineRenderer))]
// public class GarisOrbit : MonoBehaviour
// {
//     public float radius; 
//     void Start()
//     {
//         LineRenderer line = GetComponent<LineRenderer>();
//         line.positionCount = 51;
//         line.useWorldSpace = false;
//         line.loop = true;

//         float angle = 0f;
//         for (int i = 0; i < 51; i++) {
//             line.SetPosition(i, new Vector3(Mathf.Sin(Mathf.Deg2Rad * angle) * radius, 0, Mathf.Cos(Mathf.Deg2Rad * angle) * radius));
//             angle += (360f / 50);
//         }
//     }
// }

using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GarisOrbit : MonoBehaviour
{
    public float radius; 

    void Start()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        
        // KALKULASI RESOLUSI: 360 titik agar lingkaran 100% mulus tanpa patahan
        int jumlahTitik = 360;
        line.positionCount = jumlahTitik + 1;
        line.useWorldSpace = false;
        line.loop = true;

        // KALKULASI KETEBALAN: Dikunci di angka 0.0006 agar setipis gambar referensi
        line.startWidth = 0.0006f;
        line.endWidth = 0.0006f;

        // MENGGAMBAR LINGKARAN SEMPURNA
        float angle = 0f;
        for (int i = 0; i <= jumlahTitik; i++) {
            float x = Mathf.Sin(Mathf.Deg2Rad * angle) * radius;
            float z = Mathf.Cos(Mathf.Deg2Rad * angle) * radius;
            line.SetPosition(i, new Vector3(x, 0, z));
            
            angle += (360f / jumlahTitik);
        }
    }
}