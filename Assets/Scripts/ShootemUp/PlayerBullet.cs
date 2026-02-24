using UnityEngine;
using UnityEngine.Rendering;

namespace BTUSHMUP
{
	public class PlayerBullet : MonoBehaviour
	{
		[SerializeField]
		float m_Lifetime = 1f;
		float m_TimeEllapsed = 0f;

		[SerializeField]
		float m_TravelSpeed = 10f;

		Vector2 m_LastPosition;
		bool m_FirstUpdate = true;

		// Components
		Rigidbody2D m_RigidBody;

		private void Awake()
		{
			m_RigidBody = GetComponent<Rigidbody2D>();
		}

		private void Start()
		{
			m_RigidBody.interpolation = RigidbodyInterpolation2D.Interpolate;
		}

		// Update is called once per frame
		void Update()
		{
			m_TimeEllapsed += Time.deltaTime;

			if (m_TimeEllapsed >= m_Lifetime)
			{
				gameObject.SetActive(false);
			}
		}

		private void FixedUpdate()
		{
			m_RigidBody.linearVelocityX = m_TravelSpeed;

			if (!m_FirstUpdate)
			{
				RaycastHit2D raycastHit = Physics2D.Linecast(transform.position, m_LastPosition, LayerMask.GetMask("Enemy"));
				if (raycastHit.collider != null)
				{
					OnBulletHit(raycastHit.collider);
				}
			}
			else
			{
				m_FirstUpdate = false;
			}

			m_LastPosition = transform.position;
		}

		public void ResetLifetime()
		{
			m_TimeEllapsed = 0f;
		}

		void OnBulletHit(Collider2D other)
		{
			EnemyShip hitEnemy = other.GetComponent<EnemyShip>();
			if (hitEnemy != null)
			{
				hitEnemy.TakeDamage();
			}

			gameObject.SetActive(false);
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			OnBulletHit(collision);
		}

		private void OnBecameInvisible()
		{
			gameObject.SetActive(false);
		}
	}
}
