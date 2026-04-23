using UnityEngine;

namespace ShootEmUp
{
    public readonly struct EnemyFireInfo
    {
        public readonly GameObject enemy;
        public readonly Vector2 position;
        public readonly Vector2 direction;

        public EnemyFireInfo(GameObject enemy, Vector2 position, Vector2 direction)
        {
            this.enemy = enemy;
            this.position = position;
            this.direction = direction;
        }
    }
}