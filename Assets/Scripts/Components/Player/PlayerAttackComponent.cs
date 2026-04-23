using System;
using UnityEngine;

namespace ShootEmUp
{
    public class PlayerAttackComponent : MonoBehaviour
    {
        [SerializeField] private WeaponComponent weaponComponent;
        [SerializeField] private BulletSystem bulletSystem;
        [SerializeField] private BulletConfig bulletConfig;

        private bool _fireRequired;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _fireRequired = true;
            }
        }

        private void FixedUpdate()
        {
            if (_fireRequired)
            {
                MakeShot();
                _fireRequired = false;
            }
        }
        
        private void MakeShot()
        {
            var weapon = weaponComponent;
            bulletSystem.SpawnBullet(new BulletSpawnArgs
            {
                ownerType = OwnerType.Player,
                physicsLayer = (int) bulletConfig.physicsLayerType,
                color = bulletConfig.color,
                damage = bulletConfig.damage,
                position = weapon.Position,
                velocity = weapon.Rotation * Vector3.up * bulletConfig.speed
            });
        }
    }
}