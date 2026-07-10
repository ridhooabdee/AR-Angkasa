using UnityEngine;
public class HadapKamera : MonoBehaviour {
    void Update() { if(Camera.main) transform.rotation = Camera.main.transform.rotation; }
}