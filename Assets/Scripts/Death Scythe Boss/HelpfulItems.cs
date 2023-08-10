using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelpfulItems : MonoBehaviour
{

    //Didn't use this actually
    public GameObject ammoCrate, healthBox, player;

    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if (Movement.bulletnr < 2)
        {
            GameObject resupplyCrate = Instantiate(ammoCrate, player.transform.position, Quaternion.identity) as GameObject;
        }

        if (Movement.health <= 10)
        {
            GameObject resupplyCrate = Instantiate(healthBox, new Vector3(0, 1, 0), Quaternion.identity) as GameObject;
        }

    }
}
