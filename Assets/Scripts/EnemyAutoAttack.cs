using UnityEngine;

public class EnemyAutoAttack : MonoBehaviour
{
    public EnemyBehaviour enemy;
    public bool isInAttackRange = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        isInAttackRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        isInAttackRange = false;
    }

    void FixedUpdate()
    {
        if (isInAttackRange)
        {
            enemy.TryAttack();
        }
    }
}
