using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class scaleAndDisappGUIT : MonoBehaviour
{

    //public bool isToBeScaled;
    //public bool isToBeDisappeared;


    //GUITexture thisGUITexture;
    Color newColor;
    bool check;
    float alpha;

    // Use this for initialization
    
    void Start()
    {
        //thisGUITexture = GetComponent<GUITexture>();
        //thisGUITexture.pixelInset = new Rect(-Screen.width / 4, -((Screen.width / 2) * 0.42f) / 2, Screen.width / 2, (Screen.width / 2) * 0.42f);
        gameObject.SetActive(false);
        //thisGUITexture.pixelInset.width = Screen.width;
        //thisGUITexture.pixelInset.height = Screen.width * 0.42f;
    }

    void OnEnable()
    {
        check = true;
        alpha = 1.0f;
        newColor = new Color(1f, 1f, 1f, alpha);
    }

    // Update is called once per frame
    void Update()
    {
        if (check)
        {
            alpha -= 0.01f;
            newColor = new Color(1f, 1f, 1f, alpha);
            //thisGUITexture.color = newColor;
            if (alpha < 0.01f)
            {
                check = false;
                gameObject.SetActive(false);
            }
        }
    }
}
