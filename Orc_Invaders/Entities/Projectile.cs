using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Zenseless.OpenTK;

namespace Orc_Invaders.Entities
{
    internal class Projectile
    {
        public Box2 Bounds { get; private set; }
        public bool IsActive { get; private set; } = true;
        public BoxCollider CollisionShape { get; private set; }

        public bool IsOutOfBounds =>
            Bounds.Min.Y < -2f || Bounds.Max.Y > 2f ||
            Bounds.Min.X < -2f || Bounds.Max.X > 2f ||
            !IsActive;

        private readonly Texture2D _texture;
        private readonly Vector2 _velocity;
        private float _rotationAngle;
        private readonly float _spinSpeed;


        public Projectile(Vector2 position, float size, Vector2 velocity, string textureName, float spinSpeed = 0f)
        {
            _texture = TextureCache.Get(textureName);
            _velocity = velocity;
            _spinSpeed = spinSpeed;

            Bounds = new Box2(
                position.X - size, position.Y - size,
                position.X + size, position.Y + size);

            CollisionShape = new BoxCollider
            {
                Center = Bounds.Center,
                HalfSize = new Vector2(size, size),
            };

            _rotationAngle = spinSpeed != 0f ? 0f : CalculateRotationAngle(velocity);
        }

        public void Deactivate() => IsActive = false;

        public void Update(float deltaTime)
        {
            Vector2 displacement = _velocity * deltaTime;
            Bounds = new Box2(Bounds.Min + displacement, Bounds.Max + displacement);
            CollisionShape.Center = Bounds.Center;
            if (_spinSpeed != 0f)
            {
                _rotationAngle = (_rotationAngle + _spinSpeed * deltaTime) % 360f;
            }
        }

        public void Render(Box2 texSource)
        {
            if (_rotationAngle != 0f)
            {
                GL.PushMatrix();

                Vector2 center = Bounds.Center;
                GL.Translate(center.X, center.Y, 0f);
                GL.Rotate(_rotationAngle, 0f, 0f, 1f);

                float halfW = (Bounds.Max.X - Bounds.Min.X) / 2f;
                float halfH = (Bounds.Max.Y - Bounds.Min.Y) / 2f;
                Draw.Sprite(_texture, new Box2(-halfW, -halfH, halfW, halfH), texSource);

                GL.PopMatrix();
            }
            else
            {
                Draw.Sprite(_texture, Bounds, texSource);
            }
        }

        private float CalculateRotationAngle(Vector2 velocity)
        {
            if (MathF.Abs(velocity.X) > MathF.Abs(velocity.Y))
                return velocity.X < 0f ? 90f : -90f;
            return velocity.Y < 0f ? 180f : 0f;
        }
    }
}