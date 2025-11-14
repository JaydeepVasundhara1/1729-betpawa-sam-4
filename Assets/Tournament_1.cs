using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class Tournament_1 : MonoBehaviour {

	public Text PlayerCountry;
	public GameObject Loading;
	public Renderer playerrenderer;
	public Texture[] PlayerTexchure;
	private string[] AllCountries={"Argentina","Brazil","England","France","Germany","Italy","Portugal","Spain","Switzerland","USA"} ;
	static private  int flag_player_no=0;
	static private  int flag_oplayer_no=0;
	public AudioClip buttonSound;
	private bool is_tounament=false;
	void Start () {
		flag_player_no=PlayerPrefs.GetInt("flag_player_no");
		flag_oplayer_no=PlayerPrefs.GetInt("flag_oplayer_no");


//		OpponentCountry.text=AllCountries[flag_oplayer_no];
		PlayerCountry.text=AllCountries[flag_player_no];



		if(is_tounament==true)
		{

			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];
			flag_oplayer_no=20;
		}
		else
		{
//			opponentRenderer.material.mainTexture=PlayerTexchure[flag_oplayer_no];
			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];

		}
//		AdsManager.instance.ShowupperBanner ();
//		AdsManager.instance.ShowCustomBanner();

	}
	//play button sounds 
	public void PlaySound(){
		this.gameObject.GetComponent<AudioSource> ().PlayOneShot (buttonSound);
	}


	//start game for here 

	//for back button 
	public void Back_Button(){
		PlaySound ();
//		Loading.active=true;
		Application.LoadLevel("mainmenu"); 
//		AdsManager.instance.showAdsSequences ();
	}


	//change opponent 
//	public void BackOpponent(){
//		PlaySound ();
//		if(flag_oplayer_no>0)
//		{
//
//			My_Oponent_Back();
//			opponentRenderer.material.mainTexture=PlayerTexchure[flag_oplayer_no];
//			OpponentCountry.text=AllCountries[flag_oplayer_no];
//		}
//	}
//
//	public void NextOpponent(){
//		PlaySound ();
//		if(flag_oplayer_no<PlayerTexchure.Length-1)
//		{
//			My_Oponent_Next();
//			opponentRenderer.material.mainTexture=PlayerTexchure[flag_oplayer_no];
//			OpponentCountry.text=AllCountries[flag_oplayer_no];
//		}
//
//
//	}
	//change Player
	public void BackPlayer(){
		PlaySound ();
		if(flag_player_no>0)
		{
			Myback_player();
			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];
			PlayerCountry.text=AllCountries[flag_player_no];
		}
	}

	public void NextPlayer(){
		PlaySound ();
		Debug.Log (flag_player_no+" "+PlayerTexchure.Length);
		if (flag_player_no < PlayerTexchure.Length - 1) {
			MyNextplayer ();
			playerrenderer.material.mainTexture=PlayerTexchure[flag_player_no];
			PlayerCountry.text=AllCountries[flag_player_no];
		}
	}

	/// <summary>
	/// M//My private Mathod is here for custom values 	/// </summary>
	/// 

//	private void My_Oponent_Next(){
//		if(flag_oplayer_no+1!=flag_player_no)
//			flag_oplayer_no++;
//		else if(flag_oplayer_no+1!=PlayerTexchure.Length-1)
//			flag_oplayer_no=flag_oplayer_no+2;
//
//		PlayerPrefs.SetInt("flag_oplayer_no",flag_oplayer_no);
//	}
//
//	private void My_Oponent_Back(){
//		if(flag_oplayer_no>0)
//		{
//			if(flag_oplayer_no-1!=flag_player_no)
//				flag_oplayer_no--;
//			else if(flag_oplayer_no-1!=0)
//				flag_oplayer_no=flag_oplayer_no-2;
//		}
//
//		PlayerPrefs.SetInt("flag_oplayer_no",flag_oplayer_no);
//
//	}



	private void Myback_player(){
		if(flag_player_no>0)
		{
			if(flag_player_no-1!=flag_oplayer_no)
				flag_player_no--;
			else if(flag_player_no-1!=0)
				flag_player_no=flag_player_no-2;
		}
		PlayerPrefs.SetInt("flag_player_no",flag_player_no);



	}

	private void MyNextplayer(){


		if(flag_player_no+1!=flag_oplayer_no)
			flag_player_no++;
		else if(flag_player_no+1!=PlayerTexchure.Length-1)
			flag_player_no=flag_player_no+2;
		PlayerPrefs.SetInt ("flag_player_no", flag_player_no);

	}

	//start tournment 
	public void startTournment(){
		PlayerPrefs.SetString("isHalfTime", "False");
		set_tounament();
//		Loading.active=true;
		Application.LoadLevel("tounament_2");
	}

	public void set_tounament()
	{
		int group_1=0;
		int group_2=0;
		int group_3=0;
		int group_4=0;
		flag_player_no=PlayerPrefs.GetInt("flag_player_no");
		group_1=Random.Range(0,10);
		while(flag_player_no==group_1)
			group_1=Random.Range(0,10);

		while(flag_player_no==group_2||group_1==group_2)
			group_2=Random.Range(0,10);

		while(flag_player_no==group_3||group_3==group_1||group_3==group_2)
			group_3=Random.Range(0,10);

		while(flag_player_no==group_4||group_4==group_1||group_4==group_2||group_4==group_3)
			group_4=Random.Range(0,10);

		Debug.Log("  p1="+group_1+"  p2="+group_2+"  p3="+group_3+"  p4="+group_4+"  "+flag_player_no);
		PlayerPrefs.SetInt("group_t_"+0,group_1);
		PlayerPrefs.SetInt("group_t_"+1,group_2);
		PlayerPrefs.SetInt("group_t_"+2,group_3);
		PlayerPrefs.SetInt("group_t_"+3,group_4);

		PlayerPrefs.SetInt("is_tounament_team_set",1);
		PlayerPrefs.SetInt("tounament_status",0);
	}

}
