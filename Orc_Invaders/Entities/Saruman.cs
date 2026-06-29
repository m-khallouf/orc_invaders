using OpenTK.Mathematics;
using Orc_Invaders.Framework;

namespace Orc_Invaders.Entities
{
    internal class Saruman : Enemy
    {
        private readonly Vector2 _startPos;
        private readonly Vector2 _endPos;
        private bool _movingToEnd = true;
        private float _shootTimer;

        private const float Speed = 0.3f;
        private const float WeaponSpawnDelay = 2.0f;
        private const float WeaponSize = 0.05f;

        public override bool DisplaysHealthBar => true;

        public Saruman(Vector2 startPos, float size) : base(startPos, size, maxHealth: 5, "Saruman.png")
        {
            _startPos = startPos;
            _endPos = new Vector2(startPos.X + 0.4f, startPos.Y);
        }

        public override void Update(float deltaTime, Vector2 playerCenter)
        {
            Vector2 target = _movingToEnd ? _endPos : _startPos;
            Vector2 direction = target - Bounds.Center;

            if (direction.Length > 0.01f)
            {
                direction.Normalize();
                Bounds = new Box2(Bounds.Min + direction * Speed * deltaTime, Bounds.Max + direction * Speed * deltaTime);
            }
            else
            {
                _movingToEnd = !_movingToEnd;
            }

            UpdateCollisionShape();
        }

        public override void TrySpawnProjectiles(float deltaTime, List<Projectile> weaponList, Vector2 playerCenter)
        {
            _shootTimer += deltaTime;
            if (_shootTimer >= WeaponSpawnDelay)
            {
                weaponList.Add(new Projectile(Bounds.Center, WeaponSize, new Vector2(0f, -0.5f), "orbitSaruman.png"));
                _shootTimer = 0f;
            }
        }

        public override void Render(Box2 textureSource)
        {
            Draw.Sprite(EnemyTexture, Bounds, textureSource);
        }
    }
}