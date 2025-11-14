using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour {

	public float Wait_Time=0;
	float temp;
	void Start () {
		
		temp = Wait_Time;

		gameObject.GetComponent<Animator> ().enabled = true;

	}
	
	// Update is called once per frame
	void Update () {
		
		gameObject.GetComponent<Animator> ().enabled = true;

		if (Wait_Time > 0)
		Wait_Time -= Time.deltaTime;

		if (Wait_Time <= 0) {
			gameObject.GetComponent<Animator> ().enabled = false;
			Wait_Time += Time.deltaTime;
			Debug.Log ("Wait:" + Wait_Time);
			return;
		}
			

	}


}
