using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClockBehavior : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Transform analogHour;
    [SerializeField] private Transform analogMinute;
    [SerializeField] private Transform analogSecond;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DateTime time = DateTime.Now;
        float hour = time.Hour % 12;
        float minute = time.Minute;
        float second = time.Second;

        analogHour.localRotation = Quaternion.Euler(hour * 30f, 0f, -90f);
        analogMinute.localRotation = Quaternion.Euler(minute * 6f, 0f, -90f);
        analogSecond.localRotation = Quaternion.Euler(second * 6f, 0f, -90f);
    }
}
