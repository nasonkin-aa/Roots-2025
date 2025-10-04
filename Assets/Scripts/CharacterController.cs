using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public Rigidbody2D rigidbody2d;
    public Vector2 velocity;
    public float currentInput;
    public bool isGrounded;
    public LayerMask groundLayer;
  
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        print(rigidbody2d);
    }

    void Update()
    {
        velocity.x = Input.GetAxisRaw("Horizontal");
        //velocity.y = Input.GetAxis("Vertical");
        
        if (velocity.x != 0)
        {
            currentInput = Mathf.MoveTowards(currentInput, velocity.x, Time.deltaTime * 3f);
        }
        else
        {
            currentInput = 0;
        }
        
        print(currentInput);
        rigidbody2d.velocity = new Vector2(currentInput, rigidbody2d.velocity.y);
        
        /*isGrounded = Physics2D.Raycast(transform.position, Vector2.down, 1, groundLayer);
        
        Debug.DrawRay(transform.position, Vector2.down , isGrounded ? Color.green : Color.red);
        print(isGrounded);*/
        
        isGrounded = Physics2D.OverlapCircle(new Vector2(transform.position.x,transform.position.y - 0.5f), 0.5f, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rigidbody2d.AddForce(new Vector2(0f, rigidbody2d.velocity.y + 5), ForceMode2D.Impulse);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(new Vector2(transform.position.x,transform.position.y - 0.5f), 0.5f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        print(collision.transform.name);
    }
}
