using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class CheckpointInstance : MonoBehaviour
{
    [Header("CheckpointManagement")]
    public Collider checkpointTrigger;
    private CheckpointManager checkpointManager;

    [Header("Label rotation")]
    public GameObject Label;
    public GameObject backLabel;
    [SerializeField] public float rotationSpeed = 50f;

    [Header("Checkpoint Materials")]
    public Material checkpointMaterial;
    [SerializeField] public GameObject checkpointLight;

    private void Start()
    {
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
        checkpointMaterial.SetInt("_IsCurrent", 1);
        checkpointLight.GetComponent<Light>().color = checkpointMaterial.GetColor("_CurrentColor"); //LinearColor.Convert(GetComponent<Renderer>().material.GetColor("_CurrentColor"), 1f);
    }

    public void IsPastCheckpoint()
    {
        checkpointMaterial.SetInt("_IsPast", 1);
        checkpointLight.GetComponent<Light>().color = checkpointMaterial.GetColor("_PastColor"); //LinearColor.Convert(GetComponent<Renderer>().material.GetColor("_PastColor"), 1f);
    }
}

// public gameObject object
// public material objectdefault
//
// if toggle == true
//      object.getcomponent<material>() = objectdefault
// else
//      object.getcomponent<material>() = AssetDatabase.FindAssets("t.debug")