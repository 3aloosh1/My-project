using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        public Transform Target;
        public float CameraSpeed = 6f;
        public float minX = -.8f, maxX = 70.35f;
        public float minY = .55f, maxY = 1.65f;
        public Transform parallaxBackdrop;
        [Range(0, 1)] public float parallaxAmount = .39f;

        private Camera view;
        private Vector3 backdropOrigin;

        private void Awake()
        {
            view = GetComponent<Camera>();
            if (parallaxBackdrop) backdropOrigin = parallaxBackdrop.position;
        }

        private void LateUpdate()
        {
            if (Target) Follow(Target.position, false);
        }

        public void Snap(Vector2 playerPosition) => Follow(playerPosition, true);

        private void Follow(Vector2 player, bool snap)
        {
            float halfWidth = view.orthographicSize * view.aspect;
            float middle = (minX + maxX) * .5f;
            float left = Mathf.Min(minX + halfWidth, middle);
            float right = Mathf.Max(maxX - halfWidth, middle);
            float x = Mathf.Clamp(player.x + 1.4f, left, right);
            float y = Mathf.Clamp(.95f + player.y * .2f, minY, maxY);
            Vector3 destination = new Vector3(x, y, transform.position.z);
            transform.position = snap ? destination :
                Vector3.Lerp(transform.position, destination, 1 - Mathf.Exp(-CameraSpeed * Time.deltaTime));

            if (parallaxBackdrop)
                parallaxBackdrop.position = backdropOrigin + Vector3.right * ((transform.position.x - 34) * parallaxAmount);
        }
    }
}
