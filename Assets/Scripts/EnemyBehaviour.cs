using UnityEngine;

public class EnemyBehaviour : CharacterBehaviour
{
    private GameObject targetPlayer;

    private void Start()
    {
        GetAnimatorAndRigidbody();
        targetPlayer = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {

    }

    private void FixedUpdate()
    {
        Move();
    }

    public override void Move()
    {
        Vector2 direction = targetPlayer.transform.position - transform.position;
        isMoving = direction.sqrMagnitude > .2f;

        if (isMoving)
        {
            direction = direction.normalized;
            p_rb.MovePosition(p_rb.position + direction * moveSpeed * Time.fixedDeltaTime);

            if (direction.x > 0 && facingLeft)
            {
                RotateGameObject();
                facingLeft = false;
            }
            else if (direction.x < 0 && !facingLeft)
            {
                RotateGameObject();
                facingLeft = true;
            }
        }
        p_ani.SetBool("1_Move", isMoving);
    }

    public void TryAttack()
    {
        if (Time.time >= attackTime + attackColdDown && !isAttacking)
        {
            attackTime = Time.time;
            Debug.Log("Try Attack");
            Attack();
        }
    }

    private void Attack()
    {
        isAttacking = true;
        p_ani.SetTrigger("2_Attack");
        Debug.Log("Attack");
        Invoke("EndAttack", attackColdDown);
    }

    public void EndAttack()
    {
        Debug.Log("Attack end");
        isAttacking = false;
    }
}
