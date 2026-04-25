using Framework;
using OpenTK.Graphics.OpenGL;
using Orc_Invaders.Game;

class Program
{
    static void Main()
    {

        var window = ExampleWindow.Create();
        var game = new GameManager();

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
