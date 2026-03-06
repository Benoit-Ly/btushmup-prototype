using System;
using System.Collections.Generic;
using UnityEngine;

namespace BTUSHMUP
{
    public class CharacterFrameData : MonoBehaviour
    {
        [Serializable]
        public struct HitBoxData
        {
            public bool IsActive;
            public Vector2 Position;
            public Vector2 Size;

            public float Damage;
            public bool IsKnockback;
            public Vector2 KnockbackForce;

            public float FreezeFramesDuration;
        }

        [Serializable]
        public struct HurtBoxData
        {
            public Vector2 Position;
            public Vector2 Size;
        }

        [SerializeField] private HitBoxData m_HitBox;
        [SerializeField] private HurtBoxData m_HurtBox;

        public HitBoxData HitBox
        {
            get { return m_HitBox; } 
        }
        public HurtBoxData HurtBox
        {             
            get { return m_HurtBox; }
        }

        public HurtBoxData GetHurtBoxInWorldTransform()
        {
            HurtBoxData WorldHurtbox = m_HurtBox;
            WorldHurtbox.Position = transform.TransformPoint(m_HurtBox.Position);
            WorldHurtbox.Size = transform.TransformVector(m_HurtBox.Size);
            WorldHurtbox.Size.x = Mathf.Abs(WorldHurtbox.Size.x); // Ensure size is positive, in case of flipping

            return WorldHurtbox;
        }

        public HitBoxData GetHitBoxInWorldTransform()
        {
            HitBoxData WorldHitbox = m_HitBox;
            WorldHitbox.Position = transform.TransformPoint(m_HitBox.Position);
            WorldHitbox.Size = transform.TransformVector(m_HitBox.Size);
            WorldHitbox.Size.x = Mathf.Abs(WorldHitbox.Position.x); // Ensure size is positive, in case of flipping

            return WorldHitbox;
        }

        private void OnDrawGizmos()
        {
            // Using local matrix
            Gizmos.matrix = transform.localToWorldMatrix;

            // Draw hitboxes in red
            if (m_HitBox.IsActive)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireCube(m_HitBox.Position, m_HitBox.Size);

                Gizmos.color = new Color(1, 0, 0, 0.5f); // Semi-transparent red
                Gizmos.DrawCube(m_HitBox.Position, m_HitBox.Size);
            }

            // Draw hurtboxes in blue
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(m_HurtBox.Position, m_HurtBox.Size);

            Gizmos.color = new Color(0, 0, 1, 0.5f); // Semi-transparent blue
            Gizmos.DrawCube(m_HurtBox.Position, m_HurtBox.Size);
        }
    }
}