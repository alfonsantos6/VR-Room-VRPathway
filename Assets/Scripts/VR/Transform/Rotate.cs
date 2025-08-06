using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script rotates the object based on a rotation speed.
/// </summary>

public class Rotate : MonoBehaviour
{
    // Start is called before the first frame update
    [Tooltip("The rate the object rotates.")]
    [SerializeField] private float rotationSpeed;


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
