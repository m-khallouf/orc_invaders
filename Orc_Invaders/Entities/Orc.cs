using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using System.Collections.Generic;

namespace Orc_Invaders.Entities
{
    internal class Orc : Enemy
    {
        private Vector2 _startPos;
        private Vector2 _endPos;
        private bool _movingToEnd = true;
        private float _speed = 0.3f;
        private float _shootTimer = 0f;
        private const float WeaponSpawnDelay = 2.0f;

        public override bool DisplaysHealthBar => false;

        public Orc(Vector2 startPos, float size) : base(startPos, size, maxHealth: 1, "Orc.png")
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
                Vector2 moveStep = direction * _speed * deltaTime;
                Bounds = new Box2(Bounds.Min + moveStep, Bounds.Max + moveStep);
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
                weaponList.Add(new Projectile(Bounds.Center, 0.05f, new Vector2(0f, -0.5f), "sword.png"));
                _shootTimer = 0f;
            }
        }

        public override void Render(Box2 textureSource)
        {
            Draw.Sprite(EnemyTexture, Bounds, textureSource);
        }
    }
}