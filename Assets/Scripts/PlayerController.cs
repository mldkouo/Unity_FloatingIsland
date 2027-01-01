using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [Range(0f, 10f)]
    [SerializeField]
    private float speed = 5f;

    [Range(1f, 2f)]
    [SerializeField]
    private float sprintMultiplier = 1f;

    private Rigidbody rb;

    private Vector3 horizontalVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError($"脚本PlayerController未能获得刚体组件，请检查脚本挂载的对象。");
            enabled = false;
            return;
        }
    }

    void Update()
    {
        Vector3 direction = Vector3.zero;
        float currentSpeed;
        horizontalVelocity = direction;
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.wKey.isPressed)
            direction += Vector3.forward;
        if (keyboard.sKey.isPressed)
            direction += Vector3.back;
        if (keyboard.aKey.isPressed)
            direction += Vector3.left;
        if (keyboard.dKey.isPressed)
            direction += Vector3.right;

        currentSpeed = speed;

        if (keyboard.leftShiftKey.isPressed)
            currentSpeed *= sprintMultiplier;
        direction = direction.normalized;
        horizontalVelocity = direction * currentSpeed;
    }
    void FixedUpdate()
    {
        Vector3 newVelocity;
        newVelocity = new Vector3(0, rb.linearVelocity.y, 0) + horizontalVelocity;
        rb.linearVelocity = newVelocity;
    }
}
