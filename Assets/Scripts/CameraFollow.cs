using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("target following")]
    [SerializeField]
    private Transform target;

    [Header("摄像机平滑跟随参数")]
    [Range(0.1f, 20f)]
    [SerializeField]
    private float smoothSpeed = 5f;
    private Vector3 offset;
    void Start()
    {
        if (target == null)
        {
            Debug.LogError("未设置摄像机的跟随目标");
            enabled = false;
            return;
        }
        offset = transform.position - target.position;

    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition,
        1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));
    }
}
