using System;
using UnityEngine;

public class SeedComponents : MonoBehaviour
{
    public float costs;
    public string foodType;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.tag = foodType;
        Console.Write(gameObject.tag);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
