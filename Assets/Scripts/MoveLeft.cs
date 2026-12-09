using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    private float leftBound = -15;
    private PlayerController playerControllerScript;
    private float speed = 30;
    // Start is called before the first frame update
    void Start()
    {
        playerControllerScript = 
        // Find the player and get the PlayerController component
        GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {   // if gameOver in the player controller script is false make the game keep moving
        if(playerControllerScript.gameOver == false)
        {
              //Make obstacles move left based on real time and the speed variable
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }
      
       
        // If the horizontal position of the obstacles is less than the left bound then destroy the Obstacle GameObject
        if(transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }

    }
}
