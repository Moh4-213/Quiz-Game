using DoorScript;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loading3 : MonoBehaviour
{
  
    public bool sui=false;
  
    void Start()
    {
      

    }

   
    void Update()
    {


        if (sui)
        {

            SceneManager.LoadScene("MainMenu");
            Cursor.lockState = CursorLockMode.None;


        }



    }


    public void OnCollisionEnter(Collision collision)
    {

      
        sui= true;


    }



}
