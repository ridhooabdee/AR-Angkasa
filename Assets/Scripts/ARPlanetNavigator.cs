using UnityEngine;
using TMPro; // Menggunakan TextMeshPro

public class ARPlanetNavigator : MonoBehaviour
{
    public PlanetData[] daftarPlanet; // Array ukuran 10 (0=TataSurya, 1=Matahari, dst)
    public Transform targetParent;    // Tempat spawn planet di atas marker
    public TextMeshProUGUI labelNama; // Teks UI untuk nama planet
    
    private int indexSekarang = 0;
    private GameObject modelAktif;

    void Start()
    {
        int indexAwal = 0;
        // Membaca data dari GameManager jika ada
        if (GameManager.Instance != null && GameManager.Instance.planetAktifIndex != -1)
        {
            indexAwal = GameManager.Instance.planetAktifIndex;
            indexSekarang = indexAwal;
        }
        TampilkanPlanetIndex(indexSekarang);
    }

    public void NextPlanet()
    {
        indexSekarang = (indexSekarang + 1) % daftarPlanet.Length;
        TampilkanPlanetIndex(indexSekarang);
    }

    public void PrevPlanet()
    {
        indexSekarang = (indexSekarang - 1 + daftarPlanet.Length) % daftarPlanet.Length;
        TampilkanPlanetIndex(indexSekarang);
    }

    void TampilkanPlanetIndex(int index)
    {
        // Hapus model lama jika ada
        if (modelAktif != null) Destroy(modelAktif);

        PlanetData data = daftarPlanet[index];
        
        // Memunculkan model baru dan menjadikannya child dari Image Target agar ikut bergerak dengan marker
        modelAktif = Instantiate(data.model3D, targetParent.position, Quaternion.identity, targetParent);

        // PENCEGAHAN ERROR ROTASI: Index 0 adalah Tata Surya (sudah punya rotasi sendiri).
        // Hanya planet tunggal (Index > 0) yang ditambahkan AutoRotate.
        if (index != 0) 
        {
            modelAktif.AddComponent<AutoRotate>();
        }

        labelNama.text = data.namaPlanet.ToUpper();

        // Update data ke GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.planetAktif = data;
            GameManager.Instance.planetAktifIndex = index;
        }
    }
}