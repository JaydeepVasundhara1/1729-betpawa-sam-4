using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class ScoreBarSow : MonoBehaviour
{
    public Sprite[] Flags;
    public Sprite[] Custom_Flags;
    private int playernumber, opponentnumber;
    private string[] Countries = { "ARG", "BRA", "ENG", "FRA", "GER", "ITA", "POR", "SPA", "SWI", "USA" };
    public GameObject playerFlag, opponentFlag;
    public Text playerGoal, opponentGoal, playercountry, opponentCountry, timeText;
    private int selected_Flag;

    void Start()
    {
        if (TeamSelection.NewTeamAdded == true)
        {
            selected_Flag = PlayerPrefs.GetInt("Selected_Flag");
            Debug.Log("Selected Flag" + selected_Flag);
            Flags[0] = Custom_Flags[selected_Flag];
        }

        if (PlayerPrefs.GetString("isHalfTime", "False") == "False")
        {
            playernumber = PlayerPrefs.GetInt("flag_oplayer_no");
            opponentnumber = PlayerPrefs.GetInt("flag_player_no");
            Debug.Log("PlayerNumber:" + playernumber);
            Debug.Log("OpponentNumber:" + opponentnumber);
        }
        else
        {
            playernumber = PlayerPrefs.GetInt("flag_player_no");
            opponentnumber = PlayerPrefs.GetInt("flag_oplayer_no");
            Sphere.kickoff = false;
        }

        Debug.Log("<color=yellow> PlayerNumber==>>" + playernumber);
        Debug.Log("<color=yellow> OpponentNumber==>>" + opponentnumber);

        opponentFlag.GetComponent<Image>().sprite = Flags[opponentnumber];

        playerFlag.GetComponent<Image>().sprite = Flags[playernumber];
        //Team_Number=PlayerPrefs.GetInt("flag_oplayer_no");
        playercountry.text = Countries[playernumber];

        Debug.Log("New Team Added:" + TeamSelection.NewTeamAdded);
        Debug.Log("PlayerNumber Changed?:" + playernumber);

        if (TeamSelection.NewTeamAdded == true)
        {
            //if (TeamClothChange.Player_Index == 0)
            //    opponentCountry.text = PlayerPrefs.GetString("Team_Name");
            //else
            //    opponentCountry.text = Countries[opponentnumber];

        }
        else
            opponentCountry.text = Countries[opponentnumber];
    }

    void Update()
    {

    }
}
