using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI.Table;

public class ActivateCans
    : MonoBehaviour
{
    public Rigidbody[] cans; // Assign all can rigidbodies in Inspector
    public string ballTag = "Ball"; // Tag your ball object

    public AudioClip audio;

    public AudioSource audioSource;

    private bool activated = false;

    void Start()
    {
        // Freeze cans at start
        foreach (var rb in cans)
        {
            rb.isKinematic = true;
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Only activate if ball hits and stack isn't already active
        if (!activated && collision.gameObject.CompareTag(ballTag))
        {
            activated = true;
            EnablePhysics();
            PlayAudio();
            
        }
    }

    void EnablePhysics()
    {
        //Enable the physics
        foreach (var rb in cans)
        {
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.None;
        }
        Debug.Log("Can stack activated!");
    }
    void PlayAudio()
    {
        //Pla audio source once
        if (audioSource != null && audio != null)
        {
            audioSource.PlayOneShot(audio);
        }
    }
}