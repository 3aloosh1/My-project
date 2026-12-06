using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadlyDrop : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //function that executes upon trigger (when something collides with the spikes)
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        FindObjectOfType<LevelManager>().CurrentCheckpoint = gameObject;

        Debug.Log("CHECKPOINT ACTIVATED: " + gameObject.name);
    }
}

}
