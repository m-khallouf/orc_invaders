using OpenTK.Mathematics;
using Orc_Invaders.Framework;

namespace Orc_Invaders.Entities
{
    internal class Enemy
    {
        public Box2 bounds;
        public Vector2 StartPos;
        public Vector2 EndPos;
        public float Size;
        public BoxCollider CollisionShape { get; private set; }

        private bool _movingToEnd = true;


        public Enemy(Vector2 start, Vector2 end, float size)
        {
            StartPos = start;
            EndPos = end;
            Size = size;
            // Start the enemy at the StartPos
            bounds = new Box2(start.X - size, start.Y - size, start.X + size, start.Y + size);

            // Initialize collision shape
            Vector2 center = bounds.Center;
            Vector2 halfSize = new Vector2(size, size);
            CollisionShape = new BoxCollider { Center = center, HalfSize = halfSize, Rotation = 0f };
        }

        public static void CreateWave(List<Enemy> list, int count, float startX, float endX, float y, float size)
        {
            for (int i = 0; i < count; i++)
            {
                // We offset each enemy slightly so they aren't all on top of each other
                float xOffset = i * 0.4f;
                Vector2 start = new(startX + xOffset, y);
                Vector2 end = new(endX + xOffset, y);

                list.Add(new Enemy(start, end, size));
            }
        }

        public void UpdateAnimation(float deltaTime, float speed)
        {
            Vector2 target = _movingToEnd ? EndPos : StartPos;
            Vector2 currentPos = bounds.Center;

            // Calculate direction toward target
            Vector2 direction = target - currentPos;

            if (direction.Length > 0.01f)
            {
                direction.Normalize();
                Vector2 moveStep = direction * speed * deltaTime;
                bounds = new Box2(bounds.Min + moveStep, bounds.Max + moveStep);
            }
            else
            {
                // Toggle direction when point is reached
                _movingToEnd = !_movingToEnd;
            }

            // Update collision shape to match position
            UpdateCollisionShape();
        }

        // Enemy Hitbox
        private void UpdateCollisionShape()
        {
            CollisionShape.Center = bounds.Center;
            var halfSize = new Vector2(Size * 2f, Size) * 0.3f;
            CollisionShape.HalfSize = halfSize;
        }
    }
}