using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.EventSystems;

public class ws5 : MonoBehaviour
{

    public static ws5 Instance; // static, nå scriptet i annat script med "ws5.Instance", sålänge den är public.
    
    // ws5.Instance.blablabla, "blabla = ws5.Instance.blabla" - variabler o sånt


    private Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>(); // variabler i pilarna t.ex. VCA sliders från FMOD

    private VCA vcaVariable;
    //
    
    public EventReference evRef;
    private EventInstance evIns;
    
    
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
        vcaVariable = RuntimeManager.GetVCA("vca:/namn"); // lägg till sökväg (högerklicka på VCA i FMOD och copy path)
        vcaDictionary.Add("Master", vcaVariable);
        //
        
        evIns = RuntimeManager.CreateInstance(evRef);
        
        evIns.getDescription(out EventDescription evDesc);
        evDesc.getPath(out string path);
        Debug.Log(path);
        Debug.Log(evRef.Path); // båda visar samma debug
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MypublicMethod()
    {
        if (vcaDictionary.ContainsKey("Master")) // hitta rätt låda
        {
            vcaDictionary["Master"].setVolume(1);
            vcaDictionary["Master"].getVolume(out float volume);
            vcaDictionary.Remove("Master");
        }
    }
}
