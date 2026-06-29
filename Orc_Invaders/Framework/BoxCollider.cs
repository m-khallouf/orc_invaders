using OpenTK.Mathematics;

namespace Orc_Invaders.Framework
{
    internal class BoxCollider : ICollisionShape
    {
        public Vector2 Center { get; set; }
        public Vector2 HalfSize { get; set; }

        public bool Intersects(ICollisionShape other) =>
            other switch
            {
                BoxCollider box => BoxBox(this, box),
                _ => false
            };

        private static bool BoxBox(BoxCollider first, BoxCollider second)
        {
            float firstMinX = first.Center.X - first.HalfSize.X;
            float firstMaxX = first.Center.X + first.HalfSize.X;
            float firstMinY = first.Center.Y - first.HalfSize.Y;
            float firstMaxY = first.Center.Y + first.HalfSize.Y;

            float secondMinX = second.Center.X - second.HalfSize.X;
            float secondMaxX = second.Center.X + second.HalfSize.X;
            float secondMinY = second.Center.Y - second.HalfSize.Y;
            float secondMaxY = second.Center.Y + second.HalfSize.Y;

            bool xOverlap = firstMaxX >= secondMinX && firstMinX <= secondMaxX;
            bool yOverlap = firstMaxY >= secondMinY && firstMinY <= secondMaxY;

            return xOverlap && yOverlap;
        }
    }
}