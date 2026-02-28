using UnityEngine.Assertions;
using UnityEngine;
using System.Collections.Generic;

namespace BTUSHMUP
{
	public class ObjectPoolCleaner : MonoBehaviour
	{
		[SerializeField]
		List<ObjectPool> m_Pools;

		// Start is called once before the first execution of Update after the MonoBehaviour is created
		void Start()
		{
			foreach (ObjectPool pool in m_Pools)
			{
				pool.Initialize(transform);
			}
		}

		private void OnDestroy()
		{
			foreach(ObjectPool pool in m_Pools)
			{
				pool.ClearPool();
			}
		}
	}
}
