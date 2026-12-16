using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum AmbianceType
{
        None, Jungle, Cave, Weather
}


public class AmbianceManager : MonoBehaviour
{
    public static AmbianceManager Instance { get; private set; }

    [SerializeField]private AmbianceType currentAmbiance = AmbianceType.None;
    [SerializeField] private StudioEventEmitter weatherEmitter, jungleEmitter, caveEmitter;
    [SerializeField] private StudioEventEmitter currentEmitter;
    
    private GameObject playerObject;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            
        }
        else
        {
            Instance = this;
        }
        DontDestroyOnLoad(this);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //playerObject = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = GameObject.FindWithTag("Player").transform.position;
    }


    public void GetEmitter(AmbianceType ambType)
    {
        switch (ambType)
        {
            case AmbianceType.None:
                break;
            case AmbianceType.Jungle:
                currentEmitter = jungleEmitter;
                break;
            case AmbianceType.Cave:
                currentEmitter = caveEmitter;
                break;
            case AmbianceType.Weather:
                currentEmitter = weatherEmitter;
                break;
         
        }
    }
    
    public void PlayAmbiance(AmbianceType ambType)
    {
        StudioEventEmitter previousEmitter = currentEmitter;
        GetEmitter(ambType);
        if (previousEmitter == currentEmitter)
        {
            return;
        }

        if (previousEmitter != null)
        {
            previousEmitter.Stop();
        }
        currentEmitter.Play();
    }
}
