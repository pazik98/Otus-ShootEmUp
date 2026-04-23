using System;
using UnityEngine;

namespace ShootEmUp
{
    public class EnemyAttackComponent : MonoBehaviour
    {
        [SerializeField] private WeaponComponent weaponComponent;
        [SerializeField] private float shootDelay = 2f;
        
        public event Action<EnemyFireInfo> OnFire;
        
        private GameObject _target;
        private float _lastShotTime;

        public void SetTarget(GameObject target)
        {
            _target = target;
        }
        
        private void Fire()
        {
            var startPosition = weaponComponent.Position;
            var vector = (Vector2) _target.transform.position - startPosition;
            var direction = vector.normalized;
            OnFire?.Invoke(new EnemyFireInfo(gameObject, startPosition, direction));
            _lastShotTime = Time.realtimeSinceStartup;
        }

        private void FixedUpdate()
        {
            if (!_target.GetComponent<HitPointsComponent>().IsHitPointsExists())
            {
                return;
            }

            if (Time.realtimeSinceStartup - _lastShotTime > shootDelay)
            {
                Fire();
            }
        }
    }
}