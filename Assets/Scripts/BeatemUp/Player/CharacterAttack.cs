using UnityEngine;
using UnityEngine.Assertions;
using MoreMountains.CorgiEngine;
using MoreMountains.Tools;

namespace BTUSHMUP
{
    public class CharacterAttack : CharacterAbility
    {
        // Input
        Rewired.Player m_PlayerInput;

        // Animator parameters
        private const string m_AttackAnimationParameterName = "TriggerAttack";
        private const string m_AttackStateParameterName = "Attacking";
        private int m_AttackAnimationParameter;
        private int m_AttackStateParameter;

        private bool m_AttackTriggered = false;
        private bool m_CanAttack = true;

        protected override void Initialization()
        {
            base.Initialization();
            m_PlayerInput = Rewired.ReInput.players.GetPlayer(0);

            Assert.IsNotNull(m_PlayerInput);
        }

        protected override void InitializeAnimatorParameters()
        {
            base.InitializeAnimatorParameters();

            RegisterAnimatorParameter(m_AttackAnimationParameterName, AnimatorControllerParameterType.Trigger, out m_AttackAnimationParameter);
            RegisterAnimatorParameter(m_AttackStateParameterName, AnimatorControllerParameterType.Bool, out m_AttackStateParameter);
        }

        protected override void HandleInput()
        {
            base.HandleInput();

            if (m_PlayerInput.GetButtonDown("Attack"))
            {
                Attack();
            }
        }

        private void Attack()
        {
            if (m_CanAttack)
            {
                m_CanAttack = false;
                m_AttackTriggered = true;
            }
        }

        public override void UpdateAnimator()
        {
            base.UpdateAnimator();

            if (m_AttackTriggered)
            {
                m_AttackTriggered = false;
                MMAnimatorExtensions.UpdateAnimatorBool(_animator, m_AttackStateParameter, true, _character._animatorParameters);
                MMAnimatorExtensions.UpdateAnimatorTrigger(_animator, m_AttackAnimationParameter, _character._animatorParameters);
            }
        }

        public void OnComboAvailable()
        {
            m_CanAttack = true;
        }

        public void OnAttackAnimationEnd()
        {
            m_CanAttack = true;
            MMAnimatorExtensions.UpdateAnimatorBool(_animator, m_AttackStateParameter, false, _character._animatorParameters);
        }
    }
}