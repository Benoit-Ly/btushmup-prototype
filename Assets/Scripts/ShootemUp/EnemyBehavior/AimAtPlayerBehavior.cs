using UnityEngine;

namespace BTUSHMUP
{
    public class AimAtPlayerBehavior : MonoBehaviour
    {
        [SerializeField]
        float m_BulletSpeed = 10f;
        [SerializeField]
        float m_ShootInterval = 1f;
        float m_ShootTimer = 0f;

        [SerializeField]
        BulletPool m_BulletPool;

        PlayerJet m_Target;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            m_Target = GameObject.FindFirstObjectByType<PlayerJet>();
        }

        // Update is called once per frame
        void Update()
        {
            if (m_Target != null && m_Target.gameObject.activeSelf)
            {
                if (m_ShootTimer >= m_ShootInterval)
                {
                    Vector2 aimDirection = (m_Target.transform.position - transform.position).normalized;

                    m_BulletPool.SpawnEnemyBullet(transform.position, aimDirection, m_BulletSpeed);

                    m_ShootTimer = 0f;
                }
                else
                {
                    m_ShootTimer += Time.deltaTime;
                }
            }
        }
    }
}