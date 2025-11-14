using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class Tournment_2 : MonoBehaviour {
	private string[] AllCountries={"Argentina","Brazil","England","France","Germany","Italy","Portugal","Spain","Switzerland","USA"} ;
	public GameObject Loaing_window;
	public Text playerCountry, oponuntCountry;
	private int teamno=0;
	private int teamno1=0;
	private int group_set=0;
	public Sprite[] Flags;
	public GameObject Player_image, Oponunent_image;
	// Use this for initialization
	void Start () {
		PlayerFlags ();
		oponuntFlags ();
//		AdsManager.instance.ShowupperBanner ();
//		AdsManager.instance.ShowCustomBanner();
	}

	//	// Update is called once per frame
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
			Application.Quit();
	}


	public void PlayTMatch(){
		Loaing_window.active=true;
		PlayerPrefs.SetString("isHalfTime", "False");
		PlayerPrefs.SetInt("is_tournament",2);
		PlayerPrefs.SetInt("is_match_start",1);
		Invoke ("LoadLevel",3f);
	}
	public void LoadLevel(){
		Application.LoadLevel("Football_Match 2"); 
	}
	public void Back_Button(){
//		Loaing_window.active=true;
		Application.LoadLevel("mainmenu"); 
//		AdsManager.instance.showAdsSequences ();
	}
	public void New_Tournment(){
		PlayerPrefs.SetInt("is_tounament_team_set",0);
		PlayerPrefs.SetInt("tounament_status",0);
		Application.LoadLevel("tounament_1"); 
	}

	public void PlayerFlags(){
		teamno=PlayerPrefs.GetInt("flag_player_no");
		Debug.Log (""+teamno);
		Player_image.GetComponent<Image>().sprite=Flags[teamno];
		playerCountry.text=AllCountries[teamno];
	}

	public void oponuntFlags(){

		group_set=PlayerPrefs.GetInt("tounament_status");
		teamno1=PlayerPrefs.GetInt("group_t_"+group_set);
		Debug.Log("s = "+group_set);
		PlayerPrefs.SetInt("flag_oplayer_no",teamno1);
		Oponunent_image.GetComponent<Image>().sprite=Flags[teamno1];
		oponuntCountry.text=AllCountries[teamno1];
	}
}
