using UnityEngine;
using FMOD.Studio;

using FMODUnity;

[CreateAssetMenu(fileName = "InteractableAudio", menuName = "Scriptable Objects/InteractableAudio")]
public class InteractableAudio : ScriptableObject
{
    //Declares a EvenReference that holds a reference to our specific event
    [SerializeField] private EventReference pickupHealth, boxDestroyAudio, switchAudio, doorAudio, keypickupAudio, acidSplash;

    //Decalres a method that should play the pickuphealth sound wihtout any 3D-positioning
    public void PickupHealthPlay()
    {
        RuntimeManager.PlayOneShot(pickupHealth);

    }

    public void BoxDestroyPlay(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(boxDestroyAudio,objectTransform.position);
        
    }

    public EventInstance DoorAudio(EventInstance eventInstance, GameObject obj)
    {
      eventInstance = RuntimeManager.CreateInstance(doorAudio);
      RuntimeManager.AttachInstanceToGameObject(eventInstance, obj, obj.GetComponent<Rigidbody>());
      eventInstance.start();
      return eventInstance;

    }

    public void DoorClosed(EventInstance eventInstance)
    {
        eventInstance.keyOff();
        eventInstance.release();
    }
    public void SwitchOn(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(switchAudio, objectTransform.position);
    }
    public void KeyPickup(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(keypickupAudio, objectTransform.position);
    }
    public void AcidSplash(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(acidSplash, objectTransform.position);
    }


    
}
