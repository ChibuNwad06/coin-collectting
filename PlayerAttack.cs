using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    private float attackRange = 1f;
    [SerializeField] private LayerMask enemyLayer;
    private bool canAttack = true;
    private PlayerMovement playerMovement;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (canAttack == false)
        {
            return;
        }

        Vector2 attackPosition = (Vector2)transform.position +
        playerMovement.lastMoveDirection * attackRange;

        Collider2D enemyCollider = Physics2D.OverlapCircle(
            attackPosition,
            attackRange,
            enemyLayer
            );
        if (enemyCollider != null)
        {
            EnemyHealth enemy = enemyCollider.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(1f);
            }
        }
        StartCoroutine(AttackCooldown());
    }

    private IEnumerator AttackCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(1.5f);
        canAttack = true;
    }

}
