using Orc_Invaders.Framework;
using Orc_Invaders.Game;

namespace Orc_Invaders.Scenes
{
    internal class GameOverScene : TexturedBackgroundScene
    {
        private readonly GameManager _gameManager;
        private readonly InputManager _inputManager;
        private readonly Font _font;

        private readonly float _gameOverTextX;
        private readonly float _pressAnyKeyTextX;
        private readonly float _gameOverWidth;
        private readonly float _PressAnyKeyWidth;
        private  float _minKeyPressDelay = 0.5f; // Prevent immediate return to menu


        public GameOverScene(GameManager gameManager, InputManager inputManager) : base("gameover.png")
        {
            _gameManager = gameManager;
            _inputManager = inputManager;
            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"));
            var text = LanguageManager.Get(_gameManager.Settings.Language);

            _gameOverWidth = Font.MeasureWidth(text: text.GameOver.Title, size: 0.08f);
            _gameOverTextX = -_gameOverWidth / 2f;

            _PressAnyKeyWidth = Font.MeasureWidth(text: text.GameOver.MainMenu, size: 0.04f);
            _pressAnyKeyTextX = -_PressAnyKeyWidth / 2f;
        }

        public override void Update(float deltaTime, Framework.InputManager inputManager)
        {
            if (_minKeyPressDelay >= deltaTime)
            {
                _minKeyPressDelay -= deltaTime;
                return;
            }
            ReturnToMenu();
        }

        public override void Render()
        {
            var text = LanguageManager.Get(_gameManager.Settings.Language);
            _font.Render(text.GameOver.Title, _gameOverTextX, y:0.3f, size:0.08f);
            _font.Render(text.GameOver.MainMenu, _pressAnyKeyTextX, y:-0.3f, size: 0.04f);
        }

        public override void OnMouseClick(float xNormalized, float yNormalized)
        {
            
        }

        private void ReturnToMenu()
        {
            if (_inputManager.IsAnyKeyPressed())
            {
                _gameManager.SwitchScene(new MenuScene(_gameManager));
            }
        }
    }
}
