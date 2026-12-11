using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private AudioSource playerAudio;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public ParticleSystem dirtParticle;
    public ParticleSystem explosionParticle;
    private Animator playerAnim;
    public bool gameOver = false;
    
    // If the player is on the ground then they can jump 
    public bool isOnGround = true;
    public float jumpForce;
    // declare a variable to control gravity in the scene
    public float gravityModifier;
    private Rigidbody playerRb;
    // Start is called before the first frame update
    void Start()
    {
        // Make space for my Rigidbody component to initialize it.
        playerRb = GetComponent<Rigidbody>();
        Physics.gravity *= gravityModifier;
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Check if the player presses the spacebar to make them jump and check if they are on the ground. And check if it isn't gameOver to allow them to jump while on the ground
        if (Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver)
        {
            
            // Add force to make the player jump up
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            // Trigger the jump animation when the player jumps
            playerAnim.SetTrigger("Jump_trig");
            dirtParticle.Stop();
            // Play the jumpSound once when the player jumps
            playerAudio.PlayOneShot(jumpSound, 1.0f);
        }
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        // If the player collides with the ground then make isOnGround true.
        if ( collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            // Make this particle effect play if the player is on the ground
            dirtParticle.Play();
        }
        //If the player collides with an obstacle then make game over true and display gameover in the console.
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            gameOver = true;
            Debug.Log("Game Over!");
            // if the player collides with an obstacle play the death animation
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
            // Play the explosion Particle when the player collides with an obstacle
            explosionParticle.Play();
            // Stop playing this particle when the player collides with a obstacle.
            dirtParticle.Stop();
            // Play the crash sound once when the player collides with the obstacle
             playerAudio.PlayOneShot(crashSound, 1.0f);

        }
    }
}
