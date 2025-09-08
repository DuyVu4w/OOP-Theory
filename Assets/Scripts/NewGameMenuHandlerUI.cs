using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NewGameMenuHandlerUI : MonoBehaviour
{
    public GameObject[] character;
    public GameObject arrow;
    public int selectedIndex;
    private string playerName;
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
        playerName = nameField.text;
    }

    public void StartGame()
    {
        Debug.Log(playerName);
        MainManager.instance.playerName = playerName;
        
        MainManager.instance.characterIndex = selectedIndex;
        MainManager.instance.gameLevel = 1;

        MainManager.instance.SaveData();
        SceneManager.LoadScene(2);
    }
}
