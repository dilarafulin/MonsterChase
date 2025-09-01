using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameplayUICo : MonoBehaviour
{
   

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }

    public void HomeButton()
    {
        SceneManager.LoadScene("MainMenu");
    }

}
