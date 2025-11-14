
using UnityEngine;
using System.Collections;
using CnControls;
using System;

public class Sphere : MonoBehaviour {
	
	public GameObject owner;	// el jugador que tiene el balon, si null entonces el balon esta "huerfano"
	public GameObject inputPlayer;	// jugador seleccionado para ser controlado por el jugador
	public GameObject lastInputPlayer;	// jugador seleccionado para ser controlado por el jugador
	private GameObject[] players;
	private GameObject[] oponents;
	public Transform shadowBall;
	public Transform blobPlayerSelected;
	public float timeToSelectAgain = 0.0f;
	public GameObject lastCandidatePlayer;
	private GameObject Map_Icon;
	private Color OldColor;
	public static bool kickoff;


	
	[HideInInspector]	
	public float frectangleBannerView;
	[HideInInspector]	
	public float fVertical;
	[HideInInspector]	
	public bool bPassButton;
	[HideInInspector]	
	public bool bShootButton;
	[HideInInspector]
	public bool bShootButtonFinished;
	[HideInInspector]		
	public bool pressiPhoneShootButton = false;
	[HideInInspector]	
	public bool pressiPhonePassButton = false;
	[HideInInspector]	
	public bool pressiPhoneShootButtonEnded = false;
	[HideInInspector]
	public bool pressiPhoneSprintButton=false;

	[HideInInspector]	
	public bool bSprintButton;
	
//	public Joystick_Script joystick;	
	public InGameState_Script inGame;
	public float timeShootButtonPressed = 0.0f;
	public GameObject[] Team_Players;   						//Players Who will be idle before Kickoff
	public GameObject Joystick;
	public GameObject Shoot_Button;
	public GameObject Sprint_Button;
	public GameObject[] Kickoff_Players;


	// Use this for initialization
	void Start () {
		players = GameObject.FindGameObjectsWithTag("PlayerTeam1");		
		oponents = GameObject.FindGameObjectsWithTag("OponentTeam");
//		joystick = GameObject.FindGameObjectWithTag("joystick").GetComponent<Joystick_Script>();
		inGame = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<InGameState_Script>();
		blobPlayerSelected = GameObject.FindGameObjectWithTag("PlayerSelected").transform;		
		OldColor = players[0].transform.GetChild(3).gameObject.GetComponent<Renderer> ().material.color;
		if (kickoff == false) {
			foreach (GameObject Oponent in Team_Players)
			Oponent.GetComponent<Player_Script> ().enabled = false;


			foreach (GameObject player in Kickoff_Players)
				player.GetComponent<Player_Script> ().state = Player_Script.Player_State.RESTING;
		}


		Joystick.SetActive (false);
		Shoot_Button.SetActive (false);
		Sprint_Button.SetActive (false);
	}


	void LateUpdate() {
	
		shadowBall.position = new Vector3( transform.position.x, 0.35f ,transform.position.z );
		shadowBall.rotation = Quaternion.identity;

	}
	
