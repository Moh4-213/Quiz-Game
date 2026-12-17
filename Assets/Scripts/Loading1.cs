using DoorScript;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loading1 : MonoBehaviour
{
  
    private float lostimer=0f;
    public float delay;
    public GameObject load;
    public bool sui=false;
    public GameObject music;
    void Start()
    {
      

    }

   
    void Update()
    {


        if (sui)
        {
            lostimer += Time.deltaTime;
            if (lostimer >= delay)
            {
                SceneManager.LoadScene("level 3");
                lostimer = 0f;
            

            }
        }



    }


    public void OnCollisionEnter(Collision collision)
    {

        music.SetActive(false);
        load.SetActive(true);
        sui= true;


    }



}
