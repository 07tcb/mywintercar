using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Sensitivity")]
    public float sensitivity = 50f;

    [Header("Yaw Target (optional)")]
    [Tooltip("Assign your Player (root) here. If left empty, the camera will yaw itself.")]
    public Transform yawTarget;

    [Header("Options")]
    public bool invertY = false;

    float pitchX = 0f;   // up/down
    float yawY = 0f;     // used only when yawTarget is not set

    void Start()
    {
        LockCursor();
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // Pitch (camera up/down)
        float ySign = invertY ? 1f : -1f;
        pitchX += mouseY * ySign;
        pitchX = Mathf.Clamp(pitchX, -90f, 90f);

        if (yawTarget != null)
        {
            // Classic setup: camera handles pitch, player handles yaw
            transform.localRotation = Quaternion.Euler(pitchX, 0f, 0f);
            yawTarget.Rotate(0f, mouseX, 0f);
        }
        else
        {
            // No yaw target? Yaw the camera too.
            yawY += mouseX;
            transform.localRotation = Quaternion.Euler(pitchX, yawY, 0f);
        }

        HandleCursorToggle();
    }

    void HandleCursorToggle()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
        }
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
