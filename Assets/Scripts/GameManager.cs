using UnityEngine;
public class GameManager : MonoBehaviour {
    public static GameManager Instance;
    public PlanetData planetAktif;
    public PlanetData[] databasePlanet; 
    public int planetAktifIndex = -1; // -1 = Semua tata surya, 0 = Matahari, dst.

    void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Langkah Preventif: Mencegah data hilang
        } else {
            Destroy(gameObject); // Langkah Preventif: Mencegah duplikasi data
        }
    }
}