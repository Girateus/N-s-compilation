using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Whouhou : MonoBehaviour
{
    [SerializeField] AudioSource audioplayer;

    void Update()
    {
        PlayAudio();

    }

    private void PlayAudio()
    {
        audioplayer.Play();
    }
}
