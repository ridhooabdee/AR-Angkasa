using UnityEngine;
public class PlanetaryMotion : MonoBehaviour
{
    public float kecepatanOrbit;
    public float kecepatanRotasiPribadi;
    public Transform modelObjek; 
    void Update() {
        transform.Rotate(Vector3.up * kecepatanOrbit * Time.deltaTime);
        if (modelObjek != null) modelObjek.Rotate(Vector3.up * kecepatanRotasiPribadi * Time.deltaTime);
    }
}