using UnityEngine;

public class CameraFollowBehindPlayer : MonoBehaviour
{
    public Transform target;                // The ball
    public Vector3 offset = new Vector3(0f, 0f, 0f);
    public float followSpeed = 5f;
    public float rotationSpeed = 3f;

    private Rigidbody targetRb;

    void Start()
    {
        if (target != null)
        {
            targetRb = target.GetComponent<Rigidbody>();
        }
    }

    void LateUpdate()
    {
        if (target == null || targetRb == null)
            return;

        // Get the ball's velocity direction 
        Vector3 moveDir = new Vector3(targetRb.linearVelocity.x, 0f, targetRb.linearVelocity.z);

        
        if (moveDir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Move camera to target position with current rotation
        Vector3 desiredPosition = target.position - transform.forward * offset.z + Vector3.up * offset.y;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
    }
}