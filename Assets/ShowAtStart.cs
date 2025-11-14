using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowAtStart : MonoBehaviour {

	// Use this for initialization
	void OnEnable () {
		Invoke ("Show", 3f);

	}
	
	// Update is called once per frame
	void Show () {
		//transform.GetComponent<GoogleMobileAdsDemoScript> ().ShowInterstitial ();
	}
}
