using UnityEngine;

public class Spin : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Speed of rotation in degrees per second for each axis (X, Y, Z)")]
    public Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);

    [Tooltip("Rotate around the object's own axis (Self) or the world's axis (World)")]
    public Space rotationSpace = Space.Self;

    void Update()
    {
        // Multiply by Time.deltaTime so the spin speed is smooth and independent of frame rate
        transform.Rotate(rotationSpeed * Time.deltaTime, rotationSpace);
    }
}