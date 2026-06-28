using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Zenseless.OpenTK;
namespace Orc_Invaders.Entities
{
    internal class Projectile
    {
        public Box2 bounds;
        public bool IsActive { get; private set; } = true;
        public BoxCollider CollisionShape { get; private set; }
        public bool IsOutOfBounds => bounds.Max.Y > 1f || bounds.Min.Y < -1f || bounds.Max.X > 2f || bounds.Min.X < -2f || !IsActive;
        private readonly Texture2D _texture;
        private readonly Vector2 _velocity;
        private readonly float _rotationAngle;
        public Projectile(Vector2 position, float size, Vector2 velocity, string textureName)
        {
            _texture = EmbeddedResource.LoadTexture(textureName);
            _velocity = velocity;

            bounds = new Box2(position.X - size, position.Y - size, position.X + size, position.Y + size);
            CollisionShape = new BoxCollider { Center = bounds.Center, HalfSize = new Vector2(size, size), Rotation = 0f };

            _rotationAngle = CalculateRotationAngle(velocity);
        }

        public void Deactivate() => IsActive = false;

        public void Update(float deltaTime)
        {
            Vector2 displacement = _velocity * deltaTime;
            bounds = new Box2(bounds.Min + displacement, bounds.Max + displacement);
            CollisionShape.Center = bounds.Center;
        }

        public void Render(Box2 texSource)
        {
            if (_rotationAngle != 0f)
            {
                GL.PushMatrix();

                // Move origin to the center of the projectile
                Vector2 center = bounds.Center;
                GL.Translate(center.X, center.Y, 0f);

                // Rotate the coordinate space
                GL.Rotate(_rotationAngle, 0f, 0f, 1f);

                // Draw a zero-centered local box so it rotates cleanly on its pivot
                float halfW = (bounds.Max.X - bounds.Min.X) / 2f;
                float halfH = (bounds.Max.Y - bounds.Min.Y) / 2f;
                Box2 localBounds = new Box2(-halfW, -halfH, halfW, halfH);

                Draw.Sprite(_texture, localBounds, texSource);

                GL.PopMatrix();
            }
            else
            {
                Draw.Sprite(_texture, bounds, texSource);
            }
        }

        private float CalculateRotationAngle(Vector2 velocity)
        {
            if (velocity.Y < 0f) return 180f;
            if (velocity.X < 0f) return 90f;
            if (velocity.X > 0f) return -90f;
            return 0f;
        }
    }
}