using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using Orc_Invaders.Game;

namespace Orc_Invaders.Framework
{
    public class InputManager
    {
        private readonly GameWindow _window;
        private readonly GameSettings _settings;
        private readonly Action<float, float> _onMouseClick;

        public InputManager(GameWindow window, Action<float, float> onMouseClick, GameSettings settings)
        {
            _window = window;
            _onMouseClick = onMouseClick;
            _settings = settings;
            _window.MouseDown += OnMouseDown;
        }

        private void OnMouseDown(MouseButtonEventArgs args)
        {
            if (args.Button == MouseButton.Left)
            {
                var size = _window.ClientSize;
                var cursor = _window.MousePosition;
                if (size.X > 0 && size.Y > 0)
                {
                    float x = (cursor.X / size.X) * 2f - 1f;
                    float y = 1f - (cursor.Y / size.Y) * 2f;
                    _onMouseClick(x, y);
                }
            }
        }

        public Vector2 GetMovementVector()
        {
            var keyboard = _window.KeyboardState;
            var movement = Vector2.Zero;

            if (keyboard.IsKeyDown(_settings.MoveUp))
                movement.Y += 1f;

            if (keyboard.IsKeyDown(_settings.MoveDown))
                movement.Y -= 1f;

            if (keyboard.IsKeyDown(_settings.MoveLeft))
                movement.X -= 1f;

            if (keyboard.IsKeyDown(_settings.MoveRight))
                movement.X += 1f;

            if (movement.LengthSquared > 1f)
                movement = movement.Normalized();

            return movement;
        }


        public bool IsKeyPressed(Keys key)
        {
            return _window.KeyboardState.IsKeyDown(key);
        }

        public bool IsAnyKeyPressed()
        {
            return _window.KeyboardState.IsAnyKeyDown;
        }
    }
}
