using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using Unity.Collections;

public class AndreVolumeCode : MonoBehaviour
{
    public Volume globalVolume;

    private ChromaticAberration _chromaticAberration;

    void start()
    {
        SetIntensity(0);

    }

    public void SetIntensity(float value)
    {
        if (_chromaticAberration != null)
        {
            // Intensity ranges from 0 (off) to 1 (max)
            _chromaticAberration.intensity.value = Mathf.Clamp01(value);
        }
    }
}
