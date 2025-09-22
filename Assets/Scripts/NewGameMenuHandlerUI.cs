using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NewGameMenuHandlerUI : MonoBehaviour
{
    public GameObject[] character;
    public GameObject arrow;
    public int selectedIndex;
    private string playerName;

    void Awake()
    {
        if (MainManager.instance == null)
        {
            Debug.Log("Can't find MainManager");
            SceneManager.LoadScene(0);
            return;
        }
    }

    void Start()
    {
        MoveArrowToCharacter(0);
    }

    public void MoveArrowToCharacter(int index)
    {
        arrow.transform.position = character[index].transform.position + new Vector3(0, 60, 0);
        selectedIndex = index;
    }

    public void SavePlayerName()
    {
        TMP_InputField nameField = GameObject.Find("Canvas/Container/Name/Input PlayerName").GetComponent<TMP_InputField>();
        playerName = nameField.text.Trim();
    }

    public void StartGame()
    {
        MainManager.instance.playerName = String.IsNullOrEmpty(playerName) ? "UnKnown" : playerName;

        MainManager.instance.characterIndex = selectedIndex;
        MainManager.instance.highestScore = 0;

        MainManager.instance.SaveData();
        SceneManager.LoadScene(2);
    }
}
