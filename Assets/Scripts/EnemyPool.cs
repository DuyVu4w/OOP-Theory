using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public GameObject[] prefabs;
    public int numEnemy = 10;
    public int expand = 5;

    [SerializeField]
    public List<GameObject> pool = new List<GameObject>();

    void Start()
    {
        AddToPool(10);
    }

    // add game object to the pool
    public void AddToPool(int numEnemy)
    {
        for (int i = 0; i < numEnemy; i++)
        {
            GameObject enemy = Instantiate(prefabs[i % prefabs.Length]);
            enemy.SetActive(false);

            EnemyBehaviour eb = enemy.GetComponent<EnemyBehaviour>();
            if (eb != null)
                eb.pool = this;

            pool.Add(enemy);
        }
    }

    // get object from the pool
    public GameObject GetEnemy()
    {
        if (pool.Count == 0)
        {
            AddToPool(expand);
        }

        // Lấy phần tử đầu tiên
        GameObject enemy = pool[0];

        // Đổi chỗ với phần tử cuối, sau đó xóa cuối → O(1)
        int lastIndex = pool.Count - 1;
        pool[0] = pool[lastIndex];
        pool.RemoveAt(lastIndex);

        enemy.SetActive(true);
        return enemy;
    }

    // return game object to the pool
    public void ReturnEnemy(GameObject enemy)
    {
        enemy.SetActive(false);
        pool.Add(enemy);
    }
}
