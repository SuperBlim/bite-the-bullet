using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class sidecollider : MonoBehaviour
{
    public GameObject squish;
    public GameObject otherside;
    public playermovement player;
    public Rigidbody2D playerrb;
    public BoxCollider2D playercoll;
    public AudioSource playersound;
    public AudioSource wallhitsnd;
    public AudioClip[] wallsounds;
    public cameracontroller cam;
    private float direction;
    public int side;
    public string currentscene;
    public bool alive;
    // Start is called before the first frame update
    void Start()
    {
        alive = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (alive == true)
        {
            print(other);
            if (other.gameObject.CompareTag("Player") == false && other.gameObject.CompareTag("item") == false && other.gameObject.CompareTag("safe") == false && player.dashing == false && player.grappling == false)
            {
                direction = 0;
                StartCoroutine(interpolatesquish(0.5f));
                StartCoroutine(die());
            }
            if (player.dashing == true)
            {
                wallhitsnd.clip = wallsounds[3];
                wallhitsnd.Play();  
            }
            if (other.gameObject.CompareTag("item"))
            {
                if (other.gameObject.GetComponent<itemidle>().type == 3)
                {
                    player.fuel = 255;
                }
                player.changechar(other.gameObject.GetComponent<itemidle>().type);
                other.gameObject.SetActive(false);
            }
        }
        else
        {
            wallhitsnd.clip = wallsounds[4];
            wallhitsnd.Play();  
        }
    }
    // void OnTriggerExit2D(Collider2D other)
    // {
    //     if (other.gameObject.CompareTag("Player") == false)
    //     {
    //         direction = 0;
    //         StartCoroutine(interpolatesquish(1));
    //     }
    // }
    IEnumerator die()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(currentscene);
    }
    IEnumerator interpolatesquish(float rotatedir)
    {
        print(direction);
        if (rotatedir != direction)
        {
            if (rotatedir > 0)
            {
                wallhitsnd.clip = wallsounds[player.character];
                wallhitsnd.Play();  
                player.enabled = false;
                //
                playersound.enabled = false;
                cam.enabled = false;
                playercoll.enabled = false;
                alive = false;
                otherside.GetComponent<sidecollider>().alive = false;
                //gameObject.GetComponent<BoxCollider2D>().enabled = false;
                player.visual.GetComponent<CapsuleCollider2D>().enabled = true;
                playerrb.constraints = 0;
                playerrb.velocity = new Vector2(playerrb.velocity.x*-0.5f,playerrb.velocity.x);

                var impulse = (-6 * Mathf.Deg2Rad) * playerrb.inertia;
                playerrb.AddTorque(impulse, ForceMode2D.Impulse);
                while(direction < rotatedir)
                {
                    direction = Mathf.Lerp(direction, rotatedir, 0.3f);
                    squish.transform.localScale = new Vector3(direction,squish.transform.localScale.y,squish.transform.localScale.z);
                    
                    yield return new WaitForSeconds(0.02f);
                }   

            }
        }
    }
}
