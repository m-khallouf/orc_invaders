using Framework;
using OpenTK.Graphics.OpenGL;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;

class Program
{
    static void Main()
    {
        var window = ExampleWindow.Create();
        var game = new GameManager();
        var inputManager = new InputManager(window, game.OnMouseClick);
        game.SetInputManager(inputManager);

        game.SetAspect(window.ClientSize.X / (float)window.ClientSize.Y);
        window.Resize += args =>
        {
            GL.Viewport(0, 0, args.Width, args.Height);
            game.SetAspect(args.Width / (float)args.Height);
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