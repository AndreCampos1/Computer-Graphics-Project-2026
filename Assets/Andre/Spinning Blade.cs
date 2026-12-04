using UnityEngine;

public class SpinningBlade : MonoBehaviour
{
    public GameObject blade;
    public float rotationSpeed = 300f;
    
    // Update is called once per frame
    void Update()
    {
        blade.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
