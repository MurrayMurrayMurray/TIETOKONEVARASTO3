using UnityEngine;

public class FloatAndRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Rotation speed in degrees per second around the Y axis.")]
    [SerializeField] private float rotationSpeed = 50f;

    [Header("Floating Settings")]
    [Tooltip("How high and low the object floats from its starting position.")]
    [SerializeField] private float floatAmplitude = 0.25f;

    [Tooltip("How fast the object completes a full up-and-down cycle.")]
    [SerializeField] private float floatFrequency = 1f;

    private Vector3 startPosition;

    private void Start()
    {
        // Record the initial position so the object floats relative to where you placed it
        startPosition = transform.position;
    }

    private void Update()
    {
        // 1. Rotate smoothly around the Y axis
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);

        // 2. Float smoothly up and down using a sine wave
        float newY = startPosition.y + Mathf.Sin(Time.time * floatFrequency * Mathf.PI * 2f) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}