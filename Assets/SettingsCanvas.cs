using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class SettingsCanvas : MonoBehaviour {
	static int no_times=0;
	static int no_mode=0;
	static int no_speaker=0;
	private string[] mode_string = { "Easy","Medium","Difficult"};
	private string[] time_string = { "5","10","15","30","50"};
	private string[] sound_string = { "On","Off"};
	public Text text_time,text_mode,text_speaker;
	public AudioClip buttonSound;
	// Use this for initialization
	void Start () {
		no_times=PlayerPrefs.GetInt("times");
		text_time.text=time_string[no_times];

		no_mode=PlayerPrefs.GetInt("mode");
		text_mode.text=mode_string[no_mode];
	
		no_speaker=PlayerPrefs.GetInt("sound");
		text_speaker.text=sound_string[1-no_speaker];
	}
	
	public void  setNexttime()
	{
		PlaySound ();
		if(no_times<time_string.Length-1)
				no_times++;
		PlayerPrefs.SetInt("times",no_times);
		text_time.text=time_string[no_times];
	}

	public void SetPerviousTime(){
		PlaySound ();
		if(no_times>0)
			no_times--;
		PlayerPrefs.SetInt("times",no_times);
		text_time.text=time_string[no_times];
	}
	//set mode data

	public void  SetNextMode()
	{
		PlaySound ();
		if(no_mode<mode_string.Length-1)
			no_mode++;
		PlayerPrefs.SetInt("mode",no_mode);
		text_mode.text=mode_string[no_mode];
		Debug.Log ("Next Mode");
	}

	public void SetPerviousMode(){
		PlaySound ();
		if(no_mode>0)
			no_mode--;
		PlayerPrefs.SetInt("mode",no_mode);
		text_mode.text=mode_string[no_mode];
		Debug.Log ("Prev Mode");
	}


//sound settings 


	public void  SetNextSound()

	{
		PlaySound ();
		if(no_speaker<sound_string.Length-1)
			no_speaker++;
		PlayerPrefs.SetInt("sound",0);
		Debug.Log ("Mute");
		text_speaker.text=sound_string[no_speaker];
		AudioListener.volume = 0;
	}

	public void SetPervioussounds(){
		PlaySound ();
		if(no_speaker>0)
			no_speaker--;
		PlayerPrefs.SetInt("sound",1);
		AudioListener.volume = 1;
		text_speaker.text=sound_string[no_speaker];
	}

	//for back button 
	public void Button_back(){
		PlaySound ();
		Application.LoadLevel("mainmenu"); 
//		AdsManager.instance.showAdsSequences ();
	}

	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
			Application.Quit();
	}

	public void PlaySound(){
		this.gameObject.GetComponent<AudioSource> ().PlayOneShot (buttonSound);
	}
}
