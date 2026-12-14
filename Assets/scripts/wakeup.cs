using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wakeup : MonoBehaviour
{
    public float grav = -9.81f;
    private Rigidbody2D rb;
    public int moveattempts;
    public cameracontroller came;
    public Camera cam;
    public GameObject realplayer;
    public GameObject spaceicon;
    public AudioSource hitplayer;
    public AudioClip[] playersounds;
    public ChangeMaterialColor matcontroller;
    public GameObject circlething;
    private float direction;
    private float alphachange;
    private bool started;
    public int defaultchar;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        realplayer.SetActive(false);
        circlething.SetActive(true);
        matcontroller.SetMaterialColor(defaultchar);
        //playsound(1);
        rb.simulated = false;
        StartCoroutine(opening(20));
        Physics2D.gravity = new Vector3(0, grav, 0f);
        //cam.backgroundColor = new Color32(189, 189, 189, 255);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && rb.velocity.x == 0 && started == true)
        {
            spaceicon.GetComponent<SpriteRenderer>().color = new Color(255,255,255,0);
            realplayer.transform.position = gameObject.transform.position;
            came.target = realplayer;
            realplayer.SetActive(true);
            gameObject.SetActive(false);
        }
    }
    IEnumerator spacething(float targetalpha)
    {
        alphachange = 0;
        yield return new WaitForSeconds(5);
        print("show");
        while(alphachange < 255)
        {
            alphachange = Mathf.Lerp(alphachange, targetalpha, 0.1f);
            spaceicon.GetComponent<SpriteRenderer>().color = new Color(255,255,255,alphachange);
            yield return new WaitForSeconds(0.05f);
        }
    }
    IEnumerator opening(float rotatedir)
    {
        yield return new WaitForSeconds(1);
        while(14.311f > direction)
        {
            direction = Mathf.Lerp(direction, rotatedir, 0.3f);
            circlething.transform.localScale = new Vector3(direction,direction,1);
            yield return new WaitForSeconds(0.03f);
        }
        circlething.SetActive(false);
        rb.simulated = true;
        started = true;
        StartCoroutine(spacething(255));
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        playsound(0);
    }
    public void playsound(int snd)
    {
        hitplayer.clip = playersounds[snd];
        hitplayer.Play();
    }
}
