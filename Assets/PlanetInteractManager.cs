using UnityEngine;
using UnityEngine.UI; // WAJIB ADA agar Unity mendeteksi komponen Text dan UI
using DG.Tweening;    // WAJIB ADA untuk animasi transisi mulus

public class PlanetInteractManager : MonoBehaviour
{
    // Menggunakan [Header] agar tampilan di Inspector Unity lebih terstruktur
    [Header("Pengaturan Komponen UI & Kamera")]
    public Camera arCamera;
    public GameObject uiPanel;
    public Text teksJudul;
    public Text teksDeskripsi;
    
    // Variabel internal untuk menyimpan data saat Zoom In/Out
    private Transform planetTerpilih;
    private Vector3 posisiLokalAwal;
    private Vector3 skalaAwal;
    private Transform parentAwal;
    
    private bool sedangDiperiksa = false;
    private PlanetaryMotion scriptMotion;

    void Update()
    {
        // Deteksi sentuhan jari (Touch) atau klik mouse
        if ((Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) || Input.GetMouseButtonDown(0))
        {
            Vector3 inputPos = Input.touchCount > 0 ? (Vector3)Input.GetTouch(0).position : Input.mousePosition;
            Ray ray = arCamera.ScreenPointToRay(inputPos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Planet") && !sedangDiperiksa)
                {
                    ZoomInPlanet(hit.transform);
                }
                else if (sedangDiperiksa && hit.transform == planetTerpilih)
                {
                    ZoomOutPlanet();
                }
            }
            else if (sedangDiperiksa)
            {
                // Menutup UI jika user menekan area kosong
                ZoomOutPlanet(); 
            }
        }
    }

    void ZoomInPlanet(Transform planet)
    {
        sedangDiperiksa = true;
        planetTerpilih = planet;

        // Mengambil data teks dari script PlanetData yang menempel di objek 3D
        PlanetData data = planet.GetComponent<PlanetData>();
        if (data != null)
        {
            teksJudul.text = data.namaPlanet;
            teksDeskripsi.text = data.deskripsi;
        }

        // Menyimpan hierarki asal agar planet tidak tersesat saat Zoom Out
        posisiLokalAwal = planet.localPosition;
        skalaAwal = planet.localScale;
        parentAwal = planet.parent;

        // Menghentikan putaran planet
        scriptMotion = planet.GetComponentInParent<PlanetaryMotion>();
        if (scriptMotion != null) scriptMotion.enabled = false;

        // Memindahkan planet ke depan AR Camera
        planet.SetParent(arCamera.transform);

        Vector3 posisiDepanKamera = new Vector3(0, 0, 0.4f); 
        planet.DOLocalMove(posisiDepanKamera, 0.8f).SetEase(Ease.OutBack);
        planet.DOScale(skalaAwal * 3f, 0.8f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            // Memunculkan Panel UI setelah planet selesai bergerak maju
            uiPanel.SetActive(true);
        });
    }

    void ZoomOutPlanet()
    {
        sedangDiperiksa = false;
        
        // Sembunyikan Panel UI segera saat Zoom Out dimulai
        uiPanel.SetActive(false);

        // Kembalikan planet ke induk porosnya
        planetTerpilih.SetParent(parentAwal);

        // Animasi mundur ke lintasan orbit
        planetTerpilih.DOLocalMove(posisiLokalAwal, 0.8f).SetEase(Ease.InOutQuad);
        planetTerpilih.DOScale(skalaAwal, 0.8f).SetEase(Ease.InOutQuad).OnComplete(() =>
        {
            // Menjalankan kembali script orbit
            if (scriptMotion != null) scriptMotion.enabled = true;
            planetTerpilih = null;
        });
    }
}