using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
    public class CharacterHitbox : MonoBehaviour
    {
        // Frame Data object reference
        [SerializeField] private CharacterFrameData m_FrameData;

        // Components
        BoxCollider2D m_Collider;

        private void Awake()
        {
            m_Collider = GetComponent<BoxCollider2D>();

            Assert.IsNotNull(m_Collider);
            Assert.IsNotNull(m_FrameData);
        }

        private void Update()
        {
            CharacterFrameData.HitBoxData scaledHitBox = m_FrameData.GetHitBoxInWorldTransform();
            m_Collider.enabled = scaledHitBox.IsActive;
            m_Collider.offset = transform.InverseTransformPoint(scaledHitBox.Position);
            m_Collider.size = transform.InverseTransformVector(scaledHitBox.Size);
        }
    }
}