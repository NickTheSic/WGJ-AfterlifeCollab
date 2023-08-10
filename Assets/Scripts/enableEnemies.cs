using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enableEnemies : MonoBehaviour
{
    public GameObject enemies;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            enemies.SetActive(true);
            Destroy(transform.gameObject);
        }
    }
}
