using UnityEngine;

using System.Collections;
using UnityEngine.UI;
public class CompleteScripts : MonoBehaviour {
	public Sprite[] Flags;
	public static CompleteScripts instance;
	public GameObject playerFlag, opponentFlag,gameover_window,replay_btn,next_btn;
	public Text text_statment,score;

	static bool is_player_winer=true;	
	private string[] Countries = {"ARG","BRA","ENG","FRA","GER","ITA","POR","SPA","SWI","USA" };
	// Use this for initialization
	void Start () {
		instance = this;
		playerFlag.GetComponent<Image>().sprite=Flags[PlayerPrefs.GetInt("flag_player_no")];
		opponentFlag.GetComponent<Image>().sprite=Flags[PlayerPrefs.GetInt("flag_oplayer_no")];
		score.text = PlayerPrefs.GetInt ("score_player") + "    -     " + PlayerPrefs.GetInt ("score_opponent");
	}
	public void  winner()
	{
		if(PlayerPrefs.GetInt("score_player")>PlayerPrefs.GetInt("score_opponent"))
		{
			text_statment.text="Congratulation you are the Winer.";
			is_player_winer=true;
		}
		else  if(PlayerPrefs.GetInt("score_player")<PlayerPrefs.GetInt("score_opponent"))
		{
			Debug.Log (Countries[PlayerPrefs.GetInt("flag_oplayer_no")]+"  Is Winer");
			text_statment.text=Countries[PlayerPrefs.GetInt("flag_oplayer_no")]+"  Is Winer";
		
			is_player_winer=false;
		}
		else
		{
			text_statment.text="Match Draw !";
			is_player_winer=false;
		}

		score.text = PlayerPrefs.GetInt ("score_player") + "    -     " + PlayerPrefs.GetInt ("score_opponent");
		//GameObject.Find ("Admob").GetComponent<GoogleMobileAdsDemoScript> ().ShowInterstitial ();
	}


	public void manage_window()
	{
		if(PlayerPrefs.GetInt("is_Quickmatch")==1)
		{
			gameover_window.active=true;
			replay_btn.active=true;
			next_btn.active=false;
		}
		else
		{


			if(is_player_winer==true)
			{
				if(PlayerPrefs.GetInt("tounament_status")<=2)
				{
					gameover_window.active=true;
					replay_btn.active=false;
					next_btn.active=true;
					PlayerPrefs.SetInt("tounament_status",(PlayerPrefs.GetInt("tounament_status")+1));
				}
				else
				{
					gameover_window.active=true;
					replay_btn.active=true;
					next_btn.active=false;

					PlayerPrefs.SetInt("tounament_status",0);
					PlayerPrefs.SetInt("is_tounament_team_set",0);
				}
			}
			else
			{
				if(PlayerPrefs.GetInt("tounament_status")<=0)
				{
					gameover_window.active=true;
					replay_btn.active=false;
					next_btn.active=true;
					PlayerPrefs.SetInt("tounament_status",(PlayerPrefs.GetInt("tounament_status")+1));
				}
				else
				{
					gameover_window.active=true;
					replay_btn.active=true;
					next_btn.active=false;

					PlayerPrefs.SetInt("tounament_status",0);
					PlayerPrefs.SetInt("is_tounament_team_set",0);
				}
			}


		}
	}
	// Update is called once per frame
//	void Update () {
//	
//	}
}
