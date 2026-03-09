using MoreMountains.CorgiEngine;
using MoreMountains.Tools;
using System.Collections;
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

        private int m_NumObjectivesInArea = 0;
        private int m_NumObjectivesCompletedInArea = 0;

        private void BringBoundsToGameObjectPosition()
        {
            m_AreaBounds.center = transform.position;
        }

        private void Awake()
        {
            Assert.IsFalse(m_AreaBounds.extents.AlmostZero(), "m_AreaBounds.extents is Zero in " + gameObject.name);
        }

        public void RegisterAreaObjective()
        {
            m_NumObjectivesInArea++;
        }

        public void NotifyObjectiveCompleted()
        {
            m_NumObjectivesCompletedInArea++;
            if (m_NumObjectivesCompletedInArea >= m_NumObjectivesInArea)
            {
                // All objectives in the area are completed, trigger any necessary events or transitions here
                Debug.Log("All objectives in the BTU area are completed!");

                GlobalPlayerController.Instance.BTUPhaseExists = false;
                GlobalPlayerController.Instance.SetPhase(PlayerState.SHMUP);
                CameraManager.Instance.DisableBTUCamera();
                StartCoroutine(DelayDisableArea());
            }
        }

        private void OnEnable()
        {
            LevelManager.Instance.LevelBounds = m_AreaBounds;
            CameraManager.Instance.EnableBTUCameraAtPosition(transform.position);
            GlobalPlayerController.Instance.BTUPhaseExists = true;
            GlobalPlayerController.Instance.SetPhase(PlayerState.BTU);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(m_AreaBounds.center, m_AreaBounds.size);
        }

        IEnumerator DelayDisableArea()
        {
            yield return new WaitForSeconds(1.5f);
            gameObject.SetActive(false);
        }
    }
}