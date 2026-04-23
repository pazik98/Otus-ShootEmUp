using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace ShootEmUp
{
    public sealed class Enemy : MonoBehaviour, IPoolable
    {
        [SerializeField] private WeaponComponent weaponComponent;
        [SerializeField] private EnemyMoveComponent moveComponent;
        [SerializeField] private float shootDelay = 2f;

        public event Action<EnemyFireInfo> OnFire;

        private GameObject _target;
        private float _lastShotTime;

        public void SetTarget(GameObject target)
        {
            _target = target;
        }

        public void Reset()
        {
            _lastShotTime = 0;
        }

        private void FixedUpdate()
        {
            if (!moveComponent.IsReached)
            {
                return;
            }
            
            if (!_target.GetComponent<HitPointsComponent>().IsHitPointsExists())
            {
                return;
            }

            if (Time.realtimeSinceStartup - _lastShotTime > shootDelay)
            {
                Fire();
            }
        }

        private void Fire()
        {
            var startPosition = weaponComponent.Position;
            var vector = (Vector2) _target.transform.position - startPosition;
            var direction = vector.normalized;
            OnFire?.Invoke(new EnemyFireInfo(gameObject, startPosition, direction));
            _lastShotTime = Time.realtimeSinceStartup;
        }
    }
}