using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelDelay = 0.5f;

    [SerializeField] AudioClip completeSound;
    [SerializeField] AudioClip crashSound;

    [SerializeField] ParticleSystem completeSystem;
    [SerializeField] ParticleSystem crashSystem;

    AudioSource audioSource;

    bool isTranstioning=false;
    bool isCollision=false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();  
    }

    void Update()
    {
        RespondToDebugKeys();
    }

    void RespondToDebugKeys()
    {
        if (Input.GetKey(KeyCode.L))
        {
            NextLevel();
        }
        else if (Input.GetKey(KeyCode.C))
        {
            isCollision =!isCollision;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isTranstioning || isCollision)
        {
            return;
        }
        else
        {
            switch (collision.gameObject.tag)
            {
                case "Finish":
                    StartCompleteSequence();
                    break;
                case "Friendly":
                    break;

                default:
                    StartCrashSequence();
                    break;
            }
        }
        
    }

    void StartCompleteSequence()
    {
        isTranstioning = true;
        audioSource.Stop();
        audioSource.PlayOneShot(completeSound);

        completeSystem.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("NextLevel",levelDelay);
    }

    void StartCrashSequence()
    {
        isTranstioning = true;
        audioSource.Stop();
        audioSource.PlayOneShot(crashSound);

        crashSystem.Play();
            GetComponent<Movement>().enabled = false;
            Invoke("ReloadLevel", levelDelay);
    }

    void NextLevel()
    {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            int nextSceneIndex = currentSceneIndex + 1;
            if (nextSceneIndex == SceneManager.sceneCountInBuildSettings)
            {
                nextSceneIndex = 0;
            }
            SceneManager.LoadScene(nextSceneIndex);
           
    }

    void ReloadLevel()
    {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
    }

}
