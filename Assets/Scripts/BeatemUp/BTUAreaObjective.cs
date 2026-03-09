using UnityEngine;
using UnityEngine.Events;

namespace BTUSHMUP
{
    public abstract class BTUAreaObjective : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent OnObjectiveCompleted;

        protected void CompleteObjective()
        {
            OnObjectiveCompleted.Invoke();
        }
    }
}