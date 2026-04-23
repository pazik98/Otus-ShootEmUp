using System;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class Bullet : MonoBehaviour, IPoolable
    {
        public event Action<Bullet, Collision2D> OnCollisionEntered;

        [SerializeField]
        private new Rigidbody2D rigidbody2D;
        
        [SerializeField]
        private SpriteRenderer spriteRenderer;
        
        private OwnerType _ownerType;
        private int _damage;

        public Vector3 Velocity
        {
            get => rigidbody2D.velocity;
            set => rigidbody2D.velocity = value;
        }

        public int PhysicsLayer
        {
            get => gameObject.layer;
            set => gameObject.layer = value;
        }

        public Vector3 Position
        {
            get => transform.position;
            set => transform.position = value;
        }

        public Color Color
        {
            get => spriteRenderer.color;
            set => spriteRenderer.color = value;
        }

        public int Damage
        {
            get => _damage;
            set => _damage = value;
        }

        public OwnerType OwnerType
        {
            get => _ownerType;
            set => _ownerType = value;
        }
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            OnCollisionEntered?.Invoke(this, collision);
        }

        public void Reset()
        {
            Velocity = Vector2.zero;
            Position = Vector2.zero;
            PhysicsLayer = 0;
            Color = default;
        }
    }
}