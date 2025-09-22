using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    public GameManager gameManager;
    public EnemyPool pool;

    public float repeatSpawn = 1f;       // thời gian spawn ban đầu
    private float timeSpawn = 0f;        // thời điểm spawn tiếp theo
    public float upgradeInterval = 10f;  // thời gian mỗi lần nâng cấp
    private float upgradeTime = 0f;      // thời điểm upgrade tiếp theo

    private int waveCount = 0;
    void Start()
    {
        // lần upgrade đầu tiên sau 10s
        upgradeTime = Time.time + upgradeInterval;
    }

    void Update()
    {
        // tăng enemy và giảm thời gian spawn sau mỗi upgradeInterval
        
        if (Time.time > upgradeTime && waveCount < 5)
        {
            pool.AddToPool(5);

            // giảm thời gian spawn nhưng không dưới 0.3s
            repeatSpawn = Mathf.Max(0.3f, repeatSpawn - 0.1f);
            
            // đặt lại thời điểm upgrade tiếp theo
            upgradeTime = Time.time + upgradeInterval;
            waveCount++;
        }

        // chỉ spawn khi game đang hoạt động
        if (gameManager.isActive())
        {
            Spawn();
        }
    }

    public void Spawn()
    {
        if (Time.time > timeSpawn)
        {
            float randX = Random.Range(-17, 10);
            float randY = Random.Range(-12, 9);

            GameObject enemy = pool.GetEnemy();
            if (enemy != null)
            {
                enemy.transform.position = new Vector3(randX, randY, 0);
            }

            // đặt thời điểm spawn tiếp theo
            timeSpawn = Time.time + repeatSpawn;
        }
    }
}
