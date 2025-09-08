using UnityEngine;
using System;
using System.IO;
public class MainManager : MonoBehaviour
{
    public static MainManager instance { get; private set; }


    // Player info
    [SerializeField]
    public string playerName;
    public int gameLevel;
    public int characterIndex;
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SaveData()
    {
        GameData data = new GameData();
        data.playerName = name;
        data.gameLevel = gameLevel;
        data.characterIndex = characterIndex;
        string json = JsonUtility.ToJson(data, true); // true: pretty print
        File.WriteAllText(Application.persistentDataPath + "/save_data.json", json);
    }

    [System.Serializable]
    class GameData
    {
        public string playerName;
        public int gameLevel;
        public int characterIndex;

    }
}
