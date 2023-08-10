using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaisedSword : MonoBehaviour
{

    float yHeight, yPos, speed, timer;

    // Start is called before the first frame update
    void Awake()
    {
        yHeight = this.transform.position.y + (2.07f * 2);
        yPos = this.transform.position.y;
        speed = 12;

    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position = new Vector3(this.transform.position.x, yPos, 0);

        if (yPos < yHeight)
        {
            yPos += speed * Time.deltaTime;
        }

        if (yPos >= yHeight)
        {
            timer += 1 * Time.deltaTime;
        }
        if (timer >= 1.0f)
            Destroy(this.gameObject);

    }
}
