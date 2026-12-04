using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class CheckpointInstance : MonoBehaviour
{
    [Header("CheckpointManagement")]
    public Collider checkpointTrigger;
    public CheckpointManager checkpointManager;

    [Header("Label rotation")]
    public GameObject Label;
    public GameObject backLabel;
    [SerializeField] public float rotationSpeed = 50f;

    [Header("Checkpoint Materials")]
    public Material checkpointMaterial;
    [SerializeField] public GameObject checkpointLight;

    public Renderer objRenderer;
    public Material objMaterial;
    public Renderer labelRenderer;
    public Material labelMaterial;
    public Renderer rotatingLabelRenderer;
    public Material rotatingLabelMaterial;

    private void Start()
    {
        objRenderer = this.GetComponent<Renderer>();
        objMaterial = objRenderer.material;

        labelMaterial = labelRenderer.material;
        rotatingLabelMaterial = rotatingLabelRenderer.material;

        if (this.GetComponent<Collider>() != null)
        {
            checkpointTrigger = this.GetComponent<Collider>();
        }

        checkpointManager = GameObject.Find("Checkpoints folder").GetComponent<CheckpointManager>();
    }

    // Update is called once per frame
    void Update()
    {
        Label.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        backLabel.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            checkpointManager.PromptCheckpointManager(checkpointTrigger);
        }
    }

    public void IsCurrentCheckpoint()
    {
        objMaterial.SetInt("_IsCurrent", 1);
        objMaterial.SetInt("_IsPast", 0);

        labelMaterial.SetInt("_IsCurrent", 1);
        labelMaterial.SetInt("_IsPast", 0);

        rotatingLabelMaterial.SetInt("_IsCurrent", 1);
        rotatingLabelMaterial.SetInt("_IsPast", 0);

        checkpointLight.GetComponent<Light>().color = objMaterial.GetColor("_CurrentColor"); //LinearColor.Convert(GetComponent<Renderer>().material.GetColor("_CurrentColor"), 1f);
    }

    public void IsPastCheckpoint()
    {
        objMaterial.SetInt("_IsCurrent", 0);
        objMaterial.SetInt("_IsPast", 1);

        labelMaterial.SetInt("_IsCurrent", 0);
        labelMaterial.SetInt("_IsPast", 1);

        rotatingLabelMaterial.SetInt("_IsCurrent", 0);
        rotatingLabelMaterial.SetInt("_IsPast", 1);
        
        checkpointLight.GetComponent<Light>().color = objMaterial.GetColor("_PastColor"); //LinearColor.Convert(GetComponent<Renderer>().material.GetColor("_PastColor"), 1f);
    }
}