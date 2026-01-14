using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public float dragSpeed = 0.02f;

    public float zoomSpeed = 200f;
    public float minFOV = 20f;
    public float maxFOV = 60f;

    private Vector3 lastMousePosition;
    private bool isDragging;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        // Drag
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePosition = Input.mousePosition;
            isDragging = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;

            Vector3 move =
                -transform.right * delta.x +
                -transform.forward * delta.y;

            move.y = 0;
            transform.position += move * dragSpeed;

            lastMousePosition = Input.mousePosition;
        }

        // Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            cam.fieldOfView -= scroll * zoomSpeed * Time.deltaTime;
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, minFOV, maxFOV);
        }
    }
}
