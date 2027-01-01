using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    
    [Header("target following")]
    [SerializeField]
    private Transform target;

    [Header("摄像机平滑跟随参数")]
    [Range(0.1f, 20f)]
    [SerializeField]
    private float smoothSpeed = 5f;
    [SerializeField]
    private Vector3 offset = new Vector3 (0,4.5f,-7);
    void Start()
    {
        if (target == null)
        {
            Debug.LogError("未设置摄像机的跟随目标");
            enabled = false;
            return;
        }
        Vector3 desiredPosition = target.position + offset;
        transform.position = desiredPosition;

    }

   
    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition,
        1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));
    }
}
