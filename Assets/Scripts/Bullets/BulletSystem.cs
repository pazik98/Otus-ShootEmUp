using UnityEngine;


namespace ShootEmUp
{
    public sealed class BulletSystem : MonoBehaviour
    {
        [SerializeField] private Transform container;
        [SerializeField] private GameObject prefab;
        [SerializeField] private LevelBounds levelBounds;

        private ObjectPool _pool;

        private void Awake()
        {
            _pool = new ObjectPool(64, prefab, container);
        }

        private void Start()
        {
            _pool.Warmup(16);
        }
        
        private void FixedUpdate()
        {
            foreach (var bullet in _pool.ActiveObjects)
            {
                HandleBullet(bullet.GetComponent<Bullet>());
            }
        }

        private void HandleBullet(Bullet bullet)
        {
            if (!levelBounds.InBounds(bullet.transform.position))
            {
                DespawnBullet(bullet);
            }
        }

        public void SpawnBullet(BulletSpawnArgs args)
        {
            var bullet = _pool.Spawn(args.position, Quaternion.identity).GetComponent<Bullet>();
            
            bullet.Color = args.color;
            bullet.PhysicsLayer = args.physicsLayer;
            bullet.Damage = args.damage;
            bullet.OwnerType = args.ownerType;
            bullet.Velocity = args.velocity;
            
            bullet.OnCollisionEntered += OnBulletCollision;
        }
        
        private void DespawnBullet(Bullet bullet)
        {
            bullet.OnCollisionEntered -= OnBulletCollision;
            _pool.Despawn(bullet.gameObject);
        }
        
        private void OnBulletCollision(Bullet bullet, Collision2D collision)
        {
            BulletUtils.DealDamage(bullet, collision.gameObject);
            DespawnBullet(bullet);
        }

        
    }
    
    public struct BulletSpawnArgs
    {
        public Vector2 position;
        public Vector2 velocity;
        public Color color;
        public int physicsLayer;
        public int damage;
        public OwnerType ownerType;
    }
}