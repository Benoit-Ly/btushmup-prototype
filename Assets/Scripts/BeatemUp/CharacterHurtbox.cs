using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
    public class CharacterHurtbox : MonoBehaviour
    {
        // Owner
        [SerializeField] private BTUCharacterController m_Owner;
        public BTUCharacterController Owner
        {
            get { return m_Owner; }
        }

        // Frame Data object reference
        [SerializeField] private CharacterFrameData m_FrameData;

        // Components
        BoxCollider2D m_Collider;

        private void Awake()
        {
            m_Collider = GetComponent<BoxCollider2D>();

            Assert.IsNotNull(m_Owner, "Owner reference is missing.");
            Assert.IsNotNull(m_Collider, "BoxCollider2D component is missing.");
            Assert.IsNotNull(m_FrameData, "CharacterFrameData is not assigned.");
        }

        private void Update()
        {
            CharacterFrameData.HurtBoxData scaledHurtBox = m_FrameData.GetHurtBoxInWorldTransform();
            m_Collider.offset = transform.InverseTransformPoint(scaledHurtBox.Position);
            m_Collider.size = transform.InverseTransformVector(scaledHurtBox.Size);
        }
    }
}