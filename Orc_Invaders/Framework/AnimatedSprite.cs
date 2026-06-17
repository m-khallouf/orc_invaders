using OpenTK.Mathematics;
using Zenseless.OpenTK;

namespace Orc_Invaders.Framework
{

    internal record struct AnimatedSprite(Texture2D Texture, uint Columns, uint Rows, Box2 Bounds)
    {
        internal readonly void Render(float time)
        {
            //TODO: 1. Make the animation 1 second long and loop it.
            //TODO: 2. Calculate the current spriteId based on the time and the number of columns and rows (aniamtion frames) in the texture.
            var loopTime = (0.5f * time) % 1f;
            var spriteId = (uint)Math.Round(loopTime * ((Columns * Rows) - 1));

            var texCoords = CalcTexCoords(spriteId, Columns, Rows);
            Draw.Sprite(Texture, Bounds, texCoords);
        }

        /// <summary>
        /// Calculates the texture coordinates for a sprite inside a sprite sheet.
        /// </summary>
        /// <param name="spriteId">The sprite number. Starts with 0 in the upper left corner and increase in western reading direction up to #sprites - 1.</param>
        /// <param name="columns">Number of sprites per row.</param>
        /// <param name="rows">Number of sprites per column.</param>
        /// <returns>Texture2D coordinates for a single sprite</returns>
        internal static Box2 CalcTexCoords(uint spriteId, uint columns, uint rows)
        {
            //TODO: 3. Calculate texture coordinates for an animation frame (look at the method summary for details!)
            var column = spriteId % columns;
            var row = spriteId / columns;

            Vector2 size = new(1f / columns, 1f / rows);
            Vector2 min = new(column * size.X, 1f - (row + 1f) * size.Y);

            return new Box2(min, min + size);
        }
    }
}