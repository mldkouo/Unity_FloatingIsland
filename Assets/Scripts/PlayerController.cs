using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("移动参数")]
    [Range(0f, 10f)]
    [SerializeField]
    private float speed = 5f;

    [Range(1f,2f)]
    [SerializeField]
    private float sprintMultiplier = 1f;
    void Start()
    {
        Debug.Log("game start");
    }

    // Update is called once per frame
    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;
        Vector3 direction = Vector3.zero;

        if (keyboard.wKey.isPressed)
            direction += Vector3.forward;
        if (keyboard.sKey.isPressed)
            direction += Vector3.back;
        if (keyboard.aKey.isPressed)
            direction += Vector3.left;
        if (keyboard.dKey.isPressed)
            direction += Vector3.right;

        float currentSpeed = speed;
        if (keyboard.leftShiftKey.isPressed)
            currentSpeed*=sprintMultiplier;

        direction = direction.normalized;
        transform.position += direction * currentSpeed * Time.deltaTime;

    }
}
