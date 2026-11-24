using UnityEngine;

public class DummyPlayer : MonoBehaviour
{
    public Rigidbody2D rigidBody;
    public float moveSpeed = 5f;

    private void Awake()
    {
        if (rigidBody == null)
            rigidBody = GetComponent<Rigidbody2D>();

        if (GetComponent<PlayerHealth>() == null)
            gameObject.AddComponent<PlayerHealth>();
    }

    private void FixedUpdate()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector2 direction = new Vector2(horizontalInput, verticalInput).normalized;
        rigidBody.linearVelocity = direction * moveSpeed;
    }
}
