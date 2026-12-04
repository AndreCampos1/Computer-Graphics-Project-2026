using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class LabelCheckpointInstance : MonoBehaviour
{
    [Header("CheckpointManagement")]
    public Collider checkpointTrigger;
    public CheckpointManager checkpointManager;

    [Header("Checkpoint Materials")]
    public Material checkpointMaterial;
    [SerializeField] public GameObject checkpointLight;

    public Renderer objRenderer;
    public Material objMaterial;

    private void Start()
    {
        objRenderer = this.GetComponent<Renderer>();
        objMaterial = objRenderer.material;

        if (this.GetComponent<Collider>() != null)
        {
            checkpointTrigger = this.GetComponent<Collider>();
        }
    }

    // Update is called once per frame

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            checkpointManager.PromptCheckpointManager(checkpointTrigger);
        }
    }

    public void IsCurrentCheckpoint()
    {
        // checkpointMaterial.SetInt("_IsCurrent", 1);
        objMaterial.SetInt("_IsCurrent", 1);
        objMaterial.SetInt("_IsPast", 0);
        checkpointLight.GetComponent<Light>().color = objMaterial.GetColor("_CurrentColor"); //LinearColor.Convert(GetComponent<Renderer>().material.GetColor("_CurrentColor"), 1f);
    }

    public void IsPastCheckpoint()
    {
        // checkpointMaterial.SetInt("_IsPast", 1);
        objMaterial.SetInt("_IsCurrent", 0);
        objMaterial.SetInt("_IsPast", 1);
        checkpointLight.GetComponent<Light>().color = objMaterial.GetColor("_PastColor"); //LinearColor.Convert(GetComponent<Renderer>().material.GetColor("_PastColor"), 1f);
    }
}