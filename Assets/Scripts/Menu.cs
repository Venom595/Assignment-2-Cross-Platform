using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour 
{
        public void StartGame()
        {
            SceneManager.LoadScene("Game");
        }

        public void QuitGame()
        {
            Debug.Log("Quit Pressed");
            Application.Quit();
        }    
}

