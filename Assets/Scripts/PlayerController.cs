using System.Runtime.InteropServices.WindowsRuntime;
using Unity.Burst.Intrinsics;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : CharacterBehaviour
{
    public InputActionAsset InputActions;

    private InputAction p_moveAction;
    private InputAction p_attackAction;

    private Vector2 p_moveAmt;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();

        p_moveAction = InputSystem.actions.FindAction("Move");
        p_attackAction = InputSystem.actions.FindAction("Attack");

        // Attack 
        p_attackAction.performed += ctx => TryAttack();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        GetAnimatorAndRigidbody();
    }

    private void Update()
    {
        p_moveAmt = p_moveAction.ReadValue<Vector2>();

    }

    private void FixedUpdate()
    {
        Move();
    }

    public override void Move()
    {
        isMoving = p_moveAmt.sqrMagnitude > 0.01f;
        if (isMoving)
        {
            p_rb.MovePosition(p_rb.position + p_moveAmt * moveSpeed * Time.fixedDeltaTime);

            // xoay nhân vật để phù hợp với hướng đi
            if (p_moveAmt.x > 0 && facingLeft)
            {
                RotateGameObject();
                facingLeft = false;
            }
            else if (p_moveAmt.x < 0 && !facingLeft)
            {
                RotateGameObject();
                facingLeft = true;
            }

        }

        p_ani.SetBool("1_Move", isMoving);
    }

    // Attack 

    private void TryAttack()
    {
        if (Time.time > attackTime + attackColdDown && !isAttacking)
        {
            attackTime = Time.time;
            Attack();
        }
    }

    public void Attack()
    {
        isAttacking = true;
        p_ani.SetTrigger("2_Attack");
        Invoke(nameof(EndAttack), attackColdDown);
    }

    public void EndAttack()
    {
        isAttacking = false;
    }
}
