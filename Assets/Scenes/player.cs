using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class player : MonoBehaviour
{
    public float speed = 6;
    public float turnSpeed = 4;

    public GameObject prefabMusic;

    // Start is called before the first frame update
    void Start()
    {
        var music = GameObject.Find("BGMusic");
        if(music == null)
        {
            var m = Instantiate(prefabMusic, null);
            m.name = "BGMusic";
            DontDestroyOnLoad(m);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(0);
            Time.timeScale = 1;
            return;
        }

        float x = Input.GetAxis("Horizontal");
        transform.Translate(x * turnSpeed * Time.deltaTime, 0, speed * Time.deltaTime);

        if(transform.position.x < -4 || transform.position.x > 4)
        {
            transform.Translate(0, -1 * Time.deltaTime, 0);
        }

    if(transform.position.y < -20)
        {
            Time.timeScale = 0;
        }
    }
}