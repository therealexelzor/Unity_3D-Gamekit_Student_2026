using UnityEngine;
using FMOD.Studio;

using FMODUnity;

[CreateAssetMenu(fileName = "InteractableAudio", menuName = "Scriptable Objects/InteractableAudio")]
public class InteractableAudio : ScriptableObject
{
    //Declares a EvenReference that holds a reference to our specific event
    [SerializeField] private EventReference pickupHealth, boxDestroyAudio, switchAudio, doorAudio;

    //Decalres a method that should play the pickuphealth sound wihtout any 3D-positioning
    public void PickupHealthPlay()
    {
        RuntimeManager.PlayOneShot(pickupHealth);

    }

    public void BoxDestroyPlay(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(boxDestroyAudio,objectTransform.position);
        
    }



}
