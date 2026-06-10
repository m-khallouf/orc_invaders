using Framework;
using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Zenseless.OpenTK;

namespace Orc_Invaders.Entities
{
    internal class Player
    {
        public Box2 bounds;
        private readonly Texture2D _playerTexture;
        private readonly List<Weapon> _bullets = new();
        private float _shootCooldown = 0f;
        private const float ShootCooldownTime = 1.5f;
        private const float BulletSize = 0.03f;
        public BoxCollider CollisionShape { get; private set; }
        public bool IsDead { get; private set; } = false;
        public IReadOnlyList<Weapon> Bullets => _bullets;


        public Player()
        {
            bounds = new Box2(-0.2f, -0.8f, 0.2f, -0.6f);
            _playerTexture = EmbeddedResource.LoadTexture("gandalf.png");
            Vector2 center = bounds.Center;
            Vector2 halfSize = (bounds.Max - bounds.Min);
            CollisionShape = new BoxCollider { Center = center, HalfSize = halfSize, Rotation = 0f };
        }

        public void Update(InputManager inputManager, float deltaTime)
        {
            HandlePlayerMovement(inputManager, deltaTime);
            UpdateCollisionShape();
            _shootCooldown -= deltaTime;
            _bullets.RemoveAll(b => b.IsOutOfBounds);
            foreach (var bullet in _bullets)
                bullet.MoveUp(deltaTime);
        }

        public void Shoot()
        {
            if (_shootCooldown <= 1f)
            {
                _bullets.Add(new Weapon(bounds.Center, BulletSize, "orbit.png"));
                _shootCooldown = ShootCooldownTime;
            }
        }

        public void TakeDamage()
        {
            IsDead = true;
        }

        public void Render(Box2 textureSource)
        {
            Draw.Sprite(_playerTexture, bounds, textureSource);
            foreach (var bullet in _bullets)
                bullet.Render(textureSource);
        }

        private void HandlePlayerMovement(InputManager inputManager, float deltaTime)
        {
            var movement = inputManager.GetMovementVector();
            if (movement.LengthSquared > 0f)
            {
                const float playerSpeed = 1f;
                var delta = movement * playerSpeed * deltaTime;
                var newBounds = new Box2(bounds.Min + delta, bounds.Max + delta);

                if (newBounds.Min.X >= -2f && newBounds.Max.X <= 2f)
                    bounds = new Box2(new Vector2(newBounds.Min.X, bounds.Min.Y), new Vector2(newBounds.Max.X, bounds.Max.Y));

                if (newBounds.Min.Y >= -1f && newBounds.Max.Y <= 1f)
                    bounds = new Box2(new Vector2(bounds.Min.X, newBounds.Min.Y), new Vector2(bounds.Max.X, newBounds.Max.Y));
            }
        }

        //Player Hitbox
        private void UpdateCollisionShape()
        {
            Vector2 center = bounds.Center;
            Vector2 halfSize = (bounds.Max - bounds.Min) * 0.1f;
            CollisionShape.Center = center;
            CollisionShape.HalfSize = halfSize;
        }
    }
}