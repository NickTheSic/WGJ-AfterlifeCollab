using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class splashScreen : MonoBehaviour
{
    public Image img;
    public bool change;
    public float alpha;
    public bool isSplash;
    public bool changetwo;
    // Start is called before the first frame update
    void Start()
    {
        if (isSplash)
        {
            StartCoroutine(splash());
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (change)
        {
            if (alpha <= 244)
            {
                alpha += 300 * Time.deltaTime;
            }
            img.color = new Color32(0, 0, 0, (byte)alpha);
        }
        if (changetwo)
        {
            if (alpha >= 1)
            {
                alpha -= 300 * Time.deltaTime;
            }
            else if(img!=null)
            {
                Destroy(img.transform.gameObject);
            }
            if (img != null)
            {
                img.color = new Color32(0, 0, 0, (byte)alpha);
            }
        }
    }
    public  IEnumerator splash()
    {
        yield return new WaitForSeconds(1f);
        transform.GetComponent<AudioSource>().enabled = false;
        yield return new WaitForSeconds(1f);
        change = true;
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(1);
    }
}
