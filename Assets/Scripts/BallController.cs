using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallController : MonoBehaviour
{
    //ignoreNextCollision is not true at the beginning
    private bool ignoreNextCollision;
    public Rigidbody rb;
    public float impulseForce = 5f;
    private Vector3 startpos;
    public int perfectPass = 0;
    public bool isSuperSpeedActive;
    
    void Awake()
    {
        startpos = transform.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        /*this if statement makes sure the ball does not jump twice,
        espentially when colliding with 2 objects*/
        if (ignoreNextCollision)
        {
            //if ignoreNextCollision is true then it won't run any code in that function.
            return;
        }

        if (isSuperSpeedActive)
        {
            if (!collision.transform.GetComponent<Goal>())
            {
                Destroy(collision.transform.parent.gameObject);
                Debug.Log("Destroying Platform");
            }
        } else //even if we hit a deathpart destroy that helix platform
        {
           //crete a dethpart object and assign it with the component death part of the object we collided with
           //Adding reset functionality via deathpart - initialized when deathpart is hit
           DeathPart deathPart = collision.transform.GetComponent<DeathPart>();
            if (deathPart)
            {
                deathPart.HitDeathPart();
            }  
        }

        

        //Debug.Log("Ball touched something");
        rb.velocity = Vector3.zero;
        rb.AddForce(Vector3.up * impulseForce, ForceMode.Impulse);

        ignoreNextCollision = true;
        Invoke("AllowCollision", .2f);

        perfectPass = 0;
        isSuperSpeedActive = false;
    }

    private void Update()
    {
        if (perfectPass >= 3 && !isSuperSpeedActive)
        {
            isSuperSpeedActive = true;
            rb.AddForce(Vector3.down * 10, ForceMode.Impulse);
        }
    }

    private void AllowCollision()
    {
        ignoreNextCollision = false;
    }
   
   public void ResetBall()
   {
        transform.position = startpos;
   }
}
