using UnityEngine;
using UnityEngine.SceneManagement;

public class PetunjukController : MonoBehaviour
{
    public void OnKembaliPressed() => SceneManager.LoadScene("MainMenu");

}