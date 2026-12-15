//Script to control the movement of an enemy character in a 2D game. The enemy can patrol between four points and chase the player when they are detected.  
using UnityEngine;

public class EnemyMovement4points : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float moveSpeed;
    public int patrolDestination;
    public Transform playerTransform;
    public bool isChasing;
    Rigidbody2D rb;
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (playerTransform == null)
            return;

        if (isChasing)
        {
            if (transform.position.x > playerTransform.position.x)
            {
                transform.position += Vector3.left * moveSpeed * Time.deltaTime;
            }

            if (transform.position.x < playerTransform.position.x)
            {
                transform.position += Vector3.right * moveSpeed * Time.deltaTime;
            }

            if (transform.position.y < playerTransform.position.y)
            {
                transform.position += Vector3.up * moveSpeed * Time.deltaTime;
            }

            if (transform.position.y > playerTransform.position.y)
            {
                transform.position += Vector3.down * moveSpeed * Time.deltaTime;
            }
        }
        else
        {
            Vector2 newPos = Vector2.MoveTowards(rb.position, patrolPoints[patrolDestination].position, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);

            if (patrolDestination == 0)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    patrolPoints[0].position,
                    moveSpeed * Time.deltaTime
                );

               

                if (Vector2.Distance(transform.position, patrolPoints[0].position) < 2f)
                {
                    patrolDestination = 1;
                }
            }

            if (patrolDestination == 1)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    patrolPoints[1].position,
                    moveSpeed * Time.deltaTime
                );

        

                if (Vector2.Distance(transform.position, patrolPoints[1].position) < 2f)
                {
                    patrolDestination = 2;
                }
            }

            if (patrolDestination == 2)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    patrolPoints[2].position,
                    moveSpeed * Time.deltaTime
                );

          

                if (Vector2.Distance(transform.position, patrolPoints[2].position) < 2f)
                {
                    patrolDestination = 3;
                }
            }

            if (patrolDestination == 3)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    patrolPoints[3].position,
                    moveSpeed * Time.deltaTime
                );


                if (Vector2.Distance(transform.position, patrolPoints[3].position) < 2f)
                {
                    patrolDestination = 0;
                }
            }
        }
    }
}
