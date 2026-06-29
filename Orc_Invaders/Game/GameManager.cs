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
        private float _scale = 1f;
        private Vector2 _center;

        public Matrix4 AspectMatrix = Matrix4.Identity;
        public Matrix4 InvViewportMatrix { get; private set; } = Matrix4.Identity;
        public Matrix4 UiMatrix = Matrix4.Identity;

        private float _invAspectRatio;
        public float InvAspectRatio => _invAspectRatio;

        public GameSettings Settings { get; } = new();

        public GameManager()
        {
            _currentScene = new MenuScene(this);
            _center = Vector2.Zero;
            _scale = 1f;
            _invAspectRatio = 1f; // square fallback until Resize fires
            UpdateMatrix();
        }

        public Vector2 Center
        {
            get => _center;
            set { _center = value; UpdateMatrix(); }
        }

        public float Scale
        {
            get => _scale;
            set { _scale = MathF.Max(0.001f, value); UpdateMatrix(); }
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

            // Translation first, then zoom, then aspect correction.
            AspectMatrix = aspect * zoom * translation;

            // UI matrix applies only aspect — no zoom, no camera.
            UiMatrix = aspect;
        }

        public void SetInputManager(InputManager inputManager)
            => _inputManager = inputManager;

        public void SwitchScene(IScene newScene)
            => _currentScene = newScene;

        public void SetLanguage(LanguageManager.Language language)
            => Settings.Language = language;

        public void Update(float deltaTime)
        {
            if (_inputManager is null) return;
            _currentScene.Update(deltaTime, _inputManager);
        }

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