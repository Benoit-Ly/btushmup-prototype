using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
    public class CharacterHurtbox : MonoBehaviour
    {
        // Frame Data object reference
        [SerializeField] private CharacterFrameData m_FrameData;

        // Components
        BoxCollider2D m_Collider;

        // Events
        [SerializeField] private UnityEvent OnHit;

        private void Awake()
        {
            m_Collider = GetComponent<BoxCollider2D>();

            Assert.IsNotNull(m_Collider);
            Assert.IsNotNull(m_FrameData);
        }

        private void Update()
        {
            CharacterFrameData.HurtBoxData scaledHurtBox = m_FrameData.GetHurtBoxInWorldTransform();
            m_Collider.offset = transform.InverseTransformPoint(scaledHurtBox.Position);
            m_Collider.size = transform.InverseTransformVector(scaledHurtBox.Size);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            OnHit.Invoke();
        }
    }
}