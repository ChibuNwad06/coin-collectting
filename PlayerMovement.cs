using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private float moveSpeed = 5f;
    private Vector2 movement;
    private Rigidbody2D rb;
    public Vector2 lastMoveDirection = Vector2.down;
    Animator anim;
    string lastDir = "Down";
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }
    void UpdateAnimation(Vector2 move)
    {
        if (move.sqrMagnitude > 0.01f)
        {
            lastDir = Mathf.Abs(move.x) > Mathf.Abs(move.y)
                ? (move.x > 0 ? "Right" : "Left")
                : (move.y > 0 ? "Up" : "Down");
            anim.Play("Walk" + lastDir);
        }
        else
        {
            anim.Play("Walk" + lastDir, 0, 0f);
            anim.speed = 0;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = Vector2.ClampMagnitude(context.ReadValue<Vector2>(), 1f);

        if (movement != Vector2.zero)
        {
            lastMoveDirection = movement.normalized;
        }
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = movement * moveSpeed;
       
    }
}
