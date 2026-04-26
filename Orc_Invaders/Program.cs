using Framework;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Orc_Invaders.Game;

class Program
{
    static void Main()
    {

        var window = ExampleWindow.Create();
        var game = new GameManager();

        window.MouseDown += args =>
        {
            if (args.Button == MouseButton.Left)
            {
                var size = window.ClientSize;
                var cursor = window.MousePosition;
                float x = (cursor.X / size.X) * 2f - 1f;
                float y = 1f - (cursor.Y / size.Y) * 2f;
                game.OnMouseClick(x, y);
            }
        };

        while (window.NextFrame())
        {
            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            game.Update(window.DeltaTime());
            game.Render();
        }
    }
}
