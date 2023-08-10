using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour {
    private SpriteRenderer sprite;
    private Rigidbody rb;
    public LayerMask mask;
    public float jumpforce = 5f;
    public float jumpray = 0.55f;
    public GameObject bullet;
    public static int bulletnr = 10;
    public static int health = 100;
    public float invincibility;
    private Animator anim;
    public GameObject cameraa;
    private float off;
    public bool isupsideDown;
	// Use this for initialization
	void Start () {
        anim = transform.GetComponent<Animator>();
        health = 100;
        bulletnr = 10;
        rb = transform.GetComponent<Rigidbody>();
        sprite = transform.GetComponent<SpriteRenderer>();
	}
	
	// Update is called once per frame
	void Update () {
        if (isupsideDown)
        {
            rb.AddForce(transform.up * 30, ForceMode.Force);
            sprite.flipY = true;
            if (Input.GetKeyDown(KeyCode.S))
            {
                if (Physics.Raycast(transform.position, Vector3.up, jumpray, mask))
                {
                    rb.AddForce(-transform.up * jumpforce*1.5f, ForceMode.Impulse);
                }
            }
        }
        if (rb.velocity.y >= 0.1f&&!isupsideDown)
        {
            off -= 2 * Time.deltaTime;
            if (off < -5)
            {
                off = -5;
            }
            cameraa.GetComponent<CameraMovement>().offset.y = off;
        }
        else if(!isupsideDown)
        {
            off += 2 * Time.deltaTime;
            if (off > 2)
            {
                off = 2;
            }
            cameraa.GetComponent<CameraMovement>().offset.y = off;
        }
        if (isupsideDown)
        {
            off -= 2 * Time.deltaTime;
            if (off < -1)
            {
                off = -1;
            }
            cameraa.GetComponent<CameraMovement>().offset.y = off;
        }
        invincibility -= 1 * Time.deltaTime;
        float moveX = Input.GetAxis("Horizontal");
        anim.SetFloat("moveX", moveX);
        rb.velocity = new Vector3(moveX*6, rb.velocity.y, 0);
        checkifStopped();
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (Physics.Raycast(transform.position, Vector3.down, jumpray, mask))
            {
                rb.AddForce(transform.up * jumpforce, ForceMode.Impulse);
            }
        }
        if (Input.GetMouseButtonDown(0)&&bulletnr>0)
        {
            GameObject thisBullet = Instantiate(bullet, transform.position, Quaternion.identity);
            Vector3 target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            target.z = 0;
            thisBullet.transform.up = target - transform.position;
            bulletnr -= 1;
        }
        if (moveX > 0)
        {
            sprite.flipX = false;
        }
        else if (moveX < 0)
        {
            sprite.flipX = true;
        }
	}
    void checkifStopped()
    {
        Vector3 Direction = rb.velocity * Time.deltaTime;
        float distance = Direction.magnitude;
        Direction.Normalize();
        RaycastHit hit;
        if (rb.SweepTest(Direction, out hit,distance))
        {
            if (hit.collider.isTrigger == false&&hit.collider.tag!="nextLVL" && hit.collider.tag != "menu")
            {
                rb.velocity = new Vector3(0, rb.velocity.y, 0);
            }
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy"&&invincibility<=0)
        {
            health -= collision.gameObject.GetComponent<enemy>().attack;
            invincibility = 3;
            if (health <= 0)
            {
                Restart();
            }
        }
        if (collision.gameObject.tag == "Spike")
        {
            Restart();
        }
        if (collision.gameObject.tag == "EnemyBullet")
        {
            health -= 30;
            invincibility = 3;
            if (health <= 0)
            {
                Restart();
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "nextLVL")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        if (collision.gameObject.tag == "menu")
        {
            SceneManager.LoadScene(1);
        }
    }
    void Restart()
    {
        bulletnr = 10;
        health = 100;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Ladder")
        {
            if (Input.GetKey(KeyCode.W))
            {
                rb.velocity = new Vector3(rb.velocity.x, 2f, 0f);
            }
        }
        if (other.gameObject.tag == "heal")
        {
            transform.GetComponent<AudioSource>().Play();
            Destroy(other.gameObject);
            StartCoroutine(resupply(true));
        }
        if (other.gameObject.tag == "ammo")
        {
            transform.GetComponent<AudioSource>().Play();
            Destroy(other.gameObject);
            StartCoroutine(resupply(false));
        }
        if (other.gameObject.tag == "gravityUp")
        {
            isupsideDown = true;
        }
        else if (other.gameObject.tag == "gravityDown")
        {
            isupsideDown = false;
            sprite.flipY = false;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        //Take damage from scythe. This is just a test of the attack
        if (other.gameObject.tag == "Scythe")
        {
            Destroy(other.gameObject.GetComponent<BoxCollider>()); //Now it doesn't double hit the player
            health -= 50;
            if (health <= 0)
            {
                Restart();
            }
        }
    }

    public IEnumerator resupply(bool isHealth)
    {
        if (isHealth&&health<100)
        {
            health += 1;
            yield return new WaitForSeconds(0.01f);
            StartCoroutine(resupply(true));
        }
        else if (!isHealth && bulletnr < 10)
        {
            bulletnr += 1;
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(resupply(false));
        }
    }
}
