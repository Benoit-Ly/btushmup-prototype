using UnityEngine.Assertions;
using UnityEngine;

namespace BTUSHMUP
{
	public class EnemyBullet : MonoBehaviour
	{
		[SerializeField]
		private float m_MoveSpeed = 10f;
		public float MoveSpeed
		{
			get { return m_MoveSpeed; }
			set { m_MoveSpeed = value; }
		}

		private Vector2 m_MoveDirection = Vector2.left;
		public Vector2 MoveDirection
		{
			get { return m_MoveDirection; }
			set { m_MoveDirection = value; }
		}

		// Components
		Rigidbody2D m_Rigidbody;

		private void Awake()
		{
			m_Rigidbody = GetComponent<Rigidbody2D>();

			Assert.IsNotNull(m_Rigidbody);
		}

		private void Start()
		{
			m_Rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
		}

		public void SetDirection(Vector2 newDirection)
		{
			m_MoveDirection = newDirection;
		}

		private void FixedUpdate()
		{
			Vector2 newPosition = transform.position;

			newPosition += m_MoveDirection * m_MoveSpeed * Time.fixedDeltaTime;

			m_Rigidbody.MovePosition(newPosition);
		}

		void OnTriggerEnter2D(Collider2D collision)
		{
			Debug.Log("EnemyBullet collided with " + collision.gameObject.name);

			if (collision.CompareTag("Player"))
			{
				collision.GetComponent<PlayerJet>().TakeDamage();
				gameObject.SetActive(false);
			}
		}

		private void OnBecameInvisible()
		{
			gameObject.SetActive(false);
		}
	}
}
