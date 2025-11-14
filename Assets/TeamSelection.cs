using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeamSelection : MonoBehaviour {

	public Text Team_Name;
	public static Texture Player_Kit;
	public GameObject Loading;
	public Renderer playerrenderer;
	public Texture[] PlayerTexchure;
	//public string[] AllCountries ;
	static private  int flag_player_no=0;
	static private  int flag_oplayer_no=0;
	public AudioClip buttonSound;
	private bool is_tounament=false;
//	public GameObject Main_Canvas; //GameObject of QuickPlay Screen
//	public GameObject Player_Model;
//	public GameObject Opopnent_Model;
	public static bool NewTeamAdded;
	private int First_Index = 1;
	public static Texture Team_Cloth;




	void Start () {
		
		flag_player_no=PlayerPrefs.GetInt("flag_player_no");
		flag_oplayer_no=PlayerPrefs.GetInt("flag_oplayer_no");
//		Main_Canvas.GetComponent<Canvas>().enabled = false;
//		Player_Model.SetActive (false);
//		Opopnent_Model.SetActive (false);
		playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];
		//Debug.Log (flag_player_no);
	}
	
	// Update is called once per frame
	void Update () {
		
	}


	public void PlaySound(){
		this.gameObject.GetComponent<AudioSource> ().PlayOneShot (buttonSound);
	}



	//change Player
	public void BackPlayer(){
		PlaySound ();
		if(flag_player_no>First_Index)
		{
			Myback_player();
			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];

		}
	}

	public void NextPlayer(){
		PlaySound ();
		Debug.Log (flag_player_no+" "+PlayerTexchure.Length);
		if (flag_player_no < PlayerTexchure.Length - 1) {
			MyNextplayer ();
			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];

		}
	}





	private void Myback_player(){
		if(flag_player_no>First_Index)
		{
			if(flag_player_no-1!=flag_oplayer_no)
				flag_player_no--;
			else if(flag_player_no-1!=First_Index)
				flag_player_no=flag_player_no-2;
		}
		//PlayerPrefs.SetInt("flag_player_no",flag_player_no);



	}

	private void MyNextplayer(){


		if(flag_player_no+1!=flag_oplayer_no)
			flag_player_no++;
		else if(flag_player_no+1!=PlayerTexchure.Length-1)
			flag_player_no=flag_player_no+2;
		//PlayerPrefs.SetInt ("flag_player_no", flag_player_no);

	}



	 public void Add_Team()
	{
		NewTeamAdded = true;
		MyQuickPlay.Creating_Team = false;
		Player_Kit = PlayerTexchure [flag_player_no];
		PlayerPrefs.SetString ("Team_Name", Team_Name.text.ToString ());
		Team_Cloth = Player_Kit;
		MyQuickPlay.Instance.Add_NewTeam (Team_Name,Player_Kit);
		gameObject.SetActive (false);

	}

	public void Go_Back()
	{
		//Debug.Log ("Flag Player:" + flag_player_no);

		//PlayerPrefs.SetInt ("flag_player_no", flag_player_no);
		MyQuickPlay.Creating_Team = false;
		//Main_Canvas.GetComponent<Canvas>().enabled = true;
		//Player_Model.SetActive (true);
		//Opopnent_Model.SetActive (true);
		gameObject.SetActive (false);

	}


}
