using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaptopManager : MonoBehaviour
{
    public Animator laptopAnimator, cameraAnimator;
    public LaptopBar laptopBar;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetTime(float timeToSet)
    {
        laptopBar.SetSlider(timeToSet);

    }

    public void SetMaxSliderValue(float maxValueNew)
    {
        laptopBar.SetMaxValue(maxValueNew);
        cameraAnimator.SetFloat("Speed", 1/maxValueNew);
    }

    public void TriggerDeathAnimation()
    {
        laptopAnimator.SetTrigger("Lose");
    }
    public void TriggerWinAnimation()
    {
        laptopAnimator.SetTrigger("Win");
    }

    public void TriggerCameraResetAnimation()
    {
        cameraAnimator.SetTrigger("Reset");
    }
}
