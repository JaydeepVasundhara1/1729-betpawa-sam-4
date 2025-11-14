using UnityEngine;
using System.Collections;

public class MyMainMenu : MonoBehaviour
{
    public GameObject Loaing_window, helpImage, Player_Model;
    public AudioClip btn_sound;

    void Start()
    {

        PlayerPrefs.SetInt("flag_player_no", 3);
        PlayerPrefs.SetInt("flag_oplayer_no", 4);
        PlayerPrefs.SetInt("is_match_start", 1);

        if (!PlayerPrefs.HasKey("flag_player_no"))
            PlayerPrefs.SetInt("sound", 1);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void PlaySounds()
    {
        if (PlayerPrefs.GetInt("sound") == 1)
            GetComponent<AudioSource>().PlayOneShot(btn_sound);
    }

    public void QuickMatch()
    {
        PlayerPrefs.SetInt("is_Quickmatch", 1);
        Loaing_window.active = true;
        Player_Model.SetActive(false);
        Invoke("playQuickMatch", 3f);
    }

    public void playQuickMatch()
    {
        Application.LoadLevel("Quickplay");
    }

    public void Start_Tournment()
    {
        PlayerPrefs.SetInt("is_Quickmatch", 0);
        PlayerPrefs.SetInt("is_match_start", 1);
        //		yield new WaitForSeconds(1.3f);
        Loaing_window.active = true;
        Player_Model.SetActive(false);
        Invoke("PlayTournment", 3f);
    }

    public void PlayTournment()
    {
        if (PlayerPrefs.GetInt("is_tounament_team_set") == 0)
            Application.LoadLevel("tounament_1");
        else
        {
            Application.LoadLevel("tounament_2");
        }
    }

    public void Back_Button()
    {
        Application.LoadLevel("mainmenu");
    }

    public void Settings()
    {
        //		Loaing_window.active=true;
        Player_Model.SetActive(false);
        Application.LoadLevel("setting");
    }

    public void HowTo()
    {
        helpImage.SetActive(true);
    }

    public void back()
    {
        helpImage.SetActive(false);
    }
}
