using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.Rendering;
using System.Xml;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    private Dictionary<EntityId, AudioSource> loopingSourceId = new Dictionary<EntityId, AudioSource>();
    private Transform center;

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
        StartCoroutine(checkForNewCenter());
        StartCoroutine(soundGarbageCollector());
    }

    private IEnumerator checkForNewCenter()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);

            CinemachineBrain brain = Camera.main.GetComponent<CinemachineBrain>();
            if (brain != null && brain.ActiveVirtualCamera != null)
            {
                center = brain.ActiveVirtualCamera.VirtualCameraGameObject.transform;
            }
        }
    }

    public void playSound(AudioClip sound, Transform location, float volume)
    {
        AudioSource soundFx = soundBasics(sound, location, volume);
        float clipLength = soundFx.clip.length;
        soundFx.gameObject.GetEntityId();
        Destroy(soundFx.gameObject, clipLength);
    }

    public void playLoop(AudioClip sound, GameObject spawningObject, float volume)
    {
        AudioSource soundFx = soundBasics(sound, spawningObject.transform, volume);
        soundFx.loop = true;
        EntityId entityId = spawningObject.GetEntityId();
        loopingSourceId[entityId] = soundFx;
    }

    public void stopLoop(GameObject spawningObject)
    {
        EntityId entityId = spawningObject.GetEntityId();
        Destroy(loopingSourceId[entityId]);
    }

    private AudioSource soundBasics(AudioClip sound, Transform location, float volume)
    {
        GameObject soundObject = new GameObject("SoundFX");
        soundObject.transform.position = location.position;
        soundObject.transform.parent = transform;
        AudioSource soundFx = soundObject.AddComponent<AudioSource>();
        soundFx.clip = sound;
        float magnitude = (location.position - center.position).magnitude;
        soundFx.volume = volume / magnitude;
        soundFx.Play();

        return soundFx;
    }

    private IEnumerator soundGarbageCollector()
    {
        while (true)
        {
            foreach(EntityId entity in loopingSourceId.Keys)
            {
                if (!Resources.EntityIdIsValid(entity))
                {
                    AudioSource source = loopingSourceId[entity];
                    if (source.isPlaying)
                    {
                        source.Stop();
                    }
                    Destroy(source);
                    loopingSourceId.Remove(entity);
                }
            }
            yield return new WaitForSeconds(.5f);
        }
    }
}
