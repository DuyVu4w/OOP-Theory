using NUnit.Framework;
using UnityEngine;

public class EnemyAutoAttack : MonoBehaviour
{
    public EnemyBehaviour enemy;
    public bool isInAttackRange = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            enemy.isMoving = false;
            isInAttackRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            enemy.isMoving = true;
            isInAttackRange = false;
        }
    }

    void FixedUpdate()
    {
        if (isInAttackRange)
        {
            enemy.TryAttack();
        }
    }
}
