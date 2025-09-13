using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{

    public float speed;

    Rigidbody rb;

    public FixedJoystick joystick;

    float xInput, yInput;
    int score = 0;
    public int winScore;
    public GameObject winText;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        if(transform.position.y < -5f)
        {
            SceneManager.LoadScene("Game");//every time the ball drops under the ground restart the game
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Coin")  //the coin must have a tag  calles Coin
        {
            other.gameObject.SetActive(false); //deactivating the coin that was touched
            score++;
            if(score >= winScore)
            {
                winText.SetActive(true);// show the win text
            }
        }

    }
    /*private void FixedUpdate()
    {
        //xInput = Input.GetAxis("Horizontal"); //used with the key baord
        //yInput = Input.GetAxis("Vertical");

        xInput = joystick.Horizontal; //using the joystick
        yInput = joystick.Vertical;

        rb.AddForce(xInput * speed, 0, yInput * speed);  //moving the ball
    }
    */
    private void FixedUpdate()
    {
        // Get joystick input
        xInput = joystick.Horizontal;
        yInput = joystick.Vertical;

        // Get camera forward and right (flattened on XZ plane)
        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0; // ignore vertical tilt
        camForward.Normalize();

        Vector3 camRight = Camera.main.transform.right;
        camRight.y = 0;
        camRight.Normalize();

        // Combine input with camera direction
        Vector3 move = (camForward * yInput + camRight * xInput) * speed;

        // Apply force to ball
        rb.AddForce(move);
    }
}
