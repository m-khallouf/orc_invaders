using Framework;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Game;
using Orc_Invaders.UI;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal class MenuScene : IScene
    {
        // Constants for Layout 
        private const float PlayButtonWidth = 0.38f;
        private const float PlayButtonHeight = 0.35f;
        private const float PlayButtonYOffset = -0.1f;

        private const float TitleYPos = 0.5f;
        private const float TitleFontSize = 0.05f;

        private const uint FontColumns = 8;
        private const uint FontRows = 12;

        private readonly GameManager _gameManager;
        private readonly Texture2D _background;
        private readonly Button _playButton;
        private readonly LanguageUIManager _languageUIManager;

        private readonly Box2 _fullScreenBounds = new(-1f, -1f, 1f, 1f);
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);
        private readonly Box2 _playButtonBounds = new(
            -PlayButtonWidth / 2f,
            PlayButtonYOffset,
            PlayButtonWidth / 2f,
            PlayButtonYOffset + PlayButtonHeight
        );

        private readonly Font _font;
        private MenuSceneStrings _currentStrings;
        private bool _mouseClicked;
        private float _mouseX = -2f;
        private float _mouseY = -2f;

        public MenuScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _background = EmbeddedResource.LoadTexture("background.png");
            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"), FontColumns, FontRows);

            const float buttonTextSize = 0.045f;
            _playButton = new Button("normal_button.png", _playButtonBounds, _font, "PLAY", textSize: buttonTextSize);

            var langButtonBounds = new Box2(0.80f, 0.80f, 0.92f, 0.98f);
            var englishButtonBounds = new Box2(0.58f, 0.70f, 0.98f, 0.78f);
            var germanButtonBounds = new Box2(0.58f, 0.60f, 0.98f, 0.68f);
            var elvishButtonBounds = new Box2(0.58f, 0.50f, 0.98f, 0.58f);

            _languageUIManager = new LanguageUIManager(_font, langButtonBounds, englishButtonBounds, germanButtonBounds, elvishButtonBounds);

            _currentStrings = MenuSceneStrings.GetStrings(Language.English);
        }

        public void Update(float deltaTime, Framework.InputManager inputManager)
        {
            if (!_mouseClicked) return;

            _mouseClicked = false;
            var mousePos = new Vector2(_mouseX, _mouseY);

            if (HandleMenuNavigation(mousePos)) return;

            HandleLanguageSelection(mousePos);
        }

        private bool HandleMenuNavigation(Vector2 mousePos)
        {
            if (_playButton.Contains(mousePos))
            {
                _gameManager.SwitchScene(new GameScene(_gameManager));
                return true;
            }
            return false;
        }

        private void HandleLanguageSelection(Vector2 mousePos)
        {
            _languageUIManager.HandleLanguageButtonClick(mousePos);

            if (_languageUIManager.IsLanguageMenuOpen)
            {
                var selectedLanguage = _languageUIManager.TryGetLanguageSelection(mousePos);
                if (selectedLanguage.HasValue)
                {
                    SetLanguage(selectedLanguage.Value);
                }
            }
        }

        public void Render()
        {
            var aspectScale = OpenTK.Mathematics.Matrix4.Identity;
            GL.LoadMatrix(ref aspectScale);
            Draw.Sprite(_background, _fullScreenBounds, _fullTextureSource);

            _playButton.DrawButton();
            _languageUIManager.DrawButtons();
            _languageUIManager.DrawLanguageLabel();

            float titleWidth = Font.MeasureWidth(_currentStrings.Title, TitleFontSize);
            float controlsWidth = Font.MeasureWidth(_currentStrings.Controls, TitleFontSize);

            _font.Draw(_currentStrings.Title, -titleWidth / 2f, TitleYPos, TitleFontSize);
            _font.Draw(_currentStrings.Controls, -controlsWidth / 2f, TitleYPos - 1.4f, TitleFontSize);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            _mouseX = xNormalized;
            _mouseY = yNormalized;
            _mouseClicked = true;
        }

        private void SetLanguage(Language language)
        {
            _gameManager.SetLanguage(language);
            _currentStrings = MenuSceneStrings.GetStrings(language);
            _languageUIManager.SetLanguage(language);
            _playButton.SetText(_currentStrings.PlayButtonText);
        }
    }
}