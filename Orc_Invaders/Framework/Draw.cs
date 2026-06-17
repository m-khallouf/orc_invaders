using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Zenseless.OpenTK;

namespace Orc_Invaders.Framework;

public static class Draw
{
	/// <summary>
	/// Draw a sprite with the given texture, bounds, and texture coordinates.
	/// </summary>
	/// <param name="texture"></param>
	/// <param name="bounds"></param>
	/// <param name="texCoord"></param>
	public static void Sprite(Texture2D texture, Box2 bounds, Box2 texCoord)
	{
		//Use the texture of the sprite for drawing
		GL.BindTexture(TextureTarget.Texture2D, texture.Handle);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)OpenTK.Graphics.OpenGL.TextureMinFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)OpenTK.Graphics.OpenGL.TextureMinFilter.Nearest);

        Rectangle(bounds, texCoord);
	}


	/// <summary>
	/// Draws a textured rectangle using the provided texture coordinates.
	/// </summary>
	/// <param name="rectangle">The geometrical coordinates of the rectangle.</param>
	/// <param name="texCoords">The texture coordinates of the rectangle.</param>
	public static void Rectangle(Box2 rectangle, Box2 texCoords)
	{
		GL.Begin(PrimitiveType.Quads);
		GL.TexCoord2(texCoords.Min);
		GL.Vertex2(rectangle.Min);
		GL.TexCoord2(texCoords.Max.X, texCoords.Min.Y);
		GL.Vertex2(rectangle.Max.X, rectangle.Min.Y);
		GL.TexCoord2(texCoords.Max);
		GL.Vertex2(rectangle.Max);
		GL.TexCoord2(texCoords.Min.X, texCoords.Max.Y);
		GL.Vertex2(rectangle.Min.X, rectangle.Max.Y);
		GL.End();
	}
}
