using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private Rigidbody2D rb;
    public float moveSpeed = 10f;

    public GameObject projectilePrefab;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
        private Vector2 movementInput;
    // Update is called once per frame
    void Update()
    {
        //Get horizontal and vertical input from the keyboard
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Debug.Log(moveX);
        Debug.Log(moveY);

        // Store the input in a Vector2
        movementInput = new Vector2 (moveX, moveY).normalized;

        if(Input.GetKeyDown(KeyCode.Space))
        {
            Launch();

        }
    }

        void Launch()
        {
           //Spawn in a bullet and set it equal to a projectileObject variable
           GameObject projectileObject = Instantiate(projectilePrefab, rb.position + Vector2.up * 0.5f, Quaternion.identity);
           //load the script from the spawn bullet
           Projectile projectile = projectileObject.GetComponent<Projectile>();
           //Call the Launch method from the projectile script
           projectile.Launch(Vector2.up, 500);  

        }

        void FixedUpdate()
        {
            // Set the Rigidbody2D's velocity directly
            rb.velocity = movementInput * moveSpeed;
        }
}  
   