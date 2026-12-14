using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ceilinghit : MonoBehaviour
{
    public playermovement player;
    public AudioClip[] thunksounds;
    public AudioSource thunksound;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerExit2D(Collider2D other)
    {
        thunksound.clip = thunksounds[player.character];
        thunksound.Play(); 
    }
}
