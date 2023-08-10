using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Warning : MonoBehaviour
{

    SpriteRenderer SprRend;

    public GameObject raisedSword;
    private object RaisedSword;
    private float timer;

    Vector3 spawnLoc;

    // Start is called before the first frame update
    void Start()
    {
        SprRend = this.GetComponent<SpriteRenderer>();
        timer = 2;
        spawnLoc = this.transform.position;
        spawnLoc.y = -Camera.main.orthographicSize;
        StartCoroutine("Flicker");
    }

    private void Update()
    {
        timer -= 1 * Time.deltaTime;

        if (timer < 0)
        {
            RaisedSword = Instantiate(raisedSword, spawnLoc, Quaternion.identity);

            Destroy(this.gameObject);
        }
    }

    private IEnumerator Flicker()
    {
        yield return new WaitForSeconds(0.4f);

        SprRend.color = new Color(this.SprRend.color.r, this.SprRend.color.g, this.SprRend.color.b, 0.0f);

        yield return new WaitForSeconds(0.4f);

        SprRend.color = new Color(this.SprRend.color.r, this.SprRend.color.g, this.SprRend.color.b, 1.0f);

        StartCoroutine("Flicker");

    }

}
