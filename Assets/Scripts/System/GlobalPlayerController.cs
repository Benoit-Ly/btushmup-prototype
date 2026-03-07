using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
    public class GlobalPlayerController : MonoBehaviour
    {
        // Singleton instance
        private static GlobalPlayerController p_Instance = null;
        public static GlobalPlayerController Instance { get { return p_Instance; } }

        // Current player state (SHMUP or BTU)
        private PlayerState m_CurrentPlayerState = PlayerState.SHMUP;

        // Input
        private Rewired.Player m_PlayerInput;
        private Rewired.Player.ControllerHelper.MapHelper m_MapHelper;

        private bool m_BTUPhaseExists = false;
        public bool BTUPhaseExists
        {
            get { return m_BTUPhaseExists; }
            set { m_BTUPhaseExists = value; }
        }

        private void Awake()
        {
            if (GlobalPlayerController.Instance != null)
            {
                Debug.LogError("Multiple instances of GlobalPlayerController detected! Destroying duplicate.");
                Destroy(gameObject);
                return;
            }

            p_Instance = this;

            m_PlayerInput = Rewired.ReInput.players.GetPlayer(0);
            m_MapHelper = m_PlayerInput.controllers.maps;

            Assert.IsNotNull(m_PlayerInput);
        }

        // Update is called once per frame
        void Update()
        {
            if (m_PlayerInput.GetButtonDown("SwitchWindow"))
            {
                SwapPhase();
            }
        }

        private void SwapPhase()
        {
            if (!m_BTUPhaseExists)
            {
                return;
            }

            if (m_CurrentPlayerState == PlayerState.SHMUP)
            {
                m_CurrentPlayerState = PlayerState.BTU;
                m_MapHelper.SetMapsEnabled(false, 1);
                m_MapHelper.SetMapsEnabled(true, 2);
            }
            else
            {
                m_CurrentPlayerState = PlayerState.SHMUP;
                m_MapHelper.SetMapsEnabled(true, 1);
                m_MapHelper.SetMapsEnabled(false, 2);
            }

            CameraManager.Instance.SwitchCameraFocus(m_CurrentPlayerState);
        }
        
        public void SetPhase(PlayerState newState)
        {
            m_CurrentPlayerState = newState;

            bool mapEnabled = (m_CurrentPlayerState == PlayerState.BTU);
            m_MapHelper.SetMapsEnabled(!mapEnabled, 1);
            m_MapHelper.SetMapsEnabled(mapEnabled, 2);

            CameraManager.Instance.SwitchCameraFocus(m_CurrentPlayerState);
        }
    }
}