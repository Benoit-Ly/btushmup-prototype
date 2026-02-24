using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
	public class BulletEmitter : MonoBehaviour
	{
		[SerializeField]
		private BulletPool m_BulletPool;
		[SerializeField]
		private GameObject m_BulletPrefab;
		[SerializeField]
		private float m_FireRate = 1f;
		private float m_FireInterval = 1f;
		private float m_CurrentTimer = 0f;

		[Serializable]
		struct BulletParameters
		{
			public float Angle;
			public float Speed;
		}

		[SerializeField]
		private List<BulletParameters> m_Bullets;

		void Awake()
		{
			Assert.IsNotNull(m_BulletPool);
		}

		// Start is called once before the first execution of Update after the MonoBehaviour is created
		void Start()
		{

		}

		// Update is called once per frame
		void FixedUpdate()
		{
			Shoot();
		}

		void Shoot()
		{
			if (m_CurrentTimer >= m_FireInterval)
			{
				foreach (BulletParameters bullet in m_Bullets)
				{
					Vector2 aimDirection = Quaternion.AngleAxis(bullet.Angle, transform.forward) * transform.up;

					m_BulletPool.SpawnEnemyBullet(transform.position, aimDirection, bullet.Speed);
				}

				m_CurrentTimer = 0f;
			}
			else
			{
				m_CurrentTimer += Time.fixedDeltaTime * m_FireRate;
			}
		}
	}
}
