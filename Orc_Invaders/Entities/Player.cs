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
        public BoxCollider CollisionShape { get; private set; }
        public bool IsDead { get; private set; } = false;


        public Player()
        {
            bounds = new Box2(-0.2f, -0.8f, 0.2f, -0.6f);
            _playerTexture = EmbeddedResource.LoadTexture("gandalfStart.png");

            // Initialize collision shape (centered at player position with size)
            Vector2 center = bounds.Center;
            Vector2 halfSize = (bounds.Max - bounds.Min) * 0.5f;
            CollisionShape = new BoxCollider { Center = center, HalfSize = halfSize, Rotation = 0f };
        }

        public void Update(InputManager inputManager, float deltaTime)
        {
            HandlePlayerMovement(inputManager, deltaTime);
            UpdateCollisionShape();
        }

        private void UpdateCollisionShape()
        {
            // Update the collision shape to match the player's position
            Vector2 center = bounds.Center;
            Vector2 halfSize = (bounds.Max - bounds.Min) * 0.5f;
            CollisionShape.Center = center;
            CollisionShape.HalfSize = halfSize;
        }

        public void TakeDamage()
        {
            IsDead = true;
        }

        public void Render(Box2 textureSource)
        {
            Draw.Sprite(_playerTexture, bounds, textureSource);
        }

        private void HandlePlayerMovement(InputManager inputManager, float deltaTime)
        {
            var movement = inputManager.GetMovementVector();
            if (movement.LengthSquared > 0f)
            {
                const float playerSpeed = 1f;
                var delta = movement * playerSpeed * deltaTime;
                var newBounds = new Box2(bounds.Min + delta, bounds.Max + delta);

                // X Grenzen
                if (newBounds.Min.X >= -2f && newBounds.Max.X <= 2f)
                    bounds = new Box2(new Vector2(newBounds.Min.X, bounds.Min.Y), new Vector2(newBounds.Max.X, bounds.Max.Y));

                // Y Grenzen
                if (newBounds.Min.Y >= -1f && newBounds.Max.Y <= 1f)
                    bounds = new Box2(new Vector2(bounds.Min.X, newBounds.Min.Y), new Vector2(bounds.Max.X, newBounds.Max.Y));
            }
        }
    }
}
