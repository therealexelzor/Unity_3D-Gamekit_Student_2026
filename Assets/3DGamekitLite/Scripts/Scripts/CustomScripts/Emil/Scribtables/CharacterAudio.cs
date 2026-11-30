using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foley Sounds")] 
    

    [SerializeField] private EventReference footstepEvent;
    [SerializeField] private EventReference landEvent;
    [SerializeField] private EventReference jumpEvent;

    [Header("Attack sounds")] [SerializeField]
    private EventReference meleeAttack;


}
