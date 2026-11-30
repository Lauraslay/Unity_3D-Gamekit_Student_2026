using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

[System.Serializable]
public struct MyStruct
{
    public FMODUnity.EventReference Event;
    public ParamRef Parameter;
}
public class AudioManager : MonoBehaviour
{
    public MyStruct myStructVariable;
    
    public MyStruct[] myStructArray;
    
    //public float timer = 0f;
    
    public EventInstance evIns;

    //public ParamRef Parameter;

    //public EventReference Event;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        evIns = RuntimeManager.CreateInstance(myStructVariable.Event);
        evIns.start();

        evIns.getPlaybackState(out PLAYBACK_STATE state);
        Debug.Log(state);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
