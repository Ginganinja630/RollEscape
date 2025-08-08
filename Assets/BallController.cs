using UnityEngine;

public class BallController : MonoBehaviour
{
    public float acceleration = 2f;
    public float jumpForce = 4f;

    private Rigidbody rb;
    private Transform cam;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main.transform;
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = cam.forward;
        Vector3 right = cam.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = (forward * v + right * h).normalized;

        Vector3 desiredVelocity = moveDir * acceleration;
        Vector3 velocityChange = desiredVelocity - rb.linearVelocity;
        velocityChange.y = 0f; 

        rb.AddForce(velocityChange, ForceMode.VelocityChange);

        // Handle jump
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    // Ground detection
    void OnCollisionEnter(Collision collision)
    {
        
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}