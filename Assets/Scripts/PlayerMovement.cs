using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed;
    [SerializeField] private float jump;
    private bool canJump = true;
    private float horizontal;

    private void Update()
    {
        Movement();
    }
    private void Movement()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        rb.linearVelocityX = horizontal * speed;
        if (Input.GetButtonDown("Jump")&&canJump)
        {
            rb.linearVelocityY = jump;
            canJump = false;
        }
        if (Input.GetButtonUp("Jump") && rb.linearVelocityY > 0)
        {
            rb.linearVelocityY*=0.5f;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        canJump = true;
    }
}
