using UnityEngine;
using UnityEngine.Events;

namespace BTUSHMUP
{
    public class AttackAnimationsEventHandler : MonoBehaviour
    {
        // Events
        [SerializeField]
        private UnityEvent OnComboAvailableEvent;
        [SerializeField]
        private UnityEvent OnAttackAnimationEndEvent;

        // TODO: Only allow combos if the first attack hits an enemy.
        public void CallComboAvailable()
        {
            OnComboAvailableEvent.Invoke();
        }

        public void CallAttackAnimationEnd()
        {
            OnAttackAnimationEndEvent.Invoke();
        }
    }
}