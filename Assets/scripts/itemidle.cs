using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class itemidle : MonoBehaviour
{
    private float spindirection;
    private float spindir;
    private GameObject visual;
    public int type;
    // Start is called before the first frame update
    void Start()
    {
        visual = gameObject;
        spindir = 360;
    }

    // Update is called once per frame
    void Update()
    {
        //spindirection = Mathf.Lerp(spindirection, spindir, 0.05f);
        //visual.transform.localRotation = Quaternion.Euler(new Vector3(visual.transform.localRotation.x,visual.transform.localRotation.y,spindirection));
        //print(spindir);
        //if (spindirection > 359)
        //{
        //    spindirection = 0;
        //    visual.transform.localRotation = Quaternion.Euler(new Vector3(visual.transform.localRotation.x,visual.transform.localRotation.y,0));
        //}
        visual.transform.Rotate(0f, 0f, -100 * Time.deltaTime);
    }
}
