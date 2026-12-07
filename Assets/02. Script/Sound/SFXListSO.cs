using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SFXListSO", menuName = "SO/SFXListSO")]
public class SFXListSO : ScriptableObject
{
    public List<SFXClass> sfxClasses;
}

[Serializable]
public class SFXClass
{
    public SFXTypes type;
    public AudioClip clip;
}

public enum SFXTypes
{
    CoinGet,
    Hit,
    CrashRock,
    Electric
}
