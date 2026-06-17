using Orc_Invaders.Framework;
using OpenTK.Graphics.OpenGL;
using GLTextureMinFilter = OpenTK.Graphics.OpenGL.TextureMinFilter;
using GLTextureMagFilter = OpenTK.Graphics.OpenGL.TextureMagFilter;
using OpenTK.Mathematics;
using Zenseless.OpenTK;

internal readonly record struct Font(Texture2D Texture)
{
    private const uint characterColumns = 8;
    private const uint characterRows = 12;


    internal static float MeasureWidth(string text, float size)
    {
        return text.Length * size;
    }

    /// <summary>
    /// Draws the specified text.
    /// </summary>
    /// <param name="text">The text to draw.</param>
    /// <param name="x">The x coordinate of the left border of the first character.</param>
    /// <param name="y">The y coordinate of the bottom border of the first character.</param>
    /// <param name="size">The size in x and y direction of each character.</param>
    internal readonly void Render(string text, float x, float y, float size)
    {
        Texture.Bind();
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)GLTextureMinFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)GLTextureMagFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToEdge);
        GL.Color4(Color4.White);

        const uint firstCharacter = 32;
        // Start at x - size because the loop now translates at the start or 
        // better yet, just translate at the BOTTOM of the loop.
        Box2 rect = new(x, y, x + size, y + size);

        foreach (var spriteId in SpriteSheetTools.StringToSpriteIds(text, firstCharacter))
        {
            var texCoords = SpriteSheetTools.CalcTexCoords(spriteId, characterColumns, characterRows);

            // 1. Draw the character FIRST
            Draw.Rectangle(rect, texCoords);

            // 2. Move to the next position AFTER drawing
            rect.Translate(new Vector2(size, 0f));
        }
    }
}