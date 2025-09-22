using System;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyBehaviour : CharacterBehaviour
{
    private GameObject targetPlayer;
    public BoxCollider2D damageZone;

    // tham chiếu tới pool
    [SerializeField]
    private GameManager gameManager;
    public EnemyPool pool;

    private void Start()
    {
        GetAnimatorAndRigidbody();
        targetPlayer = GameObject.FindGameObjectWithTag("Player");
        isMoving = true;

        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (!gameManager.isActive() && gameObject.activeSelf)
        {
            //Destroy(gameObject);
            pool.ReturnEnemy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    public override void Move()
    {
        if (!gameManager.isActive())
            return;

        Vector2 direction = targetPlayer.transform.position - transform.position;
        //isMoving = direction.sqrMagnitude > .5f;


        if (isMoving)
        {
            direction = direction.normalized;
            // transform.Translate(direction * moveSpeed * Time.fixedDeltaTime);
            p_rb.MovePosition(p_rb.position + direction * moveSpeed * Time.fixedDeltaTime);

            // xoay mặt theo hướng nhân vật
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
            Attack();
        }
    }

    private void Attack()
    {
        isAttacking = true;
        damageZone.enabled = true; // enable collider
        p_ani.SetTrigger("2_Attack");
        Invoke("EndAttack", attackColdDown);
    }

    public void EndAttack()
    {
        damageZone.enabled = false; // disable collider
        isAttacking = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Damage"))
        {
            hp -= gameManager.playerDame;
            if (hp <= 0)
            {
                pool.ReturnEnemy(gameObject);
                gameManager.IncreaseScore();
            }
            gameManager.source.PlayOneShot(takeDame_sfx, .5f);
        }
    }
    
}
