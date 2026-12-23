using UnityEngine;

public class CharacterMovement : MonoBehaviour
{

    public float movementSpeed = 3f;
    private Rigidbody2D rb2D;
    private Vector2 movementDirection;

    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movementDirection = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
    }

    private void FixedUpdate()
    {
        rb2D.linearVelocity = movementDirection * movementSpeed;
    }
}
