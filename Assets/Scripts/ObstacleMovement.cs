using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public Transform leftPoint;
    public Transform rightPoint;
    public float speed = 3.0f;

    private bool movingRight = true;
    private Rigidbody2D rb;
    private Vector3 previousPosition;

    void Start()
    {
        // Get or add Rigidbody2D
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        // Configure for platform behavior
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.simulated = true;
        rb.useFullKinematicContacts = true;

        previousPosition = transform.position;
    }

    void FixedUpdate()
    {
        previousPosition = transform.position;

        // Calculate new position
        if (movingRight)
        {
            rb.MovePosition(Vector2.MoveTowards(rb.position, rightPoint.position, speed * Time.fixedDeltaTime));

            // Check if we reached right point
            if (Vector2.Distance(rb.position, rightPoint.position) < 0.05f)
            {
                movingRight = false;
            }
        }
        else
        {
            rb.MovePosition(Vector2.MoveTowards(rb.position, leftPoint.position, speed * Time.fixedDeltaTime));

            // Check if we reached left point
            if (Vector2.Distance(rb.position, leftPoint.position) < 0.05f)
            {
                movingRight = true;
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        // Check if the player is on top of the platform
        foreach (ContactPoint2D point in collision.contacts)
        {
            // If normal is pointing down, the player is above
            if (point.normal.y < -0.7f)
            {
                // Move the player with the platform
                Vector3 move = transform.position - previousPosition;
                collision.transform.position += move;
                break;
            }
        }
    }
}