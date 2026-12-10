using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FrozenCameraFollow : MonoBehaviour
{
    public Transform target;
    public SpriteRenderer backdrop;
    public float cameraSpeed = 9f;
    public float verticalFollowSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 320f, -10f);
    public float targetZoom = 1900f;
    public float zoomSpeed = 280f;
    public float minZoom = 1600f;
    public float maxZoom = 2300f;

    private Camera view;

    void Start()
    {
        view = GetComponent<Camera>();
        view.orthographic = true;
        UpdateZoom();
        if (target != null) transform.position = ClampToBackdrop(target.position + offset);
    }

    void LateUpdate()
    {
        if (target == null || Time.timeScale <= 0) return;
        targetZoom = Mathf.Clamp(targetZoom - Input.GetAxis("Mouse ScrollWheel") * zoomSpeed, minZoom, maxZoom);
        UpdateZoom();
        Vector3 desired = ClampToBackdrop(target.position + offset);
        Vector3 position = transform.position;
        position.x = Mathf.Lerp(position.x, desired.x, 1f - Mathf.Exp(-cameraSpeed * Time.deltaTime));
        position.y = Mathf.Lerp(position.y, desired.y, 1f - Mathf.Exp(-verticalFollowSpeed * Time.deltaTime));
        position.z = desired.z;
        transform.position = ClampToBackdrop(position);
    }

    void UpdateZoom()
    {
        float limit = targetZoom;
        if (backdrop != null)
        {
            Vector3 extent = backdrop.bounds.extents;
            limit = Mathf.Min(limit, extent.y, extent.x / view.aspect);
        }
        view.orthographicSize = limit;
    }

    Vector3 ClampToBackdrop(Vector3 position)
    {
        if (backdrop == null) return position;
        Bounds bounds = backdrop.bounds;
        float height = view.orthographicSize;
        float width = height * view.aspect;
        position.x = Mathf.Clamp(position.x, bounds.min.x + width, bounds.max.x - width);
        position.y = Mathf.Clamp(position.y, bounds.min.y + height, bounds.max.y - height);
        return position;
    }
}
