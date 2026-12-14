using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class anchorhook : MonoBehaviour
{
    public Rigidbody2D rb;
    public bool anchored;
    public Rigidbody2D playerrb;
    public playermovement pm;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            rb.simulated = false;
            anchored = true;
            playerrb.AddForce(pm.aimdir * 1500);
        }
    }
}
