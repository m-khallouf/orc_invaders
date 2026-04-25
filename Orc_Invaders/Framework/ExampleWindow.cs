//for easy screen capture
//#define SCREEN_CAPTURE

using System.Diagnostics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.Reflection;
using Zenseless.OpenTK;

namespace Framework;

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

		// window with immediate mode rendering enabled
		GameWindow window = new (GameWindowSettings.Default, ImmediateMode.NativeWindowSettings)
		{
			ClientRectangle = new Box2i(pos, pos + winRes), // set window to center and halve monitor size
			VSync = VSyncMode.On, // enable vertical synchronization to the monitor
		};

		window.Resize += args => GL.Viewport(0, 0, args.Width, args.Height); // resize viewport on window resize
		window.Title = Assembly.GetEntryAssembly()?.GetName().Name;

		window.KeyDown += args =>
		{
			if (Keys.Escape == args.Key)
			{
				window.Close(); // close the application on pressing the escape key
			}
		};
#if SCREEN_CAPTURE
		Console.SetWindowSize(150, 60);
		window.WindowState = WindowState.Normal;
		window.WindowBorder = WindowBorder.Hidden;
		Vector2i size = new(256);
		window.Bounds = new Box2i(pos, pos + size);
#endif
		window.ResetTimeSinceLastUpdate(); // reset time to avoid huge time step on first frame
		var s = window.ClientSize;
		GL.Viewport(0, 0, s.X, s.Y); // If we use our own game loop, we need to set the viewport manually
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
		TimeDelta = (float)Stopwatch.Elapsed.TotalSeconds; // cache delta time
		Stopwatch.Restart();
		gameWindow.SwapBuffers(); //buffer swap for double/triple buffering
		gameWindow.NewInputFrame();
		NativeWindow.ProcessWindowEvents(false); //handle all events that are sent to the window (user inputs, operating system stuff); this call could destroy window, so check immediately after this call if window still exists, otherwise GL calls will fail.
		return !gameWindow.IsExiting;
	}
	
	public static float TimeDelta { get; private set; } = 1f / 60f;
	public static float DeltaTime(this GameWindow gameWindow) => TimeDelta;

	private static readonly Stopwatch Stopwatch = Stopwatch.StartNew();  // for Linux SwapBuffer is short and only Clear does the length op, so we need our own timer to be sure to have a valid delta time the whole game loop
}
