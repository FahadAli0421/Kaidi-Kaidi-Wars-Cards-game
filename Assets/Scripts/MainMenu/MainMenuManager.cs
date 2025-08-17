using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public GameObject loadingScreen;
    public TMP_InputField PlayerName;
    public TMP_Text GameDifficulty;
    public TMP_Text NumberOfPlayers;
    public GameObject NameMissingMsg;
    
    void Start()
    {
        loadingScreen.SetActive(false);
        NameMissingMsg.SetActive(false);
    }

    void Update()
    {
        updateNameMissing();
        Debug.Log("Player Name: " + PlayerName.text);
    }

    void updateNameMissing()
    {
        if (PlayerName.text != "")
        {
            NameMissingMsg.SetActive(false);
        }
    }

    void updatePlayerInfo()
    {
        if(PlayerName.text == "")
        {
            NameMissingMsg.SetActive(true);
        }
        else
        {
            NameMissingMsg.SetActive(false); 
        }
    }

    public void MakeMatch()
    {
        updatePlayerInfo();
        Debug.Log("Player Name1: " + PlayerName.text);
        if (PlayerName.text != "")
        {
            loadingScreen.SetActive(true);
        }
    }
}
