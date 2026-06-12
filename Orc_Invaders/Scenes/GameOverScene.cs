using Framework;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Game;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal class GameOverScene : IScene
    {
        private const float GameOverTextSize = 0.08f;
        private const float PressAnyKeyTextSize = 0.04f;
        private const uint FontColumns = 8;
        private const uint FontRows = 12;

        private readonly GameManager _gameManager;
        private readonly Texture2D _background;
        private readonly Font _font;
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);
        private readonly Box2 _fullScreenBounds = new(-1f, -1f, 1f, 1f);

        private readonly float _gameOverTextX;
        private readonly float _gameOverTextY = 0.3f;
        private readonly float _pressAnyKeyTextX;
        private readonly float _pressAnyKeyTextY = -0.3f;

        private float _keyPressDelay = 0f;
        private const float MinKeyPressDelay = 0.5f; // Prevent immediate return to menu

        public GameOverScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _background = EmbeddedResource.LoadTexture("gameover.png");
            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"), FontColumns, FontRows);

            // Center the "GAME OVER" text
            string gameOverText = "GAME OVER";
            float gameOverWidth = Font.MeasureWidth(gameOverText, GameOverTextSize);
            _gameOverTextX = -gameOverWidth / 2f;

            // Center the "PRESS ANY KEY" text
            string pressAnyKeyText = "PRESS ANY KEY TO CONTINUE";
            float pressAnyKeyWidth = Font.MeasureWidth(pressAnyKeyText, PressAnyKeyTextSize);
            _pressAnyKeyTextX = -pressAnyKeyWidth / 2f;
        }

        public void Update(float deltaTime, Framework.InputManager inputManager)
        {
            _keyPressDelay += deltaTime;
        }

        public void Render()
        {
            var aspectScale = OpenTK.Mathematics.Matrix4.Identity;
            GL.LoadMatrix(ref aspectScale);
            GL.ClearColor(Color4.Black);
            Draw.Sprite(_background, _fullScreenBounds, _fullTextureSource);

            // Draw "GAME OVER" text
            _font.Draw("GAME OVER", _gameOverTextX, _gameOverTextY, GameOverTextSize);

            // Draw "PRESS ANY KEY TO CONTINUE" text
            _font.Draw("PRESS ANY KEY TO CONTINUE", _pressAnyKeyTextX, _pressAnyKeyTextY, PressAnyKeyTextSize);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            if (_keyPressDelay >= MinKeyPressDelay)
            {
                ReturnToMenu();
            }
        }

        private void ReturnToMenu()
        {
            _gameManager.SwitchScene(new MenuScene(_gameManager));
        }
    }
}
