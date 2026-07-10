using UnityEngine;
[CreateAssetMenu(fileName = "NewPlanet", menuName = "TataSurya/PlanetData")]
public class PlanetData : ScriptableObject {
    public string namaPlanet;
    [TextArea(5, 15)] public string deskripsi;
    public GameObject model3D; 
}