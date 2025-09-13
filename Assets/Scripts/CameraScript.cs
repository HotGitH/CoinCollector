using UnityEngine;

public class CameraScript : MonoBehaviour
{
    /*public Transform target;// Assign the ball's transform in the Inspector
  
    
        void FixedUpdate()
    {
        transform.LookAt(target); //follow the ball
    }
    */
    public Transform ball;        // The ball to follow
    public float distance = 5f;   // Distance behind the ball
    public float height = 2f;     // Height above the ball
    public float smoothSpeed = 5f;

    private Rigidbody ballRb;

    void Start()
    {
        if (ball != null)
            ballRb = ball.GetComponent<Rigidbody>();
    }

    void LateUpdate()
    {
        if (ball == null || ballRb == null) return;

        // Get the direction of the ball�s velocity
        Vector3 moveDirection = ballRb.linearVelocity;

        // If not moving, keep last forward
        if (moveDirection.magnitude > 0.1f)
        {
            // Normalize to get direction
            moveDirection.Normalize();

            // Desired position = behind the ball
            Vector3 desiredPosition = ball.position - moveDirection * distance + Vector3.up * height;

            // Smoothly move camera
            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            // Look at the ball
            transform.LookAt(ball.position + Vector3.up * 1f);
        }
    }
}
