using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIbullets : MonoBehaviour
{
    public int minimum;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Movement.bulletnr >= minimum)
        {
            transform.GetComponent<Image>().color = new Color32(144, 241, 161, 255);
        }
        else
        {
            transform.GetComponent<Image>().color = new Color32(255, 95, 101, 255);
        }
    }
}
