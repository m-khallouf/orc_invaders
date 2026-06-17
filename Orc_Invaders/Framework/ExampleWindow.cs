using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.Diagnostics;
using System.Reflection;
using Zenseless.OpenTK;

namespace Orc_Invaders.Framework;

public static class ExampleWindow
{
    /// <summary>
    /// Create a <seealso cref="GameWindow"/> with halve the size of the screen and immediate mode rendering, vsync is on
    /// </summary>
    /// <returns></returns>
    public static GameWindow Create()
    {
        var info = Monitors.GetPrimaryMonitor();
        Vector2i res = new(info.HorizontalResolution, info.VerticalResolution);
        Vector2i winRes = res / 2;
        Vector2i pos = (res - winRes) / 2;

        GameWindow window = new(GameWindowSettings.Default, ImmediateMode.NativeWindowSettings)
        {
            ClientRectangle = new Box2i(pos, pos + winRes),
            VSync = VSyncMode.On,
        };

        window.Resize += args => GL.Viewport(0, 0, args.Width, args.Height);
        window.Title = Assembly.GetEntryAssembly()?.GetName().Name;

        window.KeyDown += args =>
        {
            if (Keys.Escape == args.Key)
            {
                window.Close();
            }
        };
        window.ResetTimeSinceLastUpdate();
        var s = window.ClientSize;
        GL.Viewport(0, 0, s.X, s.Y);
        return window;
    }

    /// <summary>
    /// This routine is for a user defined game loop. Wait for the next frame, do double buffering, check if any events, like user input was called and return true until the window is closed.
    /// </summary>
    /// <param name="gameWindow"></param>
    /// <returns>Return true until the window is closed.</returns>
    public static bool NextFrame(this GameWindow gameWindow)
    {
        gameWindow.ResetTimeSinceLastUpdate();
        TimeDelta = (float)Stopwatch.Elapsed.TotalSeconds;
        Stopwatch.Restart();
        gameWindow.SwapBuffers();
        gameWindow.NewInputFrame();
        NativeWindow.ProcessWindowEvents(false);
        return !gameWindow.IsExiting;
    }

    public static float TimeDelta { get; private set; } = 1f / 60f;
    public static float DeltaTime(this GameWindow gameWindow) => TimeDelta;

    private static readonly Stopwatch Stopwatch = Stopwatch.StartNew();
}
