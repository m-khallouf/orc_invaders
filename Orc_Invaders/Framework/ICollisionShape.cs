using OpenTK.Mathematics;

namespace Orc_Invaders.Framework
{
    internal interface ICollisionShape
    {
        Vector2 Center { get; }
        bool Intersects(ICollisionShape other);
    }
}
