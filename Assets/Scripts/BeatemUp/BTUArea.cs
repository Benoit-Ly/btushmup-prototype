using MoreMountains.CorgiEngine;
using MoreMountains.Tools;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
    public class BTUArea : MonoBehaviour
    {
        // Level boundaries
        [SerializeField] private Bounds m_AreaBounds;
        public Bounds AreaBounds { get { return m_AreaBounds; } }

        [MMInspectorButton("BringBoundsToGameObjectPosition")]
        public bool BringBoundsButton;

        private void BringBoundsToGameObjectPosition()
        {
            m_AreaBounds.center = transform.position;
        }

        private void Awake()
        {
            Assert.IsFalse(m_AreaBounds.extents.AlmostZero(), "m_AreaBounds.extents is Zero in " + gameObject.name);
        }

        private void OnEnable()
        {
            LevelManager.Instance.LevelBounds = m_AreaBounds;
            CameraManager.Instance.EnableBTUCameraAtPosition(transform.position);
            GlobalPlayerController.Instance.BTUPhaseExists = true;
            GlobalPlayerController.Instance.SetPhase(PlayerState.BTU);
        }

        private void OnDisable()
        {
            GlobalPlayerController.Instance.BTUPhaseExists = false;
            GlobalPlayerController.Instance.SetPhase(PlayerState.SHMUP);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(m_AreaBounds.center, m_AreaBounds.size);
        }
    }
}