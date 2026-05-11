using System;
using System.Collections.Generic;
using System.Text;
using OpenTK.Mathematics;

namespace Orc_Invaders.Framework
{
    internal class CircleCollider : ICollisionShape
    {
        public Vector2 Center { get; set; }
        public float Radius { get; set; }

        public bool Intersects(ICollisionShape other) =>
            other switch
            {
                CircleCollider circle => CircleCircle(this, circle),
                BoxCollider box => CircleBox(this, box),
                _ => false
            };

        private static bool CircleCircle(CircleCollider a, CircleCollider b)
        {
            float distance = Vector2.Distance(a.Center, b.Center);
            return distance < (a.Radius + b.Radius);
        }

        private static bool CircleBox(CircleCollider circle, BoxCollider box)
        {
            // TODO: Implement circle-box collision
            return false;
        }
    }
}
