using System.Collections.Generic;
using UnityEngine;

public class ParallaxOwner : MonoBehaviour
{
    [SerializeField] List<Parallax> parallaxes = new List<Parallax>();
    [SerializeField] private bool isFirstMap;

    private void Start()
    {
        if (isFirstMap == true)
            SetParallaxesScoroll(true);
        else
            SetParallaxesScoroll(false);
    }

    public void SetParallaxesScoroll(bool value)
    {
        foreach (var item in parallaxes)
        {
            item.SetThisMap(value);
        }
    }
}
