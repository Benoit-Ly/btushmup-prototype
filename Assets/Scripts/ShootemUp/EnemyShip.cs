using UnityEngine;

namespace BTUSHMUP
{
	public class EnemyShip : MonoBehaviour
	{
		public void TakeDamage()
		{
			Destroy(gameObject);
		}

		private void OnBecameInvisible()
		{
			Destroy(gameObject);
		}
	}
}
