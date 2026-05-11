using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orc_Invaders.Entities
{
    internal class Weapon
    {
        public Box2 bounds;
        public BoxCollider CollisionShape { get; private set; }
        private const float gravity = 0.5f;

        public Weapon(Vector2 position, float size)
        {
            bounds = new Box2(position.X - size, position.Y - size,
                              position.X + size, position.Y + size);

            // Initialize collision shape
            Vector2 center = bounds.Center;
            Vector2 halfSize = new Vector2(size, size);
            CollisionShape = new BoxCollider { Center = center, HalfSize = halfSize, Rotation = 0f };
        }

        public void Fall(float deltaTime)
        {
            Vector2 fallVector = new(0, -gravity * deltaTime);
            bounds = new Box2(bounds.Min + fallVector, bounds.Max + fallVector);

            // Update collision shape to match position
            UpdateCollisionShape();
        }

        private void UpdateCollisionShape()
        {
            CollisionShape.Center = bounds.Center;
        }
    }
}
