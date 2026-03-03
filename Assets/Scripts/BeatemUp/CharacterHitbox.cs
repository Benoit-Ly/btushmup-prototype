using MoreMountains.CorgiEngine;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Assertions;

namespace BTUSHMUP
{
    public class CharacterHitbox : DamageOnTouch
    {
        // Hitbox Owner
        [SerializeField] private GameObject m_HitboxOwner;

        // Frame Data object reference
        [SerializeField] private CharacterFrameData m_FrameData;

        // Freeze frames
        private float m_FreezeFrameDuration = 0f;

        // Components
        BoxCollider2D m_Collider;

        protected override void Awake()
        {
            base.Awake();
            m_Collider = GetComponent<BoxCollider2D>();

            Assert.IsNotNull(m_Collider);
            Assert.IsNotNull(m_FrameData);
            Assert.IsNotNull(m_HitboxOwner);
        }

        private void Start()
        {
            Owner = m_HitboxOwner;

            IgnoreGameObject(m_HitboxOwner);
        }

        protected override void Update()
        {
            // This might not be needed, as we don't use velocity for the hitbox, but just in case we need to do something with it in the future, we can keep it here.
            // base.Update();

            UpdateHitbox();
        }

        private void UpdateHitbox()
        {
            CharacterFrameData.HitBoxData scaledHitBox = m_FrameData.GetHitBoxInWorldTransform();
            m_Collider.enabled = scaledHitBox.IsActive;
            m_Collider.offset = transform.InverseTransformPoint(scaledHitBox.Position);
            m_Collider.size = transform.InverseTransformVector(scaledHitBox.Size);

            MinDamageCaused = scaledHitBox.Damage;
            MaxDamageCaused = scaledHitBox.Damage;
            DamageCausedKnockbackType = scaledHitBox.IsKnockback ? KnockbackStyles.SetForce : KnockbackStyles.NoKnockback;

            if (m_Collider.enabled)
            {
                m_FreezeFrameDuration = scaledHitBox.FreezeFramesDuration;
            }
            else
            {
                m_FreezeFrameDuration = 0f;
            }
        }

        protected override void Colliding(Collider2D collider)
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            CharacterHurtbox hurtbox = collider.gameObject.MMGetComponentNoAlloc<CharacterHurtbox>();

            Assert.IsNotNull(hurtbox, "The collider" + collider.gameObject.name + " doesn't have a CharacterHurtbox component. Make sure all hurtboxes have a CharacterHurtbox component attached.");

            GameObject hurtboxOwner = hurtbox.Owner;

            // if the object we're colliding with is part of our ignore list, we do nothing and exit
            if (_ignoredGameObjects.Contains(collider.gameObject) || _ignoredGameObjects.Contains(hurtboxOwner))
            {
                return;
            }

            // if what we're colliding with isn't part of the target layers, we do nothing and exit
            if (!MMLayers.LayerInLayerMask(hurtboxOwner.layer, TargetLayerMask) && !MMLayers.LayerInLayerMask(collider.gameObject.layer, TargetLayerMask))
            {
                return;
            }

            _collidingCollider = collider;
            _colliderHealth = hurtboxOwner.MMGetComponentNoAlloc<Health>();

            OnHit?.Invoke();

            // Freeze frames for both the attacker and the target
            LocalFreezeFrameManager.Instance.TriggerLocalFreezeFrame(m_HitboxOwner, m_FreezeFrameDuration);
            LocalFreezeFrameManager.Instance.TriggerLocalFreezeFrame(hurtboxOwner, m_FreezeFrameDuration);

            // if what we're colliding with is damageable
            if ((_colliderHealth != null) && (_colliderHealth.enabled))
            {
                if (_colliderHealth.CurrentHealth > 0)
                {
                    OnCollideWithDamageable(_colliderHealth);
                }
            }
            // if what we're colliding with can't be damaged
            else
            {
                OnCollideWithNonDamageable();
            }
        }
    }
}