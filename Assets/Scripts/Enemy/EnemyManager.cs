using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace ShootEmUp
{
    public sealed class EnemyManager : MonoBehaviour
    {
        [SerializeField] private BulletSystem bulletSystem;
        [SerializeField] private BulletConfig bulletConfig;
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private Transform enemyContainer;
        [SerializeField] private EnemyPositions positions;
        [SerializeField] private GameObject player;
        [SerializeField] private float timeBetweenSpawns = 1f;
        
        private ObjectPool<Enemy> _pool;
        private float _lastSpawnTime;
        
        private void Awake()
        {
            _pool = new ObjectPool<Enemy>(64, enemyPrefab, enemyContainer);
        }

        private void Start()
        {
            _pool.Warmup(16);
        }

        private void FixedUpdate()
        {
            if (Time.realtimeSinceStartup - _lastSpawnTime > timeBetweenSpawns)
            {
                CreateEnemy();
            }
        }

        private void CreateEnemy()
        {
            var spawnPoint = positions.RandomSpawnPosition();
            var attackPoint = positions.RandomAttackPosition();
            
            var enemy = _pool.Spawn(spawnPoint.position, spawnPoint.rotation);
            
            enemy.GetComponent<EnemyMoveComponent>().SetDestination(attackPoint.position);
            enemy.GetComponent<Enemy>().SetTarget(player);
            
            enemy.GetComponent<HitPointsComponent>().OnDead += OnDestroyed;
            enemy.GetComponent<Enemy>().OnFire += OnFire;

            _lastSpawnTime = Time.realtimeSinceStartup;
        }

        private void OnDestroyed(GameObject enemy)
        {
            enemy.GetComponent<HitPointsComponent>().OnDead -= OnDestroyed;
            enemy.GetComponent<Enemy>().OnFire -= OnFire;
            _pool.Despawn(enemy.GetComponent<Enemy>());
        }

        private void OnFire(EnemyFireInfo enemyFireInfo)
        {
            bulletSystem.SpawnBullet(new BulletSpawnArgs
            {
                ownerType = OwnerType.Enemy,
                physicsLayer = (int) bulletConfig.physicsLayerType,
                color = bulletConfig.color,
                damage = bulletConfig.damage,
                position = enemyFireInfo.position,
                velocity = enemyFireInfo.direction * 2.0f
            });
        }
    }
}