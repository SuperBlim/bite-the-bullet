using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class drawrope : MonoBehaviour
{
    public LineRenderer lr;
    public GameObject p1;
    public GameObject p2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        drawline();
    }
    private void drawline()
    {

        lr.SetPosition(0, p1.transform.position);
        lr.SetPosition(1, p2.transform.position);
    }
}
