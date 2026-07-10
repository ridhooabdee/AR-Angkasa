using UnityEngine;
using TMPro; 
using DG.Tweening;

public class InteraksiAR : MonoBehaviour
{
    [Header("Referensi UI & Kamera")]
    public Camera arCamera;
    public GameObject panelInfo;
    public TMP_Text teksDeskripsi;
    
    private Transform planetTerpilih;
    private Vector3 posisiAsli;
    private Vector3 skalaAsli;
    private Transform parentAsli;
    private PlanetaryMotion gerakOrbit;

    void Start() 
    { 
        panelInfo.SetActive(false); 
    }

    void Update()
    {
        // Deteksi sentuhan (Mobile) atau Klik Mouse (Editor)
        if ((Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) || Input.GetMouseButtonDown(0))
        {
            Vector3 inputPos = Input.touchCount > 0 ? (Vector3)Input.GetTouch(0).position : Input.mousePosition;
            RaycastHit hit;
            Ray ray = arCamera.ScreenPointToRay(inputPos);

            // Jika Raycast mengenai sebuah objek...
            if (Physics.Raycast(ray, out hit))
            {
                // KONDISI 1: Planet diklik DAN belum ada planet yang di-zoom
                if (hit.collider.CompareTag("Planet") && planetTerpilih == null) 
                {
                    MulaiZoomIn(hit.transform);
                } 
                // KONDISI 2: Planet diklik lagi (planet yang sama) saat sedang di-zoom
                else if (planetTerpilih != null && hit.transform == planetTerpilih) 
                {
                    MulaiZoomOut();
                }
            }
        }
    }

    void MulaiZoomIn(Transform planet)
    {
        planetTerpilih = planet;
        
        // Ambil data dari script DataPlanet
        DataPlanet data = planet.GetComponent<DataPlanet>();
        if (data != null) teksDeskripsi.text = data.deskripsi;

        // Simpan posisi asli planet
        posisiAsli = planet.localPosition;
        skalaAsli = planet.localScale;
        parentAsli = planet.parent;

        // Hentikan putaran orbit dan rotasi
        gerakOrbit = planet.GetComponentInParent<PlanetaryMotion>();
        if (gerakOrbit != null) gerakOrbit.enabled = false;

        // Jadikan AR Camera sebagai parent agar planet ikut wajah kita
        planet.SetParent(arCamera.transform);
        
        // Animasi Zoom In (Ditarik ke depan layar)
        Vector3 titikDepanKamera = new Vector3(0, -0.1f, 0.4f); 
        planet.DOLocalMove(titikDepanKamera, 1.2f).SetEase(Ease.OutCubic);
        planet.DOScale(skalaAsli * 3f, 1.2f).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            panelInfo.SetActive(true); // Munculkan teks setelah planet di depan mata
        });
    }

    void MulaiZoomOut()
    {
        panelInfo.SetActive(false); // Sembunyikan teks seketika
        
        // Kembalikan ke Pivot aslinya
        planetTerpilih.SetParent(parentAsli);
        
        // Animasi mundur ke tempat asalnya di tata surya
        planetTerpilih.DOLocalMove(posisiAsli, 1.2f).SetEase(Ease.InOutSine);
        planetTerpilih.DOScale(skalaAsli, 1.2f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            if (gerakOrbit != null) gerakOrbit.enabled = true; // Jalankan lagi rotasinya
            planetTerpilih = null;
        });
    }
}