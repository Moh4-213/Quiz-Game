using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
   

   public GameObject Pausemenu;
    void Update()
    {
      if (Input.GetKeyDown(KeyCode.Escape))
      {
        Pausemenu.SetActive(true);
        Time.timeScale = 0;
      }  
      
    }

    public void ResumeButton()
    {
        Pausemenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void RestartButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }
    

    public void Quit()
    {
        PlayerPrefs.SetString("currentLevel",SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu"); //Enter the name of you main menu scene here
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.None;
    }
}
