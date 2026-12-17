using System.Collections;
using UnityEngine;

namespace Explode
{
    [RequireComponent(typeof(Transform))]
    public class DoorExplosion : MonoBehaviour
    {
        public GameObject explosion;
        public GameObject lostUI;
        private DoorScript.Door door;
        public bool isCorrect;
        public float delay;
        public bool Lost;
        private float lostimer = 0f;
        public GameObject music;
        void Start()
        {
            door = GetComponent<DoorScript.Door>();
            explosion.SetActive(false);

        }

        void Update()
        {
            if (door.open && !isCorrect && Lost)
            {
                explosion.SetActive(true);
                music.SetActive(false);

                lostimer += Time.deltaTime;
                if (lostimer >= delay)
                {
                    lostUI.SetActive(true);
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    Lost = false;
                    lostimer = 0f;


                }

            }
        }

    }
}