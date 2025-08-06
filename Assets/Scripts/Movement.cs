using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] float thrustSpeed = 100f;
    [SerializeField] float rotationSpeed = 100f;
    Rigidbody rb;
    AudioSource audioSource;

    [SerializeField] AudioClip engineSound;

    [SerializeField] ParticleSystem boostSystem;
    [SerializeField] ParticleSystem leftThrusterSystem;
    [SerializeField] ParticleSystem rightThrusterSystem;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    
    void Update()
    {
        ProcessThrust();
        ProcessRotation();
    }


    void ProcessRotation()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            RotateLeft();
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            RotateRight();
        }
        else
        {
            StopRotate();
        }
    }

    void ProcessThrust()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }

    void StopRotate()
    {
        rightThrusterSystem.Stop();
        leftThrusterSystem.Stop();
    }

     void RotateRight()
    {
        ApplyRotation(-rotationSpeed);
        if (!leftThrusterSystem.isPlaying)
        {
            leftThrusterSystem.Play();
        }
    }

     void RotateLeft()
    {
        ApplyRotation(rotationSpeed);
        if (!rightThrusterSystem.isPlaying)
        {
            rightThrusterSystem.Play();
        }
    }

    void StopThrusting()
    {
        audioSource.Stop();
        boostSystem.Stop();
    }

    void StartThrusting()
    {
        rb.AddRelativeForce(Vector3.up * thrustSpeed * Time.deltaTime);
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(engineSound);
        }
        if (!boostSystem.isPlaying)
        {
            boostSystem.Play();
        }
    }

    void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);
        rb.freezeRotation  = false; 
    }
}
