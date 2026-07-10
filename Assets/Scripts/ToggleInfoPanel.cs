using UnityEngine;

public class ToggleInfoPanel : MonoBehaviour
{
    // Variabel ini akan diisi dengan Panel UI yang ingin disembunyikan/dimunculkan
    public GameObject panelInfoSingkat; 

    // Fungsi ini dipanggil saat tombol penutup (toggle) ditekan
    public void ToggleTampilan() 
    {
        if (panelInfoSingkat != null)
        {
            // Jika panel sedang aktif, maka matikan. Jika mati, maka aktifkan.
            panelInfoSingkat.SetActive(!panelInfoSingkat.activeSelf);
        }
    }
}