using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mainMenuText : MonoBehaviour
{
    int direction;
    float rot;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (direction == 0)
        {
            rot +=3 * Time.deltaTime;
            if (rot >= 8)
            {
                direction = 1;
            }
        }
        if (direction == 1)
        {
            rot -= 3 * Time.deltaTime;
            if (rot <= -8)
            {
                direction = 0;
            }
        }
        transform.eulerAngles = new Vector3(0, 0, rot);
    }
}
