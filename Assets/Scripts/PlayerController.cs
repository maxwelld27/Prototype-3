using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool isOnGround = true;
    public float jumpForce;
    public float gravityModifier;
    private Rigidbody playerRb;
    // Start is called before the first frame update
    void Start()
    {
        // Make space for my Rigidbody component to initialize it.
        playerRb = GetComponent<Rigidbody>();
        Physics.gravity *= gravityModifier;
    }

    // Update is called once per frame
    void Update()
    {
        // Make the player jump if I press the spacebar
        if (Input.GetKeyDown(KeyCode.Space) && isOnGround)
        {
            // Add force to make the player jump up
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
        }
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        isOnGround = true;
    }
}
