using System;
using UnityEngine;

[Serializable]
public struct SoundEntry
{
    public SoundId id;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume;
    [Min(0f)] public float cooldown;
}
