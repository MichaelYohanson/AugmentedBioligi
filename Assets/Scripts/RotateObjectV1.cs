using UnityEngine;

public class RotateObjectV1 : MonoBehaviour
{
    public GameObject objectRotate;

    public float rotateSpeed = 50f;
    bool rotateStatus = false;

    public void Rotasi()
    {
        rotateStatus = !rotateStatus;  // Cleaner toggle
    }

    void Update()
    {
        if (rotateStatus && objectRotate != null)
        {
            objectRotate.transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        }
    }
}
