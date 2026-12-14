using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class aimhook : MonoBehaviour
{
    public Camera cam;
    private Quaternion rotation;
    public Vector3 direction; 
    public GameObject hook;
    public Quaternion rot;
    public playermovement play;
    //public GameObject other;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if (play.grappling == false)
       // {
        Vector3 mp = Input.mousePosition;
        rotation = Quaternion.LookRotation(cam.ScreenToWorldPoint(new Vector3(mp.x, mp.y, 0)) - transform.position, transform.TransformDirection(Vector3.up));
        transform.rotation = new Quaternion( 0 , 0 , rotation.z , rotation.w );
        direction = transform.right;// * -1;
        rot = rotation;
        //}
        //else
       // {
      //      rotation = Quaternion.LookRotation(hook.transform.position - transform.position, transform.TransformDirection(Vector3.up));
      //      transform.rotation = new Quaternion( 0 , 0 , rotation.z , rotation.w );
       //     direction = transform.right;// * -1;
       // }
    }//
}
