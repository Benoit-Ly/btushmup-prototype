using UnityEngine;

namespace BTUSHMUP
{
	public class ObjectPool : ScriptableObject
	{
		protected Transform m_ParentTransform;
		public virtual void Initialize(Transform parent)
		{
			m_ParentTransform = parent;
		}

		public virtual void ClearPool()
		{

		}
	}
}
