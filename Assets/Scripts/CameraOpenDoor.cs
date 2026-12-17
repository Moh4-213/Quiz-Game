using DoorScript;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CameraDoorScript
{
public class CameraOpenDoor : MonoBehaviour {
	public float DistanceOpen=3;
	public GameObject text;
	public Door Door;
		string vat;


    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		RaycastHit hit;
		if (Physics.Raycast (transform.position, transform.forward, out hit, DistanceOpen)) {
				if (hit.transform.GetComponent<DoorScript.Door>() && hit.transform.GetComponent<DoorScript.Door>().open== false && hit.transform.GetComponent<DoorScript.Door>().isLocked == false ) {
				text.SetActive (true);
					if (Input.GetKeyDown(KeyCode.E))
					{	hit.transform.GetComponent<DoorScript.Door>().OpenDoor();

					
						
						vat = hit.collider.tag;
						if (vat != "Untagged")
						{
							GameObject[] doors = GameObject.FindGameObjectsWithTag(vat);
							foreach (GameObject obj in doors)
							{if(obj == hit.transform.gameObject) { continue; }
								obj.GetComponent<DoorScript.Door>().isLocked = true;
							}
						}




                    }
			}else{
				text.SetActive (false);
			}
		}else{
			text.SetActive (false);
		}
	}
}
}
