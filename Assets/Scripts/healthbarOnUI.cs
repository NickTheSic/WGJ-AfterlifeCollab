using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class healthbarOnUI : MonoBehaviour
{
    public Text healthtext;
    void Update()
    {
        transform.localScale = new Vector3((float)Movement.health / 50f, 2, 2);
        healthtext.text = "" + Movement.health;
    }
}
