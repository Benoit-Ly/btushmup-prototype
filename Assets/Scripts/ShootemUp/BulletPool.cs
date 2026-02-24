using UnityEngine;
using System.Collections.Generic;


namespace BTUSHMUP
{
	[CreateAssetMenu(fileName = "BulletPool", menuName = "Scriptable Objects/Bullet Pool")]
	public class BulletPool : ObjectPool
	{

		[SerializeField] PlayerBullet m_PlayerBulletPrefab;
		[SerializeField] EnemyBullet m_EnemyBulletPrefab;

		List<PlayerBullet> m_PlayerBullets;
		List<EnemyBullet> m_EnemyBullets;

		public override void Initialize(Transform parent)
		{
			base.Initialize(parent);

			m_PlayerBullets = new List<PlayerBullet>();
			m_EnemyBullets = new List<EnemyBullet>();
		}

		public override void ClearPool()
		{
			m_PlayerBullets.Clear();
			m_EnemyBullets.Clear();
		}

		PlayerBullet GetAvailablePlayerBullet()
		{
			foreach (PlayerBullet bullet in m_PlayerBullets)
			{
				if (!bullet.gameObject.activeSelf)
				{
					return bullet;
				}
			}

			return null;
		}

		EnemyBullet GetAvailableEnemyBullet()
		{
			foreach (EnemyBullet bullet in m_EnemyBullets)
			{
				if (!bullet.gameObject.activeSelf)
				{
					return bullet;
				}
			}

			return null;
		}

		public void SpawnPlayerBullet(Vector2 position)
		{
			PlayerBullet bullet = GetAvailablePlayerBullet();

			// If no bullet is available in the pool, create a new one
			if (bullet)
			{
				bullet.ResetLifetime();
				bullet.transform.position = position;
				bullet.gameObject.SetActive(true);
			}
			else
			{
				bullet = Instantiate<PlayerBullet>(m_PlayerBulletPrefab, position, Quaternion.identity, m_ParentTransform);
				m_PlayerBullets.Add(bullet);
			}
		}

		public void SpawnEnemyBullet(Vector2 position, Vector2 direction, float Speed)
		{
			EnemyBullet bullet = GetAvailableEnemyBullet();

			// If no bullet is available in the pool, create a new one
			if (bullet)
			{
				bullet.transform.position = position;
				bullet.gameObject.SetActive(true);
			}
			else
			{
				bullet = Instantiate<EnemyBullet>(m_EnemyBulletPrefab, position, Quaternion.identity, m_ParentTransform);
				m_EnemyBullets.Add(bullet);
			}

			bullet.MoveSpeed = Speed;
			bullet.SetDirection(direction);
		}
	}
}
