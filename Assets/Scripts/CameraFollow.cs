using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public BoxCollider2D bounds;

    private float minX, maxX, minY, maxY;
    private float camHalfWidth, camHalfHeight;

    void Start()
    {
        minX = bounds.bounds.min.x;
        maxX = bounds.bounds.max.x;
        minY = bounds.bounds.min.y;
        maxY = bounds.bounds.max.y;

        Camera cam = GetComponent<Camera>();
        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;
    }

    void LateUpdate()
    {
        float clampedX = Mathf.Clamp(target.position.x, minX + camHalfWidth, maxX - camHalfWidth);
        float clampedY = Mathf.Clamp(target.position.y, minY + camHalfHeight, maxY - camHalfHeight);

        transform.position = new Vector3(clampedX, clampedY, -10);
    }
}