using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathEnemyController : MonoBehaviour
{

    private GameObject player;

    private float xPlayerDistance;

    private float xPos, yPos, zPos;

    private float throwAttackTimer, swordRaiseTimer; //Timer that counts towards the limit
    private float throwLimit, raiseLimit; //When the attacks actually attck;
    public GameObject ScytheThrowable, Warning;

    private float moveSpeed, hover;
    public float speedVariable;

    public float health;
    public GameObject healthbar;
    public float maxhealth;
    public GameObject particles;
    public GameObject nextLevel;
    // Start is called before the first frame update
    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");

        xPlayerDistance = 6;
        //speedVariable = 6;
        moveSpeed = speedVariable;
        hover = 4;
        zPos = 0;
        yPos = player.transform.position.y + hover;
        xPos = player.transform.position.x;

        throwLimit = 3.0f;
        raiseLimit = 7.0f;


    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position = new Vector3(xPos, yPos, zPos);
        //yPos = player.transform.position.y + hover; // Didn't work as expected

       // HoverDistance(); //Didn't work as planned
        Movement();

        throwAttackTimer += 1 * Time.deltaTime;
        swordRaiseTimer += 1 * Time.deltaTime;

        if (throwAttackTimer >= throwLimit)
        {
            ThrowScythe();
            throwAttackTimer = 0;
        }
        if (swordRaiseTimer >= raiseLimit)
        {
            RaiseSword();
            swordRaiseTimer = 0;
        }

    }

    void Movement()
    {
        
        xPos += moveSpeed * Time.deltaTime;

        if (xPos >= player.transform.position.x + xPlayerDistance)
        {
            this.transform.localScale = new Vector3(1.70f, 2.04f, 1);
            xPos = player.transform.position.x + xPlayerDistance;
            moveSpeed = -speedVariable;
        }

        if (xPos <= player.transform.position.x - xPlayerDistance)
        {
            this.transform.localScale = new Vector3(-1.70f, 2.04f, 1);
            xPos = player.transform.position.x - xPlayerDistance;
            moveSpeed = speedVariable;
        }

        /*  So the enemy doesn't move off screen, might not be needed
        if (xPos <= -Camera.main.orthographicSize - 2)
        {
            xPos = -Camera.main.orthographicSize - 2;
            moveSpeed = speedVariable;
        }

        if (xPos >= Camera.main.orthographicSize + 2)
        {
            xPos = Camera.main.orthographicSize + 2;
            moveSpeed = -speedVariable;
        }
        */
    }

    void ThrowScythe()
    {
        GameObject scythe = Instantiate(ScytheThrowable, this.transform.position, Quaternion.identity);
    }

    void RaiseSword()
    {
        float random = Random.Range(player.transform.position.x - xPlayerDistance, player.transform.position.x + xPlayerDistance);

        GameObject warning = Instantiate(Warning, new Vector3(random, 0.25f, 0), Quaternion.identity);
    }

    void HoverDistance()
    {

        //hover *= 3 * Time.deltaTime;

        if (yPos < player.transform.position.y + 5 || yPos > player.transform.position.y + 8)
            hover *= -1;

    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Bullet")
        {
            Destroy(other.gameObject);

            health -= 1;
            healthbar.transform.localScale = new Vector3(2 / maxhealth * health, 0.08f, 1);
            GameObject thisParticles = Instantiate(particles, transform.position, Quaternion.identity);
            Destroy(thisParticles, 3);
            if (health <= 0)
            {
                nextLevel.SetActive(true);
                Destroy(transform.gameObject);
            }
        }
    }

}
