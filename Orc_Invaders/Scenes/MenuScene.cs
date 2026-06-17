using Orc_Invaders.Framework;
using OpenTK.Mathematics;
using Orc_Invaders.Game;
using Orc_Invaders.UI;

namespace Orc_Invaders.Scenes
{
    internal class MenuScene : TexturedBackgroundScene
    {
        private readonly GameManager _gameManager;
        private readonly Button _playButton;
        private readonly Button _settingsButton;
        private readonly LanguageUIManager _languageUIManager;

        private readonly Box2 _playButtonBounds = new(-0.25f, -0.15f, 0.25f, 0.05f);
        private readonly Box2 _settingsButtonBounds = new(-0.25f, -0.40f, 0.25f, -0.20f);

        private readonly Font _font;
        private bool _mouseClicked;
        private float _mouseX = -2f;
        private float _mouseY = -2f;

        private readonly string _text;

        public MenuScene(GameManager gameManager) : base("background.png")
        {
            _gameManager = gameManager;
            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"));

            var text = LanguageManager.Get(_gameManager.Settings.Language);

            _playButton = new Button("button.png", _playButtonBounds, _font, text.Menu.Play, textSize: 0.045f);
            _settingsButton = new Button("button.png", _settingsButtonBounds, _font, text.Menu.Settings, textSize: 0.045f);
        }

        public override void Update(float deltaTime, InputManager inputManager)
        {
            if (!_mouseClicked) return;
            _mouseClicked = false;
            var mousePos = new Vector2(_mouseX, _mouseY);

            if (_playButton.Contains(mousePos))
            {
                _gameManager.SwitchScene(new GameScene(_gameManager, inputManager));
                return;
            }

            if (_settingsButton.Contains(mousePos))
            {
                _gameManager.SwitchScene(new SettingsScene(_gameManager));
                return;
            }
        }

        public override void Render()
        {
            var text = LanguageManager.Get(_gameManager.Settings.Language);
            float titleWidth = Font.MeasureWidth(text.Menu.Title, size: 0.05f);

            _font.Render(text.Menu.Title,x: -titleWidth / 2f, y: 0.5f, size: 0.05f);
            _playButton.DrawButton();
            _settingsButton.DrawButton();
        }

        public override void OnMouseClick(float xNormalized, float yNormalized)
        {
            _mouseX = xNormalized;
            _mouseY = yNormalized;
            _mouseClicked = true;
        }
    }
}