using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playermovement : MonoBehaviour
{
    private Rigidbody2D playRB;
    public Camera cam;
    private float direction;
    private float expectedscale;
    private float spindirection;
    public Sprite legless;
    private bool canceledleft;
    private bool canceledright;
    public float speed;
    public float acceleration;
    public float deceleration;
    private float Move;
    public bool isJumping;
    private Animator walk;
    private Sprite center;
    private Sprite defaultsprite;
    private bool turning;
    public GameObject particles;
    public GameObject visual;
    public GameObject[] playertypes;
    public AudioClip[] playersounds;
    public AudioSource stepplayer;
    public AudioSource stepplayer2;
    public GameObject explosion;
    private bool spinfinished;
    public int character;
    private Quaternion rotation;
    public ChangeMaterialColor matcontroller;
    public GameObject circlething;
    public bool dashing;
    private bool dashused;
    public GameObject start;
    private bool started;
    public GameObject camobj;
    private float directionx;
    private float directiony;
    private bool dashready;
    public bool grappling;
    public Sprite grabbing;
    public GameObject line;
    public GameObject lineend;
    public GameObject linereset;
    public Rigidbody2D linerb;
    public aimhook aim;
    public Vector3 aimdir;
    public float fuel;
    void Start()
    {
        playRB = GetComponent<Rigidbody2D>();
        walk = visual.GetComponent<Animator>();
        defaultsprite = visual.GetComponent<SpriteRenderer>().sprite;
        direction = 1;
        StartCoroutine(walksnd());
        changechar(character);
        line.SetActive(false);
        matcontroller.SetMaterialColor(character);
        //cam.backgroundColor = new Color32(189, 189, 189, 255);
    }
    IEnumerator respawn()
    {
        yield return new WaitForSeconds(2);
        circlething.SetActive(true);
        circlething.transform.position = gameObject.transform.position;
        while(0.9 > direction)
        {
            direction = Mathf.Lerp(direction, 1, 0.3f);
            circlething.transform.localScale = new Vector3(direction,direction,1);
            yield return new WaitForSeconds(0.03f);
        }
        playRB.simulated = false;
        transform.position = start.transform.position;
        circlething.transform.position = start.transform.position;
        camobj.transform.position = start.transform.position;
        direction = 1;
        yield return new WaitForSeconds(2);
        while(14.311f < direction)
        {
            direction = Mathf.Lerp(direction, 20, 0.3f);
            circlething.transform.localScale = new Vector3(direction,direction,1);
            yield return new WaitForSeconds(0.03f);
        }
        circlething.SetActive(false);
        playRB.simulated = true;
        started = true;
        direction = 1;
    }
    public void reload()
    {
        StartCoroutine(respawn());
    }
    public void changechar(int type)
    {
        matcontroller.SetMaterialColor(type);
        playertypes[0].SetActive(false);
        playertypes[1].SetActive(false);
        playertypes[2].SetActive(false);
        playertypes[3].SetActive(false);
        playertypes[type].SetActive(true);
        visual = playertypes[type];
        defaultsprite = visual.GetComponent<SpriteRenderer>().sprite;
        walk = visual.GetComponent<Animator>();
        character = type;
    }
    public void Death()
    {
        explosion.SetActive(true);
        visual.SetActive(false);
        playRB.simulated = false;
    }

    public void playsound(int snd)
    {
        if (snd > 9)
        {
            stepplayer2.clip = playersounds[snd];
            stepplayer2.Play();
        }
        else
        {
            stepplayer.clip = playersounds[snd];
            stepplayer.Play();
        }

    }
    IEnumerator dash2()
    {
        Vector3 mp = Input.mousePosition;
        rotation = Quaternion.LookRotation(cam.ScreenToWorldPoint(new Vector3(mp.x, mp.y, 2.207622f)) - visual.transform.position, transform.TransformDirection(Vector3.up));
        dashing = true;
        gameObject.transform.rotation = new Quaternion( 0 , 0 , rotation.z , rotation.w );
        playRB.AddForce(transform.right * 5000);
        yield return new WaitForSeconds(0.05f);
        gameObject.transform.rotation = new Quaternion( 0 , 0 , 0 , 0);
        StartCoroutine(interpolatespin(720));
        yield return new WaitForSeconds(0.1f);
        dashing = false;
        
    }

    IEnumerator dash(float forcex,float forcey)
    {
        if (dashused == false)
        {
            yield return new WaitForSeconds(0.1f);
            playsound(11);
            dashused = true;
            directionx = 0;
            directiony = 0;
            playRB.simulated = true;
            dashready = false;
            playRB.AddForce(new Vector2(forcex, forcey));
            // dashused = true;
            // StartCoroutine(interpolatespin(-999));
            // if (vertical == true)
            // {
            //     playRB.simulated = true;
            //     playRB.AddForce(new Vector2(playRB.velocity.x, force));
            // }
            // else
            // {
            //     if (Input.GetKeyDown(KeyCode.Space))
            //     {
            //         playRB.simulated = true;
            //         playRB.AddForce(new Vector2(force, 1200));
            //     }
            //     else
            //     {
            //         playRB.simulated = true;
            //         playRB.AddForce(new Vector2(force, playRB.velocity.y));
            //     }
            // }
        }
    }
    void Update()
    {
        if (character == 1)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0) && dashused == false && isJumping == true)
            {
                visual.GetComponent<SpriteRenderer>().sprite = legless;
                playRB.velocity = new Vector3(0,0,0);
                directionx = 0;
                directiony = 0;
                //visual.transform.rotation = new Quaternion( 0 , 0 , rotation.z , rotation.w );
                playsound(10);
                playRB.simulated = false;   
                dashing = true;
                isJumping = true;
                walk.enabled = false; 
                
            }

        }
        if (character == 3)
        {

            if (Input.GetKeyDown(KeyCode.Mouse0) && grappling == false )
            {
                fuel = 255;
                grappling = true;
                visual.GetComponent<SpriteRenderer>().sprite = grabbing;
            }
            // {
            //     visual.GetComponent<SpriteRenderer>().sprite = grabbing;
            //     playRB.velocity = new Vector3(0,0,0);
            //     playsound(10);
            //     grappling = true;
            //     isJumping = true;
            //     walk.enabled = false; 
            //     line.SetActive(true);
            //     linerb.simulated = true;
            //     aimdir = aim.direction;
            //     line.transform.position = transform.position;
            //     linerb.AddForce(aimdir * 1500);
            // }
            // else
            // {
            //     if (Input.GetKeyDown(KeyCode.Mouse0))
            //     {
            //         if (grappling == true)
            //         {
            //             visual.GetComponent<SpriteRenderer>().sprite = defaultsprite;
            //             playsound(10);
            //             grappling = false;
            //             isJumping = true;
            //             line.SetActive(false);
            //             linerb.simulated = false;
            //             lineend.GetComponent<anchorhook>().anchored = false;
            //             lineend.transform.position = linereset.transform.position;
            //             aimdir = new Vector3 (0,0,0);
            //         }
            //     }
            // }
        }
        //if (Input.GetKeyDown(KeyCode.K))
        //{
          //  changechar(character+1);
        //}
        if (dashing == false && grappling == false)
        {
            if (character == 3 && isJumping)
            {
                if (fuel <= 255 )
                {
                    fuel += 0.1f;
                    visual.GetComponent<SpriteRenderer>().color = new Color(fuel/255,fuel/255,fuel/255,1);
                }
                else
                {
                    fuel = 254;
                }
            }
            Move = Input.GetAxis("Horizontal");
            playRB.velocity = new Vector2(speed *Move, playRB.velocity.y);
/* 
            float targetSpeed = speed * Move;
            float accelRate = (Move != 0) ? acceleration : deceleration;
            float newVelocity = Mathf.MoveTowards(playRB.velocity.x, targetSpeed, accelRate * Time.deltaTime);
            playRB.velocity = new Vector2(newVelocity, playRB.velocity.y); */
        
        // if (isJumping == false && Move != 0)
        // {
        //     particles.enabled = false; 
        // }
            if (Move != 0 && turning == false)
            {
                walk.enabled = true;
            }
            else
            {
                walk.enabled = false; 
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
                StartCoroutine(interpolateturn(-1));
            }
            if (Input.GetKeyDown(KeyCode.D))
            {
                StartCoroutine(interpolateturn(1));

            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (isJumping == false)
                {
                    playRB.AddForce(new Vector2(playRB.velocity.x, 600));
                    StartCoroutine(interpolatespin(-720));
                    playsound(6);
                }
            }
        }
        else
        {
            if (dashing == true)
            {
            Move = 0;
            if (dashready == true)
            {
                StartCoroutine(dash(directionx,directiony));
                dashready = false;
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
                directiony = 1200;
                dashready = true;
            }
            if (Input.GetKeyDown(KeyCode.S))
            {
                directiony = -1200;
                dashready = true;
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
                StartCoroutine(interpolateturn(-1));
                directionx = -1200;
                dashready = true;
            }
            if (Input.GetKeyDown(KeyCode.D))
            {
                StartCoroutine(interpolateturn(1));
                directionx = 1200;
                dashready = true;
            }
            }
            if (grappling == true)
            {

                visual.transform.localRotation = Quaternion.Lerp(visual.transform.localRotation, aim.rot, 0.1f);
                playRB.velocity = aim.direction * 20;
                visual.GetComponent<SpriteRenderer>().color = new Color(fuel/255,fuel/255,fuel/255,1);
                fuel -= 1f;
                if (fuel <= 0 || Input.GetKey(KeyCode.Mouse0) == false)
                {
                    grappling = false;
                    //visual.GetComponent<SpriteRenderer>().color = new Color(1,1,1,1);
        }
    }
        }
    }
    //interpolates on player switch direction

    IEnumerator walksnd()
    {
        while (Move == 0 || isJumping == true)
        {
            yield return new WaitForSeconds(0.1f);
        }
        if (Move != 0 && isJumping == false)
        {
            playsound(UnityEngine.Random.Range(0, 4));
            yield return new WaitForSeconds(0.1f);
        }
        StartCoroutine(walksnd());
    }
    IEnumerator interpolateturn(float rotatedir)
    {
        // if (rotatedir != visual.transform.localScale.z)
        // {
        //     turning = true;
        //     walk.enabled = false; 
        //     visual.GetComponent<SpriteRenderer>().sprite = center;
        //     yield return new WaitForSeconds(0.1f);
        //     visual.transform.localScale = new Vector3(rotatedir,visual.transform.localScale.y,visual.transform.localScale.z);
        //     visual.GetComponent<SpriteRenderer>().sprite = defaultsprite;
        //     walk.enabled = false; 
        //     turning = false;
        // }
        if (rotatedir != direction)
        {
            if (rotatedir > 0)
            {
                direction = 0.4f;
                visual.transform.localScale = new Vector3(direction,visual.transform.localScale.y,visual.transform.localScale.z);
                canceledright = true;
                canceledleft = false;
                while(direction < rotatedir && canceledleft == false)
                {
                    direction = Mathf.Lerp(direction, rotatedir, 0.5f);
                    visual.transform.localScale = new Vector3(direction,visual.transform.localScale.y,visual.transform.localScale.z);
                    yield return new WaitForSeconds(0.02f);
                }
                canceledright = false;
                canceledleft = false;
            }
            else
            {
                direction = -0.4f;
                visual.transform.localScale = new Vector3(direction,visual.transform.localScale.y,visual.transform.localScale.z);
                canceledleft = true;
                canceledright = false;
                while(direction > rotatedir && canceledright == false)
                {
                    direction = Mathf.Lerp(direction, rotatedir, 0.5f);
                    visual.transform.localScale = new Vector3(direction,visual.transform.localScale.y,visual.transform.localScale.z);
                    yield return new WaitForSeconds(0.02f);
                }
                canceledright = false;
                canceledleft = false;
            }
        }
    }
    IEnumerator interpolatespin(float spindir)
    {
        print("spin");
        yield return new WaitForSeconds(0.04f);
        if (dashing == false)
        {
            playsound(8);
        }
        while(isJumping == true)
        {
            spindirection = Mathf.Lerp(spindirection, spindir, 0.1f);
            visual.transform.localRotation = Quaternion.Euler(new Vector3(visual.transform.localRotation.x,visual.transform.localRotation.y,spindirection));
            spinfinished = true;
            yield return new WaitForSeconds(0.04f);
        }
        if (spinfinished == true)
        {
            while(spindirection > 0.1)
            {
                spindirection = Mathf.Lerp(spindirection, 0, 0.5f);
                visual.transform.localRotation = Quaternion.Euler(new Vector3(visual.transform.localRotation.x,visual.transform.localRotation.y,spindirection));
                yield return new WaitForSeconds(0.02f);
            }
            visual.transform.localRotation = Quaternion.Euler(new Vector3(visual.transform.localRotation.x,visual.transform.localRotation.y,0));
            spindirection = 0;
            spinfinished = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        print(other.gameObject);
        if (other.gameObject.CompareTag("Ground"))
        {
            isJumping = false;
            dashused = false;
            playsound(5);
        }
        if (dashing == true)
        {
            visual.GetComponent<SpriteRenderer>().sprite = defaultsprite;
            dashing = false;
        }
    }
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isJumping = true;
        }
    }
    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isJumping = false;
        }
    }
}
