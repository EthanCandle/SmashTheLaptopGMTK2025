using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LaptopNoises : MonoBehaviour
{
    public Sound[] soundsToMake; 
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
        audioManager.PlaySoundInstantiateSpatial(soundsToMake[(SceneManager.GetActiveScene().buildIndex) % soundsToMake.Length], gameObject, spatialMin, spatialMax);
    }

}
