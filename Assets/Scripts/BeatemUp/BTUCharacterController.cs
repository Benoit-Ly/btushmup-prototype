using NUnit.Framework;
using System.Collections;
using UnityEngine;

namespace BTUSHMUP
{
    public class BTUCharacterController : MonoBehaviour
    {
        [SerializeField]
        private Animator m_Animator;
        public Animator Animator
        {
            get { return m_Animator; }
        }

        // Freeze Frames
        private float m_FreezeFrameDuration = 0f;
        private float m_AnimatorSpeedBeforeFreeze = 1f;

        private void Awake()
        {
            Assert.IsNotNull(m_Animator, "Animator component is not assigned to " + gameObject.name);
        }

        private void Update()
        {
            UpdateFreezeFrames();
        }

        private void UpdateFreezeFrames()
        {
            if (m_FreezeFrameDuration > 0f)
            {
                m_FreezeFrameDuration -= Time.deltaTime;

                if (m_FreezeFrameDuration <= 0f)
                {
                    m_Animator.speed = m_AnimatorSpeedBeforeFreeze;
                    m_AnimatorSpeedBeforeFreeze = 0f;
                }
            }
        }

        public void TriggerFreezeFrames(float duration)
        {
            if (duration <= 0f)
            {
                return;
            }

            if (m_FreezeFrameDuration <= 0f)
            {
                m_AnimatorSpeedBeforeFreeze = m_Animator.speed;
                m_Animator.speed = 0f;
            }

            m_FreezeFrameDuration = duration / 1000f;
        }

        public bool IsInFreezeFrames()
        {
            return m_FreezeFrameDuration > 0f;
        }
    }
}