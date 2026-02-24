using UnityEngine;
using UnityEngine.Assertions;
using System.Collections;

namespace BTUSHMUP
{
    public class PlayerJet : MonoBehaviour
    {
        [SerializeField]
        Transform m_BulletSpawnPoint;

        [SerializeField]
        BulletPool m_BulletPool;

        [SerializeField]
        float m_FlightSpeed = 10f;

        [SerializeField]
        float m_BulletInterval = 10f;
        float m_CurrentBulletCooldown = 0f;

        // iFrames
        bool m_Invulnerable = false;
        [SerializeField]
        float m_InvulnerabilityDuration = 3f;
        float m_InvulnerabilityTimer = 0f;
        [SerializeField]
        float m_InvulnerabilityBlinkInterval = 0.25f;
        float m_InvulnerabilityBlinkTimer = 0f;

        // Input
        Rewired.Player m_PlayerInput;
        Vector2 m_MoveAxis;

        // Components
        Rigidbody2D m_Rigidbody;
        SpriteRenderer m_SpriteRenderer;

        private void Awake()
        {
            m_PlayerInput = Rewired.ReInput.players.GetPlayer(0);

            m_Rigidbody = GetComponent<Rigidbody2D>();
            m_SpriteRenderer = GetComponent<SpriteRenderer>();

            Assert.IsNotNull(m_BulletPool);
            Assert.IsNotNull(m_PlayerInput);
            Assert.IsNotNull(m_Rigidbody);
            Assert.IsNotNull(m_SpriteRenderer);
            Assert.IsNotNull(m_BulletSpawnPoint);
        }

        private void Start()
        {
            m_Rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        // Update is called once per frame
        void Update()
        {
            UpdateInput();

            if (m_Invulnerable)
            {
                UpdateInvulnerability();
            }
        }

        void UpdateInput()
        {
            // Movement input
            m_MoveAxis = m_PlayerInput.GetAxis2D("STU_MoveX", "STU_MoveY");

            if (m_MoveAxis.sqrMagnitude > 1f)
            {
                m_MoveAxis.Normalize();
            }

            // Shooting input
            if (m_CurrentBulletCooldown <= 0f && m_PlayerInput.GetButton("STU_Shoot"))
            {
                Shoot();
                m_CurrentBulletCooldown = m_BulletInterval;
            }
            else if (m_CurrentBulletCooldown > 0f)
            {
                // 1000f is used to convert from seconds to milliseconds, since the cooldown is in milliseconds
                m_CurrentBulletCooldown -= Time.deltaTime * 1000f;
            }
        }

        void UpdateInvulnerability()
        {
            if (m_InvulnerabilityBlinkTimer >= m_InvulnerabilityBlinkInterval)
            {
                m_SpriteRenderer.enabled = !m_SpriteRenderer.enabled;
                m_InvulnerabilityBlinkTimer = 0f;
            }
            else
            {
                m_InvulnerabilityBlinkTimer += Time.deltaTime;
            }

            if (m_InvulnerabilityTimer >= m_InvulnerabilityDuration)
            {
                m_SpriteRenderer.enabled = true;
                m_Invulnerable = false;
            }
            else
            {
                m_InvulnerabilityTimer += Time.deltaTime;
            }
        }

        private void FixedUpdate()
        {
            Vector2 newVelocity;

            newVelocity.x = m_MoveAxis.x * m_FlightSpeed;
            newVelocity.y = m_MoveAxis.y * m_FlightSpeed;

            m_Rigidbody.linearVelocity = newVelocity;
        }

        void Shoot()
        {
            m_BulletPool.SpawnPlayerBullet(m_BulletSpawnPoint.position);
        }

        public void TakeDamage()
        {
            if (!m_Invulnerable)
            {
                gameObject.SetActive(false);
                GameManager.Instance.NotifyJetDeath(this);
            }
        }

        public void EnableInvulnerabilityFrames()
        {
            m_InvulnerabilityTimer = 0f;
            m_Invulnerable = true;
        }
    }
}