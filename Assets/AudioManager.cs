using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

[System.Serializable]
/* public struct MyStruct
{
    public FMODUnity.EventReference Event;
    public ParamRef Parameter;
} */


public class AudioManager : MonoBehaviour
{
    
    public static AudioManager Instance;
    
    public MyStruct myStructVariable;
    
    public MyStruct[] myStructArray;
    
    // public float timer = 0f;
    
    public EventInstance evIns;

    // public ParamRef Parameter;

    // public EventReference Event;
    
    private void Awake()
    {
        if (Instance != null && Instance != this) // ! om variabeln inte är 
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        evIns = RuntimeManager.CreateInstance(myStructVariable.Event);
        // evIns = RuntimeManager.CreateInstance(Event);
        evIns.start();
        ParamRef paramRef = myStructVariable.Parameter;
        paramRef.Value = 0;

        if (paramRef.Value == 0)
        {
            
        }

        evIns.getPlaybackState(out PLAYBACK_STATE state);
        Debug.Log(state);

        // RuntimeManager.StudioSystem.setParameterByName();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    // RuntimeManager.Studio.SetParameterByName(string name, float value)  <- global
    
    // EventInstance.SetParameterByName(string name, float value)  <- local
}
