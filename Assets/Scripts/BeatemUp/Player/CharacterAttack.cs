using UnityEngine;
using UnityEngine.Assertions;
using MoreMountains.CorgiEngine;
using MoreMountains.Tools;

namespace BTUSHMUP
{
    public class CharacterAttack : CharacterAbility
    {
        // Hitbox reference
        [SerializeField] private CharacterHitbox m_Hitbox;

        // Combo. If true, the player can chain attacks.
        private bool m_IsCombo = false;

        // Input
        Rewired.Player m_PlayerInput;

        // Animator parameters
        private const string m_AttackAnimationParameterName = "TriggerAttack";
        private const string m_AttackStateParameterName = "Attacking";
        private int m_AttackAnimationParameter;
        private int m_AttackStateParameter;

        private bool m_AttackTriggered = false;
        private bool m_CanAttack = true;

        // Components
        private BTUCharacterController m_CharacterController;

        protected override void Initialization()
        {
            base.Initialization();
            m_CharacterController = GetComponent<BTUCharacterController>();
            m_PlayerInput = Rewired.ReInput.players.GetPlayer(0);

            Assert.IsNotNull(m_PlayerInput);
            Assert.IsNotNull(m_CharacterController);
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
            if (m_CanAttack && !m_CharacterController.IsInFreezeFrames())
            {
                m_CanAttack = false;
                m_IsCombo = false;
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

        public void EnableCombo()
        {
            m_IsCombo = true;
        }

        public void OnComboAvailable()
        {
            if (m_IsCombo)
            {
                m_CanAttack = true;
            }
        }

        public void OnAttackAnimationEnd()
        {
            m_CanAttack = true;
            m_IsCombo = false;
            MMAnimatorExtensions.UpdateAnimatorBool(_animator, m_AttackStateParameter, false, _character._animatorParameters);
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (m_Hitbox)
            {
                m_Hitbox.OnHit += OnComboAvailable;
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (m_Hitbox)
            {
                m_Hitbox.OnHit -= OnComboAvailable;
            }
        }
    }
}