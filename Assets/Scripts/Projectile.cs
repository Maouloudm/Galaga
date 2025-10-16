using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody2D ProjectileRb;
    

    void Awake()
    {

        ProjectileRb = GetComponent<Rigidbody2D>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Destroy bullet if it passes outside the screen
        if(transform.position.magnitude > 1000.0f)

        {
            Destroy(gameObject);
        }
    }

        public void Launch(Vector2 direction, float force)
        {

            //use the bullets rigid boddy to add force to the bullet
            ProjectileRb.AddForce(direction * force);
        }



        void OnCollisionEnter2D(Collision2D other)
        {

            //Destroy WHat the bullet collides with
            Destroy(other.gameObject);

            //Destroy the bullet its self
            Destroy(gameObject);

        }
}
