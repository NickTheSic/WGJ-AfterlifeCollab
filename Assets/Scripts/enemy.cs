using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public enum enemyType { flying,following,shooting,hand} // a nice clean way of defining which enemy it is
    public enemyType type;
    private GameObject target;
    public float speed;
    public int health;
    public GameObject healthbar;
    public float maxhealth;
    public GameObject particles;
    public int attack;
    private float recharge;
    private float maxrecharge;
    public float rotateSpeed;
    public GameObject bullet;
    private float dir = 2;
    // Start is called before the first frame update
    void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (type == enemyType.flying)
        {
            FlyingEnemy(); //Made it a function to keep update clean
        }
        else if(type == enemyType.following)
        {
            FollowingEnemy();
        }
        else if (type == enemyType.shooting)
        {
            shootingEnemy();
        }
        else if (type == enemyType.hand)
        {
            handEnemy();
        }
    }
    void handEnemy()
    {
        Rigidbody rb = transform.GetComponent<Rigidbody>();
        rb.velocity = new Vector3(0, dir, 0);
    }
    void shootingEnemy()
    {
        transform.eulerAngles += new Vector3(0, 0, rotateSpeed * Time.deltaTime);
        recharge -= 1 * Time.deltaTime;
        if (recharge <= 0)
        {
            for(int x = 0; x < transform.childCount; x++)
            {
                GameObject disBullet = Instantiate(bullet, transform.GetChild(x).transform.position, transform.GetChild(0).rotation);
                disBullet.transform.up = transform.GetChild(x).up;
            }
            recharge = 1.8f;
        }
    }
    void FlyingEnemy()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed*Time.deltaTime*70);
    }
    void FollowingEnemy()
    {
        Rigidbody rb = transform.GetComponent<Rigidbody>();
        if (target.transform.position.x > transform.position.x)
        {
            rb.velocity = new Vector3(speed, rb.velocity.y, 0);
        }
        else
        {
            rb.velocity = new Vector3(-speed, rb.velocity.y, 0);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            Destroy(collision.gameObject);
            health -= 1;
            healthbar.transform.localScale = new Vector3(2 / maxhealth * health, 0.30f, 1);
            GameObject thisParticles = Instantiate(particles, transform.position, Quaternion.identity);
            Destroy(thisParticles, 3);
            if (health <= 0)
            {
                Destroy(transform.gameObject);
            }
        }
        if (collision.gameObject.tag == "rotate")
        {
            dir = -dir;
        }
    }
}
