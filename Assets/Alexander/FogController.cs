using UnityEngine;
using UnityEngine.Rendering;

public class FogController : MonoBehaviour
{
    [SerializeField] bool EnableFog = true;

    [SerializeField] Color FogColor = Color.gray;
    [SerializeField] float MaxFogDensity = 0.05f; 
    [SerializeField] float FogTransitionSeconds = 0.5f;
    private bool isPlayerInFogZone = false;
    private float fogTransitionPercent;

    [SerializeField] Volume globalVolume;
    [SerializeField] float maxAberration = 0.7f;
    private float aberrattionTransitionPercent;

    //To debug, switch this to public and watch the value in the inspector.
    private float CurrentFogDensity = 0f;

    private void Start()
    {
        RenderSettings.fog = EnableFog;
        RenderSettings.fogColor = FogColor;
        fogTransitionPercent = (1/FogTransitionSeconds)*MaxFogDensity;
        aberrattionTransitionPercent = (1/FogTransitionSeconds)*maxAberration;
    }

    //If the player enters a trigger collider, fade in fog. If the player exits the trigger collider, fade out fog.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInFogZone = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInFogZone = false;
        }
    }

    private void Update()
    {
        if (isPlayerInFogZone)
        {
            RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, MaxFogDensity, fogTransitionPercent*Time.deltaTime);
            CurrentFogDensity = RenderSettings.fogDensity;

            globalVolume.profile.TryGet(out UnityEngine.Rendering.Universal.ChromaticAberration aberration);
            aberration.intensity.value = Mathf.MoveTowards(aberration.intensity.value, maxAberration, aberrattionTransitionPercent * Time.deltaTime);
        }
        else
        {
            RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, 0, fogTransitionPercent*Time.deltaTime);
            CurrentFogDensity = RenderSettings.fogDensity;

            globalVolume.profile.TryGet(out UnityEngine.Rendering.Universal.ChromaticAberration aberration);
            aberration.intensity.value = Mathf.MoveTowards(aberration.intensity.value, 0, aberrattionTransitionPercent * Time.deltaTime);
        }
    }
}
