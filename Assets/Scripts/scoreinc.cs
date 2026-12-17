using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class scoreinc : MonoBehaviour
{
    private Explode.DoorExplosion explode;
    public bool usable = true;
    public bool trig=false;
    public Text text;
    public int score;
    public GameObject door;


    void Start()
    {
        explode = door.GetComponent<Explode.DoorExplosion>();




    }





    void Update()
    {
        if(explode.isCorrect && trig && usable)
        {
           score =  int.Parse(text.GetComponent<Text>().text);
            score++;

            text.GetComponent<Text>().text = score.ToString();

            usable = false;
        }





        
    }

    public void OnTriggerEnter(Collider other)
    {
        trig = true;




    }
}
