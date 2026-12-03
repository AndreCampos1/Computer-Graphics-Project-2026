using UnityEditor;
using UnityEngine;

public class Toggle : MonoBehaviour
{
    public Renderer objRenderer;
    public Material objMaterial;

    private Material originalMaterial;

    private Renderer debugRenderer;
    private Material debugMaterial;

    private bool toggle = false;

    void Start()
    {
        objRenderer = this.GetComponent<Renderer>();
        objMaterial = objRenderer.material;

        originalMaterial = objMaterial;

        GameObject debugPlane = GameObject.FindGameObjectWithTag("Debug");
        debugRenderer = debugPlane.GetComponent<Renderer>();
        debugMaterial = debugRenderer.material;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetLightingState(1); // No Lighting
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetLightingState(2); // Ambient Only
    }

    void SetLightingState(int toggle)
    {
        switch(toggle)
        {
            case 1:
                Debug.Log("Default Material");
                objRenderer.material = debugMaterial;
                break;
            case 2:
                Debug.Log("Original Material");
                objRenderer.material = originalMaterial;
                break;
        }
    }
}
