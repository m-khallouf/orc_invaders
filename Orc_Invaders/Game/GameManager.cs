using OpenTK.Mathematics;
using Orc_Invaders.Scenes;
using Orc_Invaders.Framework;
using static Zenseless.OpenTK.Transformation2d;
using OpenTK.Graphics.OpenGL;

namespace Orc_Invaders.Game
{
    internal class GameManager
    {
        private IScene _currentScene;
        private InputManager? _inputManager;
        private Vector2 _center;

        public Matrix4 AspectMatrix = Matrix4.Identity;
        public Matrix4 InvViewportMatrix { get; private set; } = Matrix4.Identity;
        public Matrix4 UiMatrix = Matrix4.Identity;

        private float _invAspectRatio;
        public float InvAspectRatio => _invAspectRatio;

        public GameSettings Settings { get; } = new();

        // --- Zoom ---
        // _scale is the current rendered scale. _targetScale is where we want to
        // end up. Update() lerps between them so the transition is smooth.
        private float _scale = 1f;
        private float _targetScale = 1f;
        private const float ZoomSpeed = 2.0f; // units per second; controls transition speed

        public float Scale
        {
            get => _scale;
            set { _scale = MathF.Max(0.001f, value); UpdateMatrix(); }
        }

        /// <summary>
        /// Set a new target scale. GameManager will smoothly lerp to it each Update().
        /// </summary>
        public void ZoomTo(float targetScale)
            => _targetScale = MathF.Max(0.001f, targetScale);

        public Vector2 Center
        {
            get => _center;
            set { _center = value; UpdateMatrix(); }
        }

        public GameManager()
        {
            _currentScene = new MenuScene(this);
            _center = Vector2.Zero;
            UpdateMatrix();
        }

        public void Resize(int width, int height)
        {
            Matrix4 t = Translate(-1f, 1);
            Matrix4 s = Scale(2f / width, -2f / height);
            InvViewportMatrix = Combine(s, t);
            _invAspectRatio = height / (float)width;
            UpdateMatrix();
        }

        private void UpdateMatrix()
        {
            Matrix4 translation = Translate(-_center.X, -_center.Y);
            Matrix4 zoom = Scale(_scale, _scale);
            Matrix4 aspect = Scale(_invAspectRatio, 1f);

            // AspectMatrix: full world transform (aspect + zoom + translation).
            AspectMatrix = aspect * zoom * translation;

            // UiMatrix: aspect correction ONLY — zoom does NOT affect UI.
            // This means health leaves, gear button, boss bar etc. stay the
            // same size regardless of how far the camera zooms out.
            UiMatrix = aspect;
        }

        public void Update(float deltaTime)
        {
            if (_inputManager is null) return;

            // Smoothly lerp current scale toward target.
            if (MathF.Abs(_scale - _targetScale) > 0.0001f)
            {
                _scale = _scale + (_targetScale - _scale) * MathF.Min(ZoomSpeed * deltaTime, 1f);
                UpdateMatrix();
            }

            _currentScene.Update(deltaTime, _inputManager);
        }

        public void SetInputManager(InputManager inputManager)
            => _inputManager = inputManager;

        public void SwitchScene(IScene newScene)
            => _currentScene = newScene;

        public void SetLanguage(LanguageManager.Language language)
            => Settings.Language = language;

        public void OnMouseClick(float xNormalized, float yNormalized)
            => _currentScene.OnMouseClick(xNormalized, yNormalized);

        public void Render()
        {
            GL.LoadIdentity();
            _currentScene.RenderBackground();

            GL.LoadMatrix(ref AspectMatrix);
            _currentScene.Render();
        }
    }
}