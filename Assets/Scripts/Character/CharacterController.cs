using UnityEngine;
using UnityEngine.Serialization;

namespace ShootEmUp
{
    public sealed class CharacterController : MonoBehaviour
    {
        [SerializeField] private GameObject character; 
        [SerializeField] private GameManager gameManager;
        [SerializeField] private BulletSystem bulletSystem;
        [SerializeField] private BulletConfig bulletConfig;
        
        public bool FireRequired { get; set; }

        private void OnEnable()
        {
            character.GetComponent<HitPointsComponent>().OnDead += OnDeath;
        }

        private void OnDisable()
        {
            character.GetComponent<HitPointsComponent>().OnDead -= OnDeath;
        }

        private void OnDeath(GameObject _) => gameManager.FinishGame();

        private void FixedUpdate()
        {
            if (FireRequired)
            {
                MakeShot();
                FireRequired = false;
            }
        }

        private void MakeShot()
        {
            var weapon = character.GetComponent<WeaponComponent>();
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