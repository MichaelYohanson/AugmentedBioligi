using UnityEngine;

public class AutoRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    public Vector3 rotationSpeed = new Vector3(0, 30, 0); // putar 30 derajat/detik ke sumbu Y
    public bool worldSpace = false; // false = rotate local, true = rotate global

    void Update()
    {
        if (worldSpace)
            transform.Rotate(rotationSpeed * Time.deltaTime, Space.World);
        else
            transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);
    }
}
