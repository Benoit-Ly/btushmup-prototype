using UnityEngine;
using UnityEngine.Events;

namespace BTUSHMUP
{
    public class AttackAnimationsEventHandler : MonoBehaviour
    {
        // Events
        [SerializeField]
        private UnityEvent OnEnableCombo;
        [SerializeField]
        private UnityEvent OnAttackAnimationEndEvent;

        public void CallEnableCombo()
        {
            OnEnableCombo.Invoke();
        }

        public void CallAttackAnimationEnd()
        {
            OnAttackAnimationEndEvent.Invoke();
        }
    }
}