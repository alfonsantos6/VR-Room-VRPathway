using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ToggleHingeOnGrab : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private HingeJoint hinge;
    JointLimits limits;
    // Start is called before the first frame update

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        hinge = GetComponent<HingeJoint>();

        limits = hinge.limits;
        limits.max = limits.min;
        hinge.limits = limits;

        // Register listeners
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);

    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        limits.max = 160f;
        hinge.limits = limits;
        Debug.Log("On Grab: Hinge joint update to: " + hinge.limits.max);
    }
    private void OnRelease(SelectExitEventArgs args)
    {
        limits.max = limits.min;
        hinge.limits = limits;
        Debug.Log("On Release: Hinge joint update to: " + hinge.limits.max);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
