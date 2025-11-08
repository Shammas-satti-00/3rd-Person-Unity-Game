using UnityEngine;

namespace UnityChan
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Camera Settings")]
        public float smooth = 3f;
        public float followDistance = 2.5f;
        public float height = 1.6f;

        [Header("Mouse Control")]
        public float mouseSensitivity = 2f;
        public float rotationSpeed = 3f;
        public float minY = -40f;
        public float maxY = 60f;

        private Transform player;
        private Vector3 offset;
        private float yaw;
        private float pitch;

        private bool initialized = false;

        void Start()
        {
            Debug.Log("[Camera] Initializing ThirdPersonCamera...");

            // Try to find player by tag or name
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj == null)
            {
                playerObj = GameObject.Find("unitychan");
                if (playerObj == null)
                {
                    Debug.LogError("[Camera] Could not find player in scene! Please tag your character as 'Player'.");
                    return;
                }
            }

            player = playerObj.transform;
            initialized = true;

            // Initialize rotation
            Vector3 angles = transform.eulerAngles;
            yaw = angles.y;
            pitch = angles.x;

            // Initial camera offset behind player
            offset = new Vector3(0, height, -followDistance);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Debug.Log("[Camera] Camera successfully initialized and tracking player: " + player.name);
        }

        void LateUpdate()
        {
            if (!initialized) return;

            HandleMouseRotation();

            // Calculate desired position behind the player
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 desiredPos = player.position + rotation * offset;

            // Smoothly move to position
            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * smooth);
            transform.LookAt(player.position + Vector3.up * height * 0.5f);

            Debug.Log($"[Camera] Following {player.name} at pos {transform.position}");
        }

        void HandleMouseRotation()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            yaw += mouseX * rotationSpeed;
            pitch -= mouseY * rotationSpeed;
            pitch = Mathf.Clamp(pitch, minY, maxY);

            Debug.Log($"[Camera] Mouse Rotating - Pitch:{pitch:F2}, Yaw:{yaw:F2}");
        }
    }
}
