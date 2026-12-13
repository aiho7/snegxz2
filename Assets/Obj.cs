using UnityEngine;

public class Obj : MonoBehaviour
{
    public MS MS;
    public float temperature;
    void Start()
    {
        MS = FindFirstObjectByType<MS>();
    }

    void Update()
    {
        
    }
}
