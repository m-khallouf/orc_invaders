using Framework;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Orc_Invaders.Game;
using Orc_Invaders.Framework;

class Program
{
    static void Main()
    {

        var window = ExampleWindow.Create();
        var game = new GameManager();
        var inputManager = new InputManager(window, game.OnMouseClick);
        game.SetInputManager(inputManager);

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
