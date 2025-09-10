using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Import the TMPro library

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float movementX;
    private float movementY;
    public float speed = 10f;

    private int count; // Declare count variable
    public TextMeshProUGUI countText; // Declare text variable
    public GameObject winTextObject; // Declare win text object variable

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText(); // Call SetCountText in Start
        winTextObject.SetActive(false); // Hide win text at start
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText(); // Update the count UI
        }
    }

    // Create SetCountText() function
    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        // Show win text if all pickups are collected
        if (count >= 7)
        {
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!";

            // Destroy the enemy when the player wins
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    // Add lose condition on collision with enemy
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Destroy the player
            Destroy(gameObject); 
            
            // Display "You Lose!"
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }
    }
}