	// Update is called once per frame
	void Update () {
		//Log ("KickOFF:" + kickoff);

		if (kickoff) {
			foreach (GameObject Oponent in Team_Players)
			Oponent.GetComponent<Player_Script> ().enabled = true;
			Joystick.SetActive (true);
			Shoot_Button.SetActive (true);
			Sprint_Button.SetActive (true);
		}
			

		
		// get input
		fVertical = CnInputManager.GetAxis("Vertical");
		frectangleBannerView = CnInputManager.GetAxis("Horizontal");
//		fVertical += joystick.position.y;
//		frectangleBannerView += joystick.position.x;

		bPassButton = CnInputManager.GetButton("Pass") || pressiPhonePassButton;
		bShootButton = CnInputManager.GetButton("Shoot") || pressiPhoneShootButton;

		bSprintButton = CnInputManager.GetButton("Sprint") || pressiPhoneSprintButton;

		
		// ha soltado el boton de chut?
		if (CnInputManager.GetButton("Shoot") || pressiPhoneShootButtonEnded) {
			
			bShootButtonFinished = true;
		}
		
		
		if ( bShootButton ) {
			timeShootButtonPressed += Time.deltaTime;
		
		} else {
			timeShootButtonPressed = 0.0f;
		}
				
		// si tenemos "dueño" nos ajustamos a sus pies...
		if ( owner ) {
			
	 		transform.position = owner.transform.position + owner.transform.forward/1.5f + owner.transform.up/5.0f; 
			float velocity = owner.GetComponent<Player_Script>().actualVelocityPlayer.magnitude;
			
			if ( fVertical == 0.0f && frectangleBannerView == 0.0f  && owner.tag == "PlayerTeam1" ) {
				velocity = 0.0f;
				gameObject.GetComponent<Rigidbody>().angularVelocity = new Vector3(0,0,0);
				
			}
			
			transform.RotateAround( owner.transform.right, velocity*10.0f );
		
		}		
		
		
		
		if ( inGame.state ==  InGameState_Script.InGameState.PLAYING ) {

			ActivateNearestPlayer();
	
			if ( !owner || owner.tag == "PlayerTeam1" )
				ActivateNearestOponent();
		
		}
		
		
		
		
	}

	
	void ActivateNearestOponent() {
	
		float distance = 100000.0f;
		GameObject candidatePlayer = null;
		foreach ( GameObject oponent in oponents ) {			
			
			if ( !oponent.GetComponent<Player_Script>().temporallyUnselectable ) {
				
				oponent.GetComponent<Player_Script>().state = Player_Script.Player_State.MOVE_AUTOMATIC;
				
				Vector3 relativePos = transform.InverseTransformPoint( oponent.transform.position );
				
				float newdistance = relativePos.magnitude;
				
				if ( newdistance < distance ) {
				
					distance = newdistance;
					candidatePlayer = oponent;
					
				}
			}
			
		}
		
		
		if ( candidatePlayer )
			candidatePlayer.GetComponent<Player_Script>().state = Player_Script.Player_State.STOLE_BALL;
		
		
	}
	
	
	void ActivateNearestPlayer() {
		
		// buscamos al judador mas cercano para que se seleccione

		lastInputPlayer = inputPlayer;
		
		float distance = 1000000.0f;
		GameObject candidatePlayer = null;
		foreach ( GameObject player in players ) {			
			player.transform.GetChild(3).gameObject.GetComponent<Renderer> ().material.color = OldColor;
			if ( !player.GetComponent<Player_Script>().temporallyUnselectable ) {

                Vector3 relativePos =  transform.InverseTransformPoint( player.transform.position );
				
				float newdistance = Vector3.Distance(transform.position, player.transform.position);// relativePos.magnitude;

                if ( newdistance < distance ) {
				
					distance = newdistance;
					candidatePlayer = player;
				
					//Map_Icon=candidatePlayer.transform.GetChild(3).gameObject;
					//Map_Icon.GetComponent<Renderer> ().material.color = Color.red;
					
				}
		

			}
			
		}
		
	
		timeToSelectAgain += Time.deltaTime;
		if ( timeToSelectAgain > 0.5f ) {
			inputPlayer = candidatePlayer;
            // blinking current player

            try
            {
                try
                {

                    Map_Icon = inputPlayer.transform.GetChild(3).gameObject;
                    Map_Icon.GetComponent<Renderer>().material.color = Color.red;
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e, this);
                    Map_Icon = inputPlayer.transform.Find("Cube").gameObject;
                    Map_Icon.GetComponent<Renderer>().material.color = Color.red;
                }
            }
            catch (Exception ex) {
			    
			}




			timeToSelectAgain = 0.0f;
		} else {
			candidatePlayer = lastCandidatePlayer;
		}
		
		lastCandidatePlayer = candidatePlayer;

		//lastCandidatePlayer.transform.GetChild(3).gameObject.GetComponent<Renderer> ().material.color = Color.white;
		
		
		if ( inputPlayer != null ) {
			blobPlayerSelected.transform.position = new Vector3( candidatePlayer.transform.position.x, candidatePlayer.transform.position.y+0.1f, candidatePlayer.transform.position.z);
			Quaternion quat = Quaternion.identity;
			blobPlayerSelected.transform.LookAt( new Vector3( blobPlayerSelected.position.x + frectangleBannerView, blobPlayerSelected.position.y, blobPlayerSelected.position.z + fVertical  ) );
	
		
		// ponemos jugador en modo CONTROLLING si no está chutando o pasando
			if ( inputPlayer.GetComponent<Player_Script>().state != Player_Script.Player_State.PASSING &&
			     inputPlayer.GetComponent<Player_Script>().state != Player_Script.Player_State.SHOOTING &&
			     inputPlayer.GetComponent<Player_Script>().state != Player_Script.Player_State.PICK_BALL &&
				inputPlayer.GetComponent<Player_Script>().state != Player_Script.Player_State.CHANGE_DIRECTION
			    )
			{
				inputPlayer.GetComponent<Player_Script>().state = Player_Script.Player_State.CONTROLLING;
			}
		} 
	}
	
		
	
	
}
