using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.InteropServices;
public class GameManager : MonoBehaviour
{
    public MainManager mainManager;
    public GameObject[] characterPrefabs;

    // UI 
    public GameObject gameOverGroup;
    public TextMeshProUGUI playerName;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI currentScore;
    public Slider hpBar;


    // Player
    public GameObject player;
    private int playerHp;
    public int playerDame;

    private int score;
    private int bestScore = 0;

    // Game control
    private bool isGameActive = true;
    public SpawnEnemy spawnEnemy;


    // camera
    public Camera mainCamera;

    // audio
    public AudioSource source;
    public AudioClip gameOverSFX;

    void Awake()
    {
        if (MainManager.instance == null)
        {
            Debug.Log("Can't find MainManager");
            SceneManager.LoadScene(0);
            return;
        }

        mainManager = GameObject.Find("MainManager").GetComponent<MainManager>();

        player = Instantiate(characterPrefabs[mainManager.characterIndex],
                            new Vector3(0, 0, 0),
                            characterPrefabs[mainManager.characterIndex].transform.rotation);
        player.SetActive(true);

        playerName.text = MainManager.instance.playerName;
        bestScore = MainManager.instance.highestScore;
        bestScoreText.text = "Best score: " + bestScore;
        playerHp = player.GetComponent<PlayerController>().hp;
        playerDame = player.GetComponent<PlayerController>().damage;
        hpBar.maxValue = playerHp;
        hpBar.value = playerHp;
    }

    void Start()
    {
        mainCamera.GetComponent<FollowPlayer>().AttachPlayer(player);
        source.PlayDelayed(2);
    }

    public bool isActive()
    {
        return isGameActive;
    }

    public void PlayerTakeDamage()
    {
        playerHp--;
        hpBar.value = playerHp;
        if (playerHp <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {

        player.SetActive(false);  
        isGameActive = false;

        // UI
        gameOverGroup.SetActive(true);
        hpBar.gameObject.SetActive(false);
        playerName.gameObject.SetActive(false);
        currentScore.gameObject.SetActive(false);
        bestScoreText.gameObject.SetActive(false);

        // save Data
        MainManager.instance.highestScore = bestScore;
        MainManager.instance.SaveData();

        source.Stop();
        source.PlayOneShot(gameOverSFX, 1);
    }

    public void IncreaseScore()
    {
        score++;
        if (score > bestScore)
        {
            bestScore = score;
            MainManager.instance.highestScore = bestScore;
            bestScoreText.text = "Best score: " + bestScore;
        }

        currentScore.text = "Score: " + score;
    }


    // Butom
    public void Quit()
    {
        SceneManager.LoadScene(0);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
