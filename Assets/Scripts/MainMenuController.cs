using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void OnMulaiPressed() => SceneManager.LoadScene("solar");
    public void OnPetunjukPressed() => SceneManager.LoadScene("Petunjuk");
    public void OnCreditPressed() => SceneManager.LoadScene("Credits");

    public void OnExitPressed()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}