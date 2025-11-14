using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
//using GameAnalyticsSDK;
public class Splash : MonoBehaviour {

    // Use this for initialization

    private void Awake()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
    }
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
			Application.Quit();
	}
	void Start () {
//		GameAnalytics.Initialize ();
		Invoke ("LoadScene",4f);

	}
	
	void LoadScene(){
		SceneManager.LoadScene (SceneManager.GetActiveScene().buildIndex+1);
	}
	// Update is called once per frame

}
