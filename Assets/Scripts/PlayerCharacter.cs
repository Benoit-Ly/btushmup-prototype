using UnityEngine;

namespace BTUSHMUP
{
	public class PlayerCharacter : MonoBehaviour
	{
		[SerializeField]
		float m_WalkSpeed = 10f;

		// Input
		Rewired.Player m_PlayerInput;
		float m_MoveAxis = 0f;
		bool m_JumpAction = false;

		enum CharacterState
		{
			IDLE = 0,
			MOVING,
			JUMPING,
			FALLING,
			ATTACKING,
			HIT,
			DEAD
		}

		private void Awake()
		{
			m_PlayerInput = Rewired.ReInput.players.GetPlayer(0);
		}

		// Update is called once per frame
		void Update()
		{
			m_MoveAxis = m_PlayerInput.GetAxis("BTA_Move");

			if (m_PlayerInput.GetButtonDown("BTA_Jump"))
			{
				//m_JumpAction = true;
			}
		}

		private void FixedUpdate()
		{
			//m_CharacterController.Move(m_MoveAxis * m_WalkSpeed * Time.fixedDeltaTime, false, m_JumpAction);
			//m_JumpAction = false;
		}
	}
}
