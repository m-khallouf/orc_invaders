using Framework;
using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Zenseless.OpenTK;
namespace Orc_Invaders.Entities
{
    internal class Weapon
    {
        public Box2 bounds;
        public bool IsActive { get; private set; } = true;
        public void Deactivate() => IsActive = false;
        public bool IsOutOfBounds => bounds.Max.Y > 1f || bounds.Min.Y < -1f || !IsActive;
        private readonly Texture2D _texture;
        private const float gravity = 0.5f;
        private const float bulletSpeed = 1f;
        public BoxCollider CollisionShape { get; private set; }
        public Weapon(Vector2 position, float size, string textureName = "sword.png")
        {
            _texture = EmbeddedResource.LoadTexture(textureName);
            bounds = new Box2(position.X - size, position.Y - size,
                              position.X + size, position.Y + size);
            Vector2 center = bounds.Center;
            Vector2 halfSize = new Vector2(size, size);
            CollisionShape = new BoxCollider { Center = center, HalfSize = halfSize, Rotation = 0f };
        }

        public void Fall(float deltaTime)
        {
            Vector2 fallVector = new(0, -gravity * deltaTime);
            bounds = new Box2(bounds.Min + fallVector, bounds.Max + fallVector);
            UpdateCollisionShape();
        }
        public void MoveUp(float deltaTime)
        {
            Vector2 upVector = new(0, bulletSpeed * deltaTime);
            bounds = new Box2(bounds.Min + upVector, bounds.Max + upVector);
            UpdateCollisionShape();
        }
        public void Render(Box2 texSource)
        {
            Draw.Sprite(_texture, bounds, texSource);
        }
        private void UpdateCollisionShape()
        {
            CollisionShape.Center = bounds.Center;
        }
    }
}