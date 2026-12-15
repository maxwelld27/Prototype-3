using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    private float isLowEnough;
    public bool gameOver;

    public float floatForce;
    private float gravityModifier = 1.5f;
    private Rigidbody playerRb;

    public ParticleSystem explosionParticle;
    public ParticleSystem fireworksParticle;

    private AudioSource playerAudio;
    public AudioClip moneySound;
    public AudioClip explodeSound;
     public AudioClip groundSound;
      public AudioClip ceilingSound;


    // Start is called before the first frame update
    void Start()
    {
        Physics.gravity *= gravityModifier;
        playerAudio = GetComponent<AudioSource>();

        playerRb = GetComponent<Rigidbody>();
        // Apply a small upward force at the start of the game
        playerRb.AddForce(Vector3.up * 5, ForceMode.Impulse);


    }

    // Update is called once per frame
    void Update()
    {
        // While space is pressed and player is low enough, float up
        if (Input.GetKeyDown(KeyCode.Space) && !gameOver)
        {
            playerRb.AddForce(Vector3.up * floatForce, ForceMode.Impulse);
        }

        if(transform.position.y < 0.5f)
        {
            // Set the X position less than -1 so the player doesn't go off the sides of the platforms
            transform.position = new Vector3(transform.position.x, -0.5f, transform.position.z);
            playerRb.AddForce(Vector3.up * 3, ForceMode.Impulse);
            
        }
        if (transform.position.y > 15f)
        {
            // Make the player's X position fixed but on the Z axis
            transform.position = new Vector3(transform.position.x, 15f, transform.position.z);
            playerRb.AddForce(Vector3.down * 5, ForceMode.Impulse);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        // if player collides with bomb, explode and set gameOver to true
        if (other.gameObject.CompareTag("Bomb"))
        {
            explosionParticle.Play();
            playerAudio.PlayOneShot(explodeSound, 1.0f);
            gameOver = true;
            Debug.Log("Game Over!");
            Destroy(other.gameObject);
        } 

        // if player collides with money, fireworks
        else if (other.gameObject.CompareTag("Money"))
        {
            fireworksParticle.Play();
            playerAudio.PlayOneShot(moneySound, 1.0f);
            Destroy(other.gameObject);

        }

        else if (other.gameObject.CompareTag("Ground"))
        {
           
            playerAudio.PlayOneShot(groundSound, 1.0f);
          

        }
        else if (other.gameObject.CompareTag("Ceiling"))
        {
           
            playerAudio.PlayOneShot(ceilingSound, 1.0f);
          

        }
         
        
        
            
        

    }

}
