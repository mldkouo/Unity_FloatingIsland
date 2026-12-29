using UnityEngine;

public class TimeExperiment : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private int cnt = 0;
    void Start()
    {
        
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        cnt++;
    }

    void Update()
    {
        Debug.Log($"Frame:{Time.frameCount} | DeltaTime:{Time.deltaTime} | FixedCount:{cnt}");
        cnt = 0;
    }
}
