using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.Rendering;
using System.Xml;
using System;
using static UnityEngine.EventSystems.EventTrigger;

public class Gain : MonoBehaviour
{
    public float gain = 1f;
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    private Transform center;
    private List<GameObject> sounds = new List<GameObject>();
    private CinemachineBrain brain;
    [SerializeField] private float falloff = 1f;
    [SerializeField] private float maxVolumeDist = 1f;
    [SerializeField] private float limitDist = 30f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
        brain = Camera.main.GetComponent<CinemachineBrain>();
    }

    public void FixedUpdate()
    {
        center = brain.ActiveVirtualCamera.VirtualCameraGameObject.transform;
        for (int i = sounds.Count - 1; i >= 0; i--)
        {
            GameObject sound = sounds[i];
            if(sound == null)
            {
                sounds.RemoveAt(i);
            }
            else
            {
                AudioSource soundFx = sound.GetComponent<AudioSource>();
                Gain gain = sound.GetComponent<Gain>();
                soundFx.volume = calculateVolume(sound.transform, center, gain.gain);
            }
        }
    }

    public GameObject playSound(AudioClip sound, Transform location, float volume)
    {
        GameObject soundObjectReturn = null;
        StartCoroutine(soundBasics(sound, location, volume, soundObject =>
        {
            AudioSource sound = soundObject.GetComponent<AudioSource>();
            float clipLength = sound.clip.length;
            Destroy(sound.gameObject, clipLength);
            soundObjectReturn = soundObject;
        }));
        return soundObjectReturn;
    }

    public GameObject playLoop(AudioClip sound, GameObject spawningObject, float volume)
    {
        GameObject soundObjectReturn = null;
        StartCoroutine(soundBasics(sound, spawningObject.transform, volume, soundObject =>
        {
            soundObject.GetComponent<AudioSource>().loop = true;
            soundObjectReturn = soundObject;
        }));
        return soundObjectReturn;
    }

    public void stopLoop(GameObject soundObject)
    {
        Destroy(soundObject);
    }

    private IEnumerator soundBasics(AudioClip sound, Transform location, float gain, Action<GameObject> callback)
    {
        GameObject soundObject = new GameObject("SoundFX");

        soundObject.transform.parent = location;
        soundObject.transform.localPosition = Vector3.zero;

        AudioSource soundFx = soundObject.AddComponent<AudioSource>();
        soundObject.AddComponent<Gain>().gain = gain;

        soundFx.clip = sound;

        while (center == null)
            yield return new WaitForSeconds(0.5f);

        soundFx.volume = calculateVolume(location, center, gain);

        soundFx.Play();
        sounds.Add(soundObject);

        callback?.Invoke(soundObject);
    }

    private float calculateVolume(Transform pos1, Transform pos2, float gain)
    {
        float magnitude = Vector3.Distance(pos1.position, pos2.position);
        float distanceVolume = 1f - logarithmicInverseLerp(maxVolumeDist,limitDist,magnitude);
        return gain * distanceVolume;
    }

    private float logarithmicInverseLerp(float minDistance, float maxDistance, float value)
    {
        value = Mathf.Clamp(value, minDistance, maxDistance);
        return Mathf.Log(value / minDistance) / Mathf.Log(maxDistance / minDistance);
    }
}
