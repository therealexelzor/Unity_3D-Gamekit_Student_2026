using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foley Sounds")] 
    

    public EventReference footstepEvent;
    public EventReference landEvent;
    public EventReference jumpEvent;

    [Header("Attack sounds")] [SerializeField]
    public EventReference meleeAttack;


}
