using UnityEngine;

public class SpinningBlade : MonoBehaviour
{
    public GameObject blade;
    public int rotationSpeed = 1;
    
    // Update is called once per frame
    void Update()
    {
        blade.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
