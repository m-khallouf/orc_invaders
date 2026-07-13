using Orc_Invaders.Framework;
using OpenTK.Graphics.OpenGL;
using Orc_Invaders.Game;

class Program
{
    static void Main()
    {
        var window = ExampleWindow.Create();
        var game = new GameManager();
        var inputManager = new InputManager(window, game.OnMouseClick, game.Settings);
        game.SetInputManager(inputManager);
        MenuMusicPlayer.PlayLoop("Assets/Audio/lotr.mp3");

        window.Resize += args => game.Resize(args.Width, args.Height);
        window.UpdateFrame += args => game.Update((float)args.Time);

        window.RenderFrame += args =>
        {
            GL.Clear(ClearBufferMask.ColorBufferBit);

            GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            game.Render();
            window.SwapBuffers();
        };

        window.Run();
    }
}