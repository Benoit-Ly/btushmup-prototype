using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
    public class SlingshotTarget : MonoBehaviour
    {
        [SerializeField]
        private BTUArea m_BTUArea;

        private bool m_IsTargeted = false;

        // Component references
        private SpriteRenderer m_SpriteRenderer;

        private void Awake()
        {
            m_SpriteRenderer = GetComponent<SpriteRenderer>();

            Assert.IsNotNull(m_SpriteRenderer);
            Assert.IsNotNull(m_BTUArea, "Slingshot target " + gameObject.name + " is missing a reference to a BTUArea.");
        }

        public void SetTargeted(bool targeted)
        {
            m_IsTargeted = targeted;
            // You can add visual feedback here, such as changing the color of the target
            m_SpriteRenderer.color = targeted ? Color.red : Color.white;
        }

        public void OnSlingshotHit()
        {
            if (m_BTUArea != null)
            {
                m_BTUArea.gameObject.SetActive(true);
                gameObject.SetActive(false);
            }
        }
    }
}