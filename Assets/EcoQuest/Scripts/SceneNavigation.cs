
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void OpenEcoQuiz()
    {
        SceneManager.LoadScene("EcoQuiz");
    }
}
