using UnityEngine;
using System;
using System.IO;
public class MainManager : MonoBehaviour
{
    public static MainManager instance { get; private set; }

    // Player info
    [SerializeField]
    public string playerName;
    public int highestScore;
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
        data.playerName = playerName;
        data.highestScore = highestScore;
        data.characterIndex = characterIndex;
        string json = JsonUtility.ToJson(data, true); // true: pretty print
        File.WriteAllText(Application.persistentDataPath + "/save_data.json", json);
    }

    public Boolean LoadData()
    {
        string path = Application.persistentDataPath + "/save_data.json";
        if (File.Exists(path))
        {
            Debug.Log(path);
            string json = File.ReadAllText(path);
            GameData data = JsonUtility.FromJson<GameData>(json);

            // Gán dữ liệu ngược lại vào các biến
            playerName = data.playerName;
            highestScore = data.highestScore;
            characterIndex = data.characterIndex;
            return true;
        }
        else
        {
            Debug.Log("Save file not found, using default values.");
            return false;
        }
    }


    [System.Serializable]
    class GameData
    {
        public string playerName;
        public int highestScore;
        public int characterIndex;

    }
}
