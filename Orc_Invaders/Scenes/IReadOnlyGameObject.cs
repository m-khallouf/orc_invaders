using System;
using System.Collections.Generic;
using System.Text;
using OpenTK.Mathematics;
using Orc_Invaders.Framework;

namespace Orc_Invaders.Scenes
{
    internal interface IReadOnlyGameObject
    {
        Vector2 Center { get; }
        bool Dead { get; }
        Vector2 Velocity { get; }
        ICollisionShape CollisionShape { get; }
    }
}
