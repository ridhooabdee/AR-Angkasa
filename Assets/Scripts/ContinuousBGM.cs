using UnityEngine;

public class ContinuousBGM : MonoBehaviour
{
    // Membuat instance statis agar bisa dicek dari mana saja
    private static ContinuousBGM instance;

    void Awake()
    {
        // Mengecek apakah sudah ada BGM yang menyala
        if (instance == null)
        {
            // Jika belum ada, jadikan ini sebagai BGM utama
            instance = this;
            
            // Perintahkan Unity agar TIDAK menghapus objek ini saat pindah scene
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Jika user kembali ke MainMenu dan BGM lama masih menyala,
            // HANCURKAN BGM yang baru ini agar suara tidak bertumpuk/bergema ganda
            Destroy(gameObject);
        }
    }
}