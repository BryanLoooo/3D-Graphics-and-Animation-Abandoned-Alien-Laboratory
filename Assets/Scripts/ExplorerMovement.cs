// Import libraries and modules
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ExplorerMovement class
public class ExplorerMovement : MonoBehaviour
{
    // Variable declaration and initialization
    [SerializeField]
    private float movementSpeed = 5f;

    [SerializeField]
    private float rotateSpeed = 200f;

    [SerializeField]
    private float jumpForce = 5f;

    private Rigidbody rb;
    private bool explorerIsOnTheGround = true;

    // Start function is called once when the code is run
    void Start()
    {
        // Set the rb variable to the Rigidbody
        rb = GetComponent<Rigidbody>();

        // Verify whether the Rigidbody is not set
        if (rb == null)
        {
            Debug.LogError("Rigidbody component is has not been set, please select a Rigidbody.");
        }
    }

    // Update function
    void Update()
    {
        // set movement and turn variables based on the user input when the scene is running
        float movement = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");

        // Movement and rotation
        transform.Translate(Vector3.forward * movement * movementSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * turn * rotateSpeed * Time.deltaTime);

        // Jump action is triggered when the space bar is pressed
        if (Input.GetButtonDown("Jump") && explorerIsOnTheGround)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            // Prevents the Rigidbody from jumping in mid air
            explorerIsOnTheGround = false;
            Debug.Log("Jump action has been called");
        }

        // Reset the Rigidbody to its original state
        // In the case that the Rigidbody has fallen down due to physics forces such as gravity
        // User will required to press "R" to reset the Rigidbody
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("Object has been reset and is standing up");
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
        }
    }

    // OnCollisionEnter function
    // Verifies if the Rigidbody has come into contact with the ground to prevent jumping in mid air
    private void OnCollisionEnter(Collision collision)
    {
        // Set the tag of the target object to "Ground" for collision detection
        if (collision.collider.CompareTag("Ground"))
        {
            Debug.Log("Landed on the ground");
            explorerIsOnTheGround = true;
        }
    }

    // OnCollisionStay function
    // Verifies that the Rigidbody is on the target object that has the "Ground" tag
    private void OnCollisionStay(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            Debug.Log("Object is on the ground");
            explorerIsOnTheGround = true;
        }
    }

    // OnCollisionExit function
    // Verifies that the Rigidbody is no longer in contact with the target object with the "Ground" tag
    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            Debug.Log("Object is currently not on the ground and is jumping");
            explorerIsOnTheGround = false;
        }
    }
}
