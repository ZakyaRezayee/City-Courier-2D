
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 180f;

    [Header("City Boundaries")]
    [SerializeField] private float minX = -75f;
    [SerializeField] private float maxX = 75f;
    [SerializeField] private float minY = -50f;
    [SerializeField] private float maxY = 50f;
    private void Update()
    {
        float drive = 0f;
        float turn = 0f;

        if (Keyboard.current.wKey.isPressed)
            drive = 1f;

        if (Keyboard.current.sKey.isPressed)
            drive = -1f;

        if (Keyboard.current.aKey.isPressed)
            turn = 1f;

        if (Keyboard.current.dKey.isPressed)
            turn = -1f;

        transform.Rotate(
            0f,
            0f,
            turn * turnSpeed * Time.deltaTime
        );

        transform.Translate(
            Vector3.up * drive * moveSpeed * Time.deltaTime,
            Space.Self
        );

        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        transform.position = position;
    }
}
