using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowableScythe : MonoBehaviour
{
    Vector3 playerPos;

    float speed = 0.1f;
    
    // Start is called before the first frame update
    void Start()
    {

        playerPos = GameObject.FindGameObjectWithTag("Player").transform.position;

        playerPos.x *= 2;
        playerPos.y *= 2; //This gets the position of the player and then makes the scythe move offscreen before being deleted
    }

    // Update is called once per frame
    void Update()
    {

        transform.Rotate(0, 0, 10);

        this.transform.position = Vector3.MoveTowards(transform.position, playerPos, speed);

        if (this.transform.position == playerPos)
        {
            Destroy(this.gameObject);
        }
    }
}
