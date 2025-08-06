using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script scales up and down an object by a scale rate.
/// </summary>

public class Scale : MonoBehaviour
{
    [Tooltip("The rate the object scales up and down.")]
    [SerializeField] private float scaleRate;

    [SerializeField] private float scaleMin;
    [SerializeField] private float scaleMax;
    private bool isScalingUp = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isScalingUp)
        {
            transform.localScale += Vector3.one * scaleRate * Time.deltaTime;
            if(transform.localScale.x > scaleMax)
            {
                isScalingUp = false;
            }
        }
        else
        {
            transform.localScale -= Vector3.one * scaleRate * Time.deltaTime;
            if(transform.localScale.x < scaleMin)
            {
                isScalingUp = true;
            }
        }

    }
}
