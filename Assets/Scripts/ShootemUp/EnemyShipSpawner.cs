using UnityEngine;

namespace BTUSHMUP
{
	public class EnemyShipSpawner : MonoBehaviour
	{
		// Positions
		Vector2 m_SpawnPosition;

		[SerializeField]
		EnemyShip m_EnemyShipPrefab;

		[SerializeField]
		float m_SpawnCooldown = 1f;
		float m_CurrentSpawnTime = 0f;

		// Start is called once before the first execution of Update after the MonoBehaviour is created
		void Start()
		{
			float screenHeight = Camera.main.orthographicSize * 2f;
			float screenWidth = screenHeight * Screen.width / Screen.height;
			float halfScreenWidth = screenWidth / 2f;
			m_SpawnPosition.x = halfScreenWidth * 1.1f;
		}

		// Update is called once per frame
		void Update()
		{
			if (m_CurrentSpawnTime <= 0f)
			{
				float halfScreenHeight = Camera.main.orthographicSize;
				float screenHeight = halfScreenHeight * 2f;
				float screenWidth = screenHeight * Screen.width / Screen.height;
				float halfScreenWidth = screenWidth / 2f;
				float heightMargin = halfScreenWidth * 0.1f;

				m_SpawnPosition.y = Random.Range(-halfScreenHeight + heightMargin, halfScreenHeight - heightMargin);

				// TODO: Object pooling
				Instantiate<EnemyShip>(m_EnemyShipPrefab, m_SpawnPosition, m_EnemyShipPrefab.transform.rotation);
				m_CurrentSpawnTime = m_SpawnCooldown;
			}
			else
			{
				m_CurrentSpawnTime -= Time.deltaTime;
			}
		}
	}
}
