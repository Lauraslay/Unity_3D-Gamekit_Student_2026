using FMOD.Studio;
using UnityEngine;
using Random = UnityEngine.Random;
using FMODUnity;
using Gamekit3D;

[System.Serializable]
public struct MyStruct

{
    public FMODUnity.EventReference Event;
    public ParamRef Parameter;
    public FMOD.Studio.PARAMETER_TYPE ParameterType;
}

public class AudioTrigger : MonoBehaviour
{
    
    public MyStruct myStructVariable;
    
    public EventInstance evIns;
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        evIns = RuntimeManager.CreateInstance(myStructVariable.Event);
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
