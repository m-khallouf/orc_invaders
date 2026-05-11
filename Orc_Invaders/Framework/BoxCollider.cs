using System;
using System.Collections.Generic;
using System.Text;
using OpenTK.Mathematics;

namespace Orc_Invaders.Framework
{
    internal class BoxCollider : ICollisionShape
    {
        public Vector2 Center { get; set; }
        public Vector2 HalfSize { get; set; } // width/2, height/2
        public float Rotation { get; set; }

        public bool Intersects(ICollisionShape other) =>
            other switch
            {
                CircleCollider circle => BoxCircle(this, circle),
                BoxCollider box => BoxBox(this, box),
                _ => false
            };

        private static bool BoxCircle(BoxCollider box, CircleCollider circle)
        {
            // TODO: Implement box-circle collision
            return false;
        }

        private static bool BoxBox(BoxCollider first, BoxCollider second)
        {
            // AABB collision detection
            // Get first box bounds
            float firstMinX = first.Center.X - first.HalfSize.X;
            float firstMaxX = first.Center.X + first.HalfSize.X;
            float firstMinY = first.Center.Y - first.HalfSize.Y;
            float firstMaxY = first.Center.Y + first.HalfSize.Y;

            // Get second box bounds
            float secondMinX = second.Center.X - second.HalfSize.X;
            float secondMaxX = second.Center.X + second.HalfSize.X;
            float secondMinY = second.Center.Y - second.HalfSize.Y;
            float secondMaxY = second.Center.Y + second.HalfSize.Y;

            // Check for overlap on both axes
            bool xOverlap = firstMaxX >= secondMinX && firstMinX <= secondMaxX;
            bool yOverlap = firstMaxY >= secondMinY && firstMinY <= secondMaxY;

            return xOverlap && yOverlap;
        }
    }
}
