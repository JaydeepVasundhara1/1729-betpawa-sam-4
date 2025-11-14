using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class MyQuickPlay : MonoBehaviour {
	public Text PlayerCountry, OpponentCountry;
	public GameObject Loading;
	public Renderer playerrenderer, opponentRenderer;
	public  Texture[] PlayerTexchure;
	public  string[] AllCountries ;
	static private  int flag_player_no=0;
	static private  int flag_oplayer_no=0;
	public AudioClip buttonSound;
	private bool is_tounament=false;
	public static MyQuickPlay Instance { set; get; }
	public static bool Creating_Team;
	private int First_Index=1; //First Index of Arrays Turns to 0 When a new team is added
	public GameObject Team_Creation;

	void Update()
	{	
    	if (Input.GetKeyDown(KeyCode.Escape))
				Application.Quit();
		
		if (Creating_Team) {
			playerrenderer.enabled = false;
			opponentRenderer.enabled = false;
			gameObject.GetComponent<Canvas> ().enabled = false;
			playerrenderer.enabled = false;
			opponentRenderer.enabled = false;
			
		} else {
			playerrenderer.enabled = true;
			opponentRenderer.enabled = true;
			gameObject.GetComponent<Canvas> ().enabled = true;
			playerrenderer.enabled = true;
			opponentRenderer.enabled = true;
		}
	}




	void Start () {
		
		Instance = this;

		Team_Creation.SetActive (false);
		flag_player_no=PlayerPrefs.GetInt("flag_player_no");
		flag_oplayer_no=PlayerPrefs.GetInt("flag_oplayer_no");


		OpponentCountry.text=AllCountries[flag_oplayer_no];
		PlayerCountry.text=AllCountries[flag_player_no];



		if(is_tounament==true)
		{

			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];
			flag_oplayer_no=20;
		}
		else
		{
			opponentRenderer.material.mainTexture=PlayerTexchure[flag_oplayer_no];
			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];

		}

//		AdsManager.instance.HideCustomBanner ();
	}
	//play button sounds 
	public void PlaySound(){
		this.gameObject.GetComponent<AudioSource> ().PlayOneShot (buttonSound);
	}


	//start game for here 
	public void startMatch(){
		PlaySound ();
		Loading.SetActive (true);
		PlayerPrefs.SetString("isHalfTime", "False");
		PlayerPrefs.SetInt("flag_oplayer_no",flag_oplayer_no);
		PlayerPrefs.SetInt("flag_player_no",flag_player_no);
		PlayerPrefs.SetInt("is_match_start",1);
		PlayerPrefs.SetInt("is_Quickmatch",1);
		Invoke ("matchLoadScene",3f);
	}
	  
	public void matchLoadScene(){
		//PlayerPrefs.SetInt("flag_player_no",0);
		Application.LoadLevel("Football_Match 2"); 
	}

	//for back button 
	public void Back_Button(){
		
		PlaySound ();
//		Loading.active=true;
		Application.LoadLevel("mainmenu"); 
//		AdsManager.instance.showAdsSequences ();
	}


	//change opponent 
	public void BackOpponent(){
		PlaySound ();
		Debug.Log (flag_oplayer_no+" "+PlayerTexchure.Length);
		if(flag_oplayer_no>1)
		{
			
			My_Oponent_Back();
			opponentRenderer.material.mainTexture=PlayerTexchure[flag_oplayer_no];
			OpponentCountry.text=AllCountries[flag_oplayer_no];
		}
	}

	public void NextOpponent(){
		PlaySound ();
		Debug.Log (flag_oplayer_no+" "+PlayerTexchure.Length);
		if(flag_oplayer_no<PlayerTexchure.Length)
		{
			My_Oponent_Next();
			opponentRenderer.material.mainTexture=PlayerTexchure[flag_oplayer_no];
			OpponentCountry.text=AllCountries[flag_oplayer_no];
		}

	
	}
	//change Player
	public void BackPlayer(){
		PlaySound ();

		if(flag_player_no>First_Index)
		{
			Myback_player();
			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];
			PlayerCountry.text=AllCountries[flag_player_no];
		}
	}

	public void NextPlayer(){
		PlaySound ();

		if (flag_player_no < PlayerTexchure.Length - 1) {
			MyNextplayer ();
			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];
			PlayerCountry.text=AllCountries[flag_player_no];
		}
	}

	/// <summary>
	/// M//My private Mathod is here for custom values 	/// </summary>
	/// 

	private void My_Oponent_Next(){
		if(flag_oplayer_no+1!=flag_player_no)
			flag_oplayer_no++;
		else if(flag_oplayer_no+1!=PlayerTexchure.Length-1)
			flag_oplayer_no=flag_oplayer_no+2;

		PlayerPrefs.SetInt("flag_oplayer_no",flag_oplayer_no);
	}

	private void My_Oponent_Back(){
		if(flag_oplayer_no>1)
		{
			if(flag_oplayer_no-1!=flag_player_no)
				flag_oplayer_no--;
			else if(flag_oplayer_no-1!=1)
				flag_oplayer_no=flag_oplayer_no-2;
		}

		PlayerPrefs.SetInt("flag_oplayer_no",flag_oplayer_no);

	}



	private void Myback_player(){
		if(flag_player_no>First_Index)
		{
			if(flag_player_no-1!=flag_oplayer_no)
				flag_player_no--;
			else if(flag_player_no-1!=First_Index)
				flag_player_no=flag_player_no-2;
		}
		PlayerPrefs.SetInt("flag_player_no",flag_player_no);
		Debug.Log (flag_player_no+" "+PlayerTexchure.Length);


	
	}

	private void MyNextplayer(){
		

				if(flag_player_no+1!=flag_oplayer_no)
					flag_player_no++;
		else if(flag_player_no+1!=PlayerTexchure.Length-1)
					flag_player_no=flag_player_no+2;
			PlayerPrefs.SetInt ("flag_player_no", flag_player_no);
		Debug.Log (flag_player_no+" "+PlayerTexchure.Length);
	}

	public void Add_NewTeam(Text name,Texture kit)
	{
		First_Index=0;
		AllCountries [First_Index] = name.text.ToString();
		PlayerTexchure [First_Index] = kit;
		//flag_player_no++;


		//Debug.Log ("A new Team Added:" + name.text.ToString());
	}


	public void EnableTeamCreation()
	{
		Team_Creation.SetActive (true);
		Creating_Team = true;

	}
}
