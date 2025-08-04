using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerLaptop : MonoBehaviour
{
    public float timeBonusPerReset = 3, laptopAnimationTime = 1.05f, animationTransition = 2;
    public float timeLeft, timeResetHolder;
    public PlayerManager playerManagerScript;
    public LaptopManager lapTopManagerScript;
    public Sound soundOnDeath;
    // Start is called before the first frame update
    void Start()
    {
        timeResetHolder = timeLeft;
        playerManagerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerManager>();
        lapTopManagerScript = GameObject.FindGameObjectWithTag("LapTop").GetComponent<LaptopManager>();
        lapTopManagerScript.SetMaxSliderValue(timeResetHolder);
    }

    // Update is called once per frame
    void Update()
    {
        DecreaseTime();
    }

    // this will tick down time and set laptops visual indicator
    // it will reset the player when time is up
    public void DecreaseTime()
    {
        timeLeft -= 1 * Time.deltaTime;
        SetLapTopTime();

        if(timeLeft <= 0)
        {
    FindObjectOfType<AudioManager>().PlaySoundInstantiate(soundOnDeath);
    ResetTime(); // kill player and reset timer

        }

    }

    public void ResetTime()
    {
        timeLeft = timeResetHolder + timeBonusPerReset;
        SetLapTopTime();

        playerManagerScript.KillPlayer();
        lapTopManagerScript.TriggerDeathAnimation();
        StartCoroutine(Delay());
    }

    public IEnumerator Delay()
    {
        yield return new WaitForSeconds(timeBonusPerReset + laptopAnimationTime - animationTransition);
        lapTopManagerScript.TriggerCameraResetAnimation();
    }

    public void SetLapTopTime()
    {
        lapTopManagerScript.SetTime(timeLeft);
    }


}
