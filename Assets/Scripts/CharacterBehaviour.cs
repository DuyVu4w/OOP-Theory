using UnityEngine;

public abstract class CharacterBehaviour : MonoBehaviour
{
    protected Animator p_ani;
    protected Rigidbody2D p_rb;
    public AudioClip takeDame_sfx;
    public int hp;
    public int damage = 1;

    public float moveSpeed = 5;
    public bool facingLeft = true;

    public bool isAttacking = false;
    public bool isMoving = false;

    // Attack
    protected float attackTime;
    public float attackColdDown = 1;

    public void GetAnimatorAndRigidbody()
    {
        p_ani = GetComponentInChildren<Animator>();
        p_rb = GetComponent<Rigidbody2D>();
    }

    public void RotateGameObject()
    {
        transform.Rotate(0, 180, 0);
    }

    public abstract void Move();

    public void TakeDame()
    { }
    

}
