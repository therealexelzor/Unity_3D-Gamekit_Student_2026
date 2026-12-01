using UnityEngine;

using FMOD.Studio;
using FMODUnity;
public class EllenAudio : MonoBehaviour
{
    [SerializeField] public CharacterAudio ellenAudioData;
    private EventInstance meleeInstance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAudioPlay(int comboValue, GameObject meleeObj)
    {
        Debug.Log("combo is:" + comboValue);
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioData.meleeAttack);
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj.gameObject);
        meleeInstance.setParameterByName("ComboValue", comboValue);

        meleeInstance.start();
        meleeInstance.clearHandle();

    }


    public void FootstepAudioPlay(GameObject footObj, string tag)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.footstepEvent);
        RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
        eventInstance.setParameterByNameWithLabel("Surface", tag);
        eventInstance.start();
        eventInstance.release();
        eventInstance.clearHandle();

    }
    
    
}
