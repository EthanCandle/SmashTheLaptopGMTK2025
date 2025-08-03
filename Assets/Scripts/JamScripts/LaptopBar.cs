using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaptopBar : MonoBehaviour
{

    public SliderNew slider;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetSlider(float timeToSet)
    {
        slider.SetSlider(timeToSet);
    }

    public void SetMaxValue(float maxValueNew)
    {
        slider.SetMaxValueOnSlider(maxValueNew);
    }
}
