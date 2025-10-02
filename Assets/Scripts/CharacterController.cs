using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public Rigidbody2D rigidbody2d;
    public Vector2 velocity;
  
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        print(rigidbody2d);
    }

    void Update()
    {
        velocity.x = Input.GetAxis("Horizontal");
        velocity.y = Input.GetAxis("Vertical");

        rigidbody2d.velocity = velocity.normalized;
    }
}
