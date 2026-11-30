using FMOD.Studio;
using UnityEngine;
using Random = UnityEngine.Random;
using FMODUnity;
using Gamekit3D;

public class AudioTrigger : MonoBehaviour
{
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }

    private void OnTriggerEnter(Collider other)
    { 
      
        if (other.tag == "Player")
        {
            Destroy(gameObject);
            Debug.Log("Triggered");
        }
    }

// Update is called once per frame
    void Update()
    {
        
    }
}
