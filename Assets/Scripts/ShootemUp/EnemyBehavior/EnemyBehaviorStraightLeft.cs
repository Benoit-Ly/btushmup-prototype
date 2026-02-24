using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
	public class EnemyBehaviorStraightLeft : MonoBehaviour
	{
		[SerializeField]
		float m_Speed = 50f;

		// Component
		Rigidbody2D m_RigidBody;

		private void Awake()
		{
			m_RigidBody = GetComponent<Rigidbody2D>();

			Assert.IsNotNull(m_RigidBody);
		}

		private void Start()
		{
			m_RigidBody.interpolation = RigidbodyInterpolation2D.Interpolate;
		}

		private void FixedUpdate()
		{
			Vector2 newVelocity;

			newVelocity.x = -m_Speed;
			newVelocity.y = 0f;

			m_RigidBody.linearVelocity = newVelocity;
		}
	}
}
