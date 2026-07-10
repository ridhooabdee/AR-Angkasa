using UnityEngine;
using UnityEngine.SceneManagement;
using Vuforia;

public class ARTopBarController : MonoBehaviour
{
    public void OnHomePressed() => SceneManager.LoadScene("MainMenu");
    
    public void OnInfoPressed() => SceneManager.LoadScene("InfoPlanet");
    
    public void OnScanResetPressed()
    {
        // Me-reset pelacakan Vuforia jika marker tersendat
        VuforiaBehaviour.Instance.enabled = false;
        VuforiaBehaviour.Instance.enabled = true;
    }
}