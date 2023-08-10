using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody rb;
    public float speed;

    private float destroyTimer;

    void Awake()
    {
        rb = transform.GetComponent<Rigidbody>();

        destroyTimer = 0;
    }

    void Update()
    {
        rb.velocity = transform.up * speed;


        //This will destroy the objct after 5ish seconds
        //It will keep the scene clean
        destroyTimer += 1 * Time.deltaTime;
        if (destroyTimer > 5.0f)
        {
            Destroy(this.gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Enemy" && collision.gameObject.tag != "Player")
        {
            Destroy(transform.gameObject);
        }
    }
}
