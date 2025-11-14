using UnityEngine;
using System.Collections;

public class GameDialogs : MonoBehaviour {
	public GameObject PausePannel,CompletePannel,FailedPannel;	// Use this for initialization
	void Start () {
//		AdsManager.instance.HideupperBanner ();
//		AdsManager.instance.HideCustomBanner ();
	
	}

	// Update is called once per frame
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
			Application.Quit();
	}



	public void OnTabPause(){
		if(	PlayerPrefs.GetInt("is_game_over")==0)
		{
			PausePannel.SetActive (true);
			Time.timeScale=0;
			PausePannel.SetActive (true);
		} 
//		AdsManager.instance.showAdsSequences ();
		ShowBanners ();
	}


	public void OnTabResume()
	{
		Time.timeScale=1;
		PausePannel.active=false;
		HideBanner ();
	}
	public void OnTabRestart()
	{
		PlayerPrefs.SetString("isHalfTime", "False");
		if(PlayerPrefs.GetInt("is_Quickmatch")==1)
		{
			Time.timeScale=1;
			PlayerPrefs.SetInt("is_match_start",1);
			Application.LoadLevel("Football_Match 2"); 
		}
		else
		{
			Time.timeScale=1;
			PlayerPrefs.SetInt("is_match_start",1);
			Application.LoadLevel("tounament_1"); 
		}
	}
	public void OnTabHome()
	{
		PlayerPrefs.SetInt("is_match_start",1);
		Time.timeScale=1;
		Application.LoadLevel("mainmenu"); 
	}

	public void OnTabNext(){
		Time.timeScale=1;
		PlayerPrefs.SetInt("is_match_start",1);
		Application.LoadLevel("tounament_2"); 
	}
	public void OntabNextHalf(){
		PlayerPrefs.SetInt("is_game_over",0);
		Time.timeScale=1;
		PlayerPrefs.SetInt("is_match_start",0);
		Sphere.kickoff = false;
		Application.LoadLevel("Football_Match 2");  

	}

	public void ShowBanners(){
//		AdsManager.instance.ShowupperBanner ();
//		AdsManager.instance.ShowCustomBanner();
	}
	public void HideBanner(){
//		AdsManager.instance.HideupperBanner ();
//		AdsManager.instance.HideCustomBanner();
	}
}
