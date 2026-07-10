using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuManager : MonoBehaviour {
    public void MasukAR() { SceneManager.LoadScene("solar"); }
    public void KeluarApp() { Application.Quit(); }
}