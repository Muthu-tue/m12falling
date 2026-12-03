using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    float horizontalInput;
    float movespeed = 10f;
    Rigidbody2D rb;
    bool isDead;
    public event Action PlayerDied;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput=Input.GetAxis("Horizontal");

    }
    private void FixedUpdate()
    {
        rb.linearVelocity=new Vector2(horizontalInput*movespeed,rb.linearVelocity.y);
        {
            
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!isDead && collision.gameObject.CompareTag("Object"))
        {
            // The player stays on screen (with the ball stuck to them) instead of
            // being destroyed; GameController freezes the game.
            isDead = true;
            PlayerDied?.Invoke();
        }
    }
}
