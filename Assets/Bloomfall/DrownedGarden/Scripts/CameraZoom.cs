using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [RequireComponent(typeof(Camera))]
    public sealed class CameraZoom : MonoBehaviour
    {
        public float ZoomSpeed = 7f;
        public float minZoom = 4.5f, maxZoom = 7.4f;
        public float scrollSensitivity = 3f;

        private Camera view;
        private float targetZoom;

        private void Awake()
        {
            view = GetComponent<Camera>();
            targetZoom = Mathf.Clamp(view.orthographicSize, minZoom, maxZoom);
        }

        private void Update()
        {
            if (Time.timeScale == 0) return;
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            targetZoom = Mathf.Clamp(targetZoom - scroll * scrollSensitivity, minZoom, maxZoom);
            view.orthographicSize = Mathf.Lerp(view.orthographicSize, targetZoom, Time.deltaTime * ZoomSpeed);
        }
    }
}
