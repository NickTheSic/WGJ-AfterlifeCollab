using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class music : MonoBehaviour
{
    public AudioClip[] audios;
    private AudioSource source;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(transform.gameObject);
        source = transform.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(source.clip != audios[SceneManager.GetActiveScene().buildIndex]) //I know it's terribly optimazed and we shouldn't do that,but It's a jam game so we don't have to worry about making code that efficient
        {
            source.clip = audios[SceneManager.GetActiveScene().buildIndex];
            source.Play();
        }
    }
}
