using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Zenseless.OpenTK;

internal record struct Sprite(Texture2D Texture, Box2 Bounds, Box2 TexCoord)
{
    internal Sprite(Texture2D texture, Box2 bounds) : this(texture, bounds, new Box2(0f, 0f, 1f, 1f)) { }

    internal readonly void Draw()
    {
        //Use the texture of the sprite for drawing
        GL.BindTexture(TextureTarget.Texture2D, Texture.Handle);
        GL.Begin(PrimitiveType.Quads);

        GL.TexCoord2(TexCoord.Min);
        GL.Vertex2(Bounds.Min);

        GL.TexCoord2(TexCoord.Max.X, TexCoord.Min.Y);
        GL.Vertex2(Bounds.Max.X, Bounds.Min.Y);

        GL.TexCoord2(TexCoord.Max);
        GL.Vertex2(Bounds.Max);

        GL.TexCoord2(TexCoord.Min.X, TexCoord.Max.Y);
        GL.Vertex2(Bounds.Min.X, Bounds.Max.Y);

        GL.End();
    }

    internal void Translate(float x, float y) => Bounds = Bounds.Translated(x, y);
}