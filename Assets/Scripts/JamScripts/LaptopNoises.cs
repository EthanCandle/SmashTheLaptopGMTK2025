using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaptopNoises : MonoBehaviour
{
    public Sound soundToMake; 
    public AudioManager audioManager;
    public float spatialMin = 5, spatialMax = 200;

    public void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManager>();
        PlaySound(); 
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySound()
    {
        audioManager.PlaySoundInstantiateSpatial(soundToMake, gameObject, spatialMin, spatialMax);
    }

}
