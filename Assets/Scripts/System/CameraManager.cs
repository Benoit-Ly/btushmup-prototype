using BTUSHMUP;
using MoreMountains.CorgiEngine;
using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
    public class CameraManager : MonoBehaviour
    {
        // Singleton instance
        private static CameraManager _instance = null;
        public static CameraManager Instance { get { return _instance; } }

        // Camera references
        [SerializeField] private Camera m_SHMUPCamera;
        [SerializeField] private Camera m_BTUCamera;

        // Follow targets
        [SerializeField] private Character m_TargetPlayerCharacter;
        [SerializeField] private CorgiController m_TargetPlayerController;

        // View heights
        private float m_FocusedHeight = 2f / 3f;
        private float m_SHMUPCurrentHeight;
        private float m_SHMUPTargetHeight;
        private float m_BTUCurrentHeight;
        private float m_BTUTargetHeight;

        // Viewport size
        private float m_SHMUPSize = 10f;
        private float m_BTUSize = 5f;
        private float m_SHMUPCurrentSize;
        private float m_SHMUPTargetSize;
        private float m_BTUCurrentSize;
        private float m_BTUTargetSize;

        private bool m_BTUCameraEnabled = false;

        // CameraTransition speed
        [SerializeField]
        private float m_TransitionSpeed = 2f;

        private void Awake()
        {
            if (CameraManager.Instance != null)
            {
                Debug.LogError("Multiple instances of CameraManager detected! Destroying duplicate.");
                Destroy(gameObject);
                return;
            }

            _instance = this;

            Assert.IsNotNull(m_SHMUPCamera);
            Assert.IsNotNull(m_BTUCamera);
            Assert.IsNotNull(m_TargetPlayerCharacter);
            Assert.IsNotNull(m_TargetPlayerController);
        }

        private void Start()
        {
            // Initialize camera heights
            Rect initialRect = m_SHMUPCamera.rect;
            float initialRectYPosition = (1f - m_FocusedHeight) / 2f; // Center the SHMUP camera vertically based on the focused height
            m_SHMUPCamera.rect = new Rect(initialRect.x, initialRectYPosition, initialRect.width, m_FocusedHeight);
            m_SHMUPCurrentHeight = m_FocusedHeight;
            m_SHMUPTargetHeight = m_FocusedHeight;
            m_SHMUPSize = m_SHMUPCamera.orthographicSize;
            m_SHMUPCurrentSize = m_SHMUPSize;
            m_SHMUPTargetSize = m_SHMUPSize;
            m_BTUCurrentHeight = 0f; // Start with BTU camera hidden
            m_BTUTargetHeight = 0f;
            m_BTUSize = m_BTUCamera.orthographicSize;
            m_BTUCurrentSize = 0f;
            m_BTUTargetSize = 0f;
            m_BTUCamera.orthographicSize = 0f;
        }

        private void LateUpdate()
        {
            // Smoothly transition camera heights
            m_SHMUPCurrentHeight = UpdateCameraLerp(m_SHMUPCurrentHeight, m_SHMUPTargetHeight);
            m_BTUCurrentHeight = UpdateCameraLerp(m_BTUCurrentHeight, m_BTUTargetHeight);

            m_SHMUPCurrentSize = UpdateCameraLerp(m_SHMUPCurrentSize, m_SHMUPTargetSize);
            m_BTUCurrentSize = UpdateCameraLerp(m_BTUCurrentSize, m_BTUTargetSize);

            // Make sure the BTU Camera pushes the SHMUP camera upwards when it appears
            float SHMUPCameraYPosition = Mathf.Max((1f - m_FocusedHeight) / 2f, m_BTUCurrentHeight);
            Rect newSHMUPRect = m_SHMUPCamera.rect;
            newSHMUPRect.y = SHMUPCameraYPosition;
            newSHMUPRect.height = m_SHMUPCurrentHeight;
            m_SHMUPCamera.rect = newSHMUPRect;
            m_SHMUPCamera.orthographicSize = m_SHMUPCurrentSize;

            Rect newBTURect = m_BTUCamera.rect;
            newBTURect.height = m_BTUCurrentHeight;
            m_BTUCamera.rect = newBTURect;
            m_BTUCamera.orthographicSize = m_BTUCurrentSize;
        }

        private float UpdateCameraLerp(float startValue, float targetValue)
        {
            if (Mathf.Approximately(startValue, targetValue))
                return targetValue;

            float returnValue = Mathf.Lerp(startValue, targetValue, Time.deltaTime * m_TransitionSpeed);
            float errorDiff = Mathf.Abs(targetValue - returnValue);

            if (errorDiff < 0.01f)
                return targetValue;

            return returnValue;
        }

        public void EnableBTUCameraAtPosition(Vector2 position)
        {
            m_BTUCamera.transform.position = new Vector3(position.x, position.y, m_BTUCamera.transform.position.z);
            m_BTUCamera.enabled = true;
            m_BTUCameraEnabled = true;

            m_BTUTargetHeight = m_FocusedHeight;
            m_SHMUPTargetHeight = 1f - m_FocusedHeight;
            m_BTUTargetSize = m_BTUSize;
            m_SHMUPTargetSize = m_SHMUPSize / 2f;

            CameraController BTUCameraController = m_BTUCamera.GetComponent<CameraController>();
            if (BTUCameraController != null)
            {
                BTUCameraController.Target = m_TargetPlayerCharacter.transform;
                BTUCameraController.TargetController = m_TargetPlayerController;
            }
            else
            {
                Debug.LogWarning("BTU Camera does not have a CameraController component!");
            }
        }

        public void DisableBTUCamera()
        {
            m_BTUTargetHeight = 0f;
            m_BTUTargetSize = 0f;
            m_SHMUPTargetHeight = m_FocusedHeight;
            m_BTUCameraEnabled = false;
        }

        public void SwitchCameraFocus(PlayerState newState)
        {
            switch(newState)
            {
                case PlayerState.SHMUP:
                    {
                        m_SHMUPTargetHeight = m_FocusedHeight;
                        m_SHMUPTargetSize = m_SHMUPSize;

                        if (m_BTUCameraEnabled)
                        {
                            m_BTUTargetHeight = 1 - m_FocusedHeight;
                            m_BTUTargetSize = m_BTUSize / 2f;
                        }
                            

                        break;
                    }
                case PlayerState.BTU:
                    m_SHMUPTargetHeight = 1 - m_FocusedHeight;
                    m_SHMUPTargetSize = m_SHMUPSize / 2f;
                    m_BTUTargetHeight = m_FocusedHeight;
                    m_BTUTargetSize = m_BTUSize;
                    break;

                default:
                    Debug.LogWarning("Unhandled PlayerState in SwitchCameraFocus: " + newState);
                    break;
            }
        }
    }
}