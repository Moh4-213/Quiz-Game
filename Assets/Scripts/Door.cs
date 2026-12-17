using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
namespace DoorScript
{
	[RequireComponent(typeof(AudioSource))]


public class Door : MonoBehaviour {
	public bool open;
	public float smooth = 1.0f;
	float DoorOpenAngle = -90.0f;
	public AudioSource asource;
	public AudioClip openDoor,closeDoor;
	public bool isLocked;

	// Use this for initialization
	void Start () {
		asource = GetComponent<AudioSource> ();
	}
	
	// Update is called once per frame
	void Update () {

			if (!isLocked)
			{
				if (open)
				{
					var target = Quaternion.Euler(0, DoorOpenAngle, 0);
					transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * 5 * smooth);

				}
			}
			
	}

	public void OpenDoor(){
		open =!open;
		asource.clip = openDoor;
		asource.Play ();
	}
	

        

    }
}