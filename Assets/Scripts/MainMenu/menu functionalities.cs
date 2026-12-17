using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menufunctionalities : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
  public  void StartGame()
    {
        SceneManager.LoadScene("level 1");



    }
    public void Continue()
    {
        if (string.IsNullOrEmpty(PlayerPrefs.GetString("currentLevel"))) 
            return;

        string current = PlayerPrefs.GetString("currentLevel");

        SceneManager.LoadScene(current);

    }
    public void Quit()
    {
        Application.Quit();
    }
}
