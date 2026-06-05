using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    public float sensitivity = 0.2f;
    public float verticalLimit = 60f;

    private float rotX = 0f;
    private float rotY = 0f;

    void Start()
    {
        Vector3 euler = transform.eulerAngles;
        rotX = euler.y;
        rotY = euler.x;
    }

    void Update()
    {
        // Touch (móvil)
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                rotX += t.deltaPosition.x * sensitivity;
                rotY -= t.deltaPosition.y * sensitivity;
                rotY = Mathf.Clamp(rotY, -verticalLimit, verticalLimit);
                transform.rotation = Quaternion.Euler(rotY, rotX, 0f);
            }
        }

        // Mouse (editor de Unity)
        if (Input.GetMouseButton(0))
        {
            rotX += Input.GetAxis("Mouse X") * sensitivity * 10f;
            rotY -= Input.GetAxis("Mouse Y") * sensitivity * 10f;
            rotY = Mathf.Clamp(rotY, -verticalLimit, verticalLimit);
            transform.rotation = Quaternion.Euler(rotY, rotX, 0f);
        }
    }
}