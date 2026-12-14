using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Diagnostics;
using System;

public class cameracontroller : MonoBehaviour
{
    public GameObject target;
    private float maxcamerasize;
    private float dist;
    public bool follow = true;
    private float speed = 1;
    public float zposition = -40;
    public float minspeed;
    public float moveZoom = 2.0f;
    public float zoomSpeed = 1f;
    private float currentZoomOffset = 0f;
    // Start is called before the first frame update
    void Start()
    {

        maxcamerasize = GetComponent<Camera>().orthographicSize;
        maxcamerasize -= moveZoom;
        //print(GetComponent<Camera>().orthographicSize);
    }


    // Update is called once per frame
    void Update()
    {
        print(currentZoomOffset);
        GetComponent<Camera>().orthographicSize -= currentZoomOffset;
        if (Input.GetKey(KeyCode.X))
        {
            GetComponent<Camera>().orthographicSize = maxcamerasize;
            gameObject.transform.position = target.transform.position;
            Vector3 pos2 = transform.position;
            pos2.z = -115;
            transform.position = pos2;
        }

        if (Mathf.Abs(target.GetComponent<Rigidbody2D>().velocity.x) + Mathf.Abs(target.GetComponent<Rigidbody2D>().velocity.y) >= 70.0f)
        {   
            if (Mathf.Abs(target.GetComponent<Rigidbody2D>().velocity.x) + Mathf.Abs(target.GetComponent<Rigidbody2D>().velocity.y) >= 100.0f)
            {
                speed = minspeed + 14;
            }
            else
            {
                speed = minspeed + 2;
            }   
        }
        else
        {
            speed = minspeed;
        }
        gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position, target.transform.position, speed);
        Vector3 pos = transform.position;
        pos.z = -40;
        transform.position = pos;
       
        // if (Input.GetAxis("Mouse ScrollWheel") <= 0f)
        // {
        //     if (GetComponent<Camera>().orthographicSize <= maxcamerasize)
        //     {
        //         GetComponent<Camera>().orthographicSize = GetComponent<Camera>().orthographicSize + 0.3f;
        //     }
        //     if (GetComponent<Camera>().orthographicSize >= maxcamerasize)
        //     {
        //         GetComponent<Camera>().orthographicSize = maxcamerasize;
        //     }
        // }
        // if (Input.GetAxis("Mouse ScrollWheel") >= 0f)
        // {
        //     if (GetComponent<Camera>().orthographicSize >= 0.00001f)
        //     {
        //         GetComponent<Camera>().orthographicSize = GetComponent<Camera>().orthographicSize - 0.3f;
        //     }
        //     if (GetComponent<Camera>().orthographicSize <= 0.00001f)
        //     {
        //         GetComponent<Camera>().orthographicSize = 0.00001f;
        //     }
        // }
        float targetOffset = target.GetComponent<Rigidbody2D>().velocity.magnitude > 0.1f ? moveZoom : 0f;
        currentZoomOffset = Mathf.Lerp(currentZoomOffset, targetOffset, Time.deltaTime * zoomSpeed);
        GetComponent<Camera>().orthographicSize += currentZoomOffset;
    }
}
