using UnityEngine;

namespace UnityChan
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(Rigidbody))]
    public class UnityChanControlScriptWithRgidBody : MonoBehaviour
    {
        [Header("Animation Settings")]
        public float animSpeed = 1.5f;
        public bool useCurves = true;
        public float useCurvesHeight = 0.5f;

        [Header("Movement Settings")]
        public float moveSpeed = 5.0f;
        public float rotateSpeed = 10.0f;
        public float jumpPower = 3.0f;

        [Header("Mouse Settings")]
        public float mouseSensitivity = 2.0f; // Mouse rotation sensitivity

        private CapsuleCollider col;
        private Rigidbody rb;
        private Animator anim;
        private AnimatorStateInfo currentBaseState;
        private float orgColHeight;
        private Vector3 orgColCenter;

        private Transform cam; // main camera reference
        private float mouseYaw = 0f; // accumulated horizontal mouse rotation

        static int idleState = Animator.StringToHash("Base Layer.Idle");
        static int locoState = Animator.StringToHash("Base Layer.Locomotion");
        static int jumpState = Animator.StringToHash("Base Layer.Jump");
        static int restState = Animator.StringToHash("Base Layer.Rest");

        void Start()
        {
            anim = GetComponent<Animator>();
            col = GetComponent<CapsuleCollider>();
            rb = GetComponent<Rigidbody>();
            cam = Camera.main.transform; // find main camera

            orgColHeight = col.height;
            orgColCenter = col.center;

            // Initialize mouse yaw from current rotation
            mouseYaw = transform.eulerAngles.y;

            Debug.Log("[Init] UnityChan Controller Ready (Camera-relative movement + Mouse rotation enabled)");
        }

        void FixedUpdate()
        {
            float h = Input.GetAxis("Horizontal"); // A/D
            float v = Input.GetAxis("Vertical");   // W/S

            // --- MOUSE ROTATION ---
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            mouseYaw += mouseX; // accumulate horizontal rotation

            // Apply rotation to player
            Quaternion playerRotation = Quaternion.Euler(0f, mouseYaw, 0f);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, playerRotation, rotateSpeed * Time.fixedDeltaTime));

            // --- MOVEMENT ---
            // movement based on player's facing direction
            Vector3 moveDir = (v * transform.forward + h * transform.right).normalized;

            anim.SetFloat("Speed", moveDir.magnitude);
            anim.speed = animSpeed;
            currentBaseState = anim.GetCurrentAnimatorStateInfo(0);
            rb.useGravity = true;

            if (moveDir.magnitude > 0.1f)
            {
                Vector3 targetPos = rb.position + moveDir * moveSpeed * Time.fixedDeltaTime;
                rb.MovePosition(targetPos);

                Debug.Log($"[Move] H:{h:F2} V:{v:F2} MouseYaw:{mouseYaw:F2}");
            }

            // --- JUMP ---
            if (Input.GetButtonDown("Jump"))
            {
                if (currentBaseState.fullPathHash == locoState && !anim.IsInTransition(0))
                {
                    rb.AddForce(Vector3.up * jumpPower, ForceMode.VelocityChange);
                    anim.SetBool("Jump", true);
                    Debug.Log("[Jump] Player jumped!");
                }
            }

            // --- ANIMATOR STATE HANDLING ---
            if (currentBaseState.fullPathHash == locoState)
            {
                if (useCurves) ResetCollider();
            }
            else if (currentBaseState.fullPathHash == jumpState)
            {
                if (!anim.IsInTransition(0))
                {
                    float jumpHeight = anim.GetFloat("JumpHeight");
                    float gravityControl = anim.GetFloat("GravityControl");
                    if (gravityControl > 0) rb.useGravity = false;

                    Ray ray = new Ray(transform.position + Vector3.up, -Vector3.up);
                    if (Physics.Raycast(ray, out RaycastHit hitInfo))
                    {
                        if (hitInfo.distance > useCurvesHeight)
                        {
                            col.height = orgColHeight - jumpHeight;
                            col.center = new Vector3(0, orgColCenter.y + jumpHeight, 0);
                        }
                        else ResetCollider();
                    }
                    anim.SetBool("Jump", false);
                }
            }
            else if (currentBaseState.fullPathHash == idleState)
            {
                if (useCurves) ResetCollider();
                if (Input.GetButtonDown("Jump"))
                {
                    anim.SetBool("Rest", true);
                    Debug.Log("[State] Idle → Rest");
                }
            }
            else if (currentBaseState.fullPathHash == restState)
            {
                if (!anim.IsInTransition(0))
                {
                    anim.SetBool("Rest", false);
                    Debug.Log("[State] Rest → Idle");
                }
            }
        }

        void ResetCollider()
        {
            col.height = orgColHeight;
            col.center = orgColCenter;
        }
    }
}
