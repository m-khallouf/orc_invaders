using Framework;
using OpenTK.Mathematics;
using Orc_Invaders.Game;
using Orc_Invaders.UI;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal class MenuScene : IScene
    {
        // Constants for Layout 
        private string title = "Orc Invaders";
        private string controls = "Controls: WASD";
        private string _currentLanguageLabel = "EN";
        private const float PlayButtonWidth = 0.38f;
        private const float PlayButtonHeight = 0.35f;
        private const float PlayButtonYOffset = -0.1f;

        private const float TitleXPos = -0.30f;
        private const float TitleYPos = 0.5f;
        private const float TitleFontSize = 0.05f;

        private const uint FontColumns = 8;
        private const uint FontRows = 12;

        private readonly GameManager _gameManager;
        private readonly Texture2D _background;
        private readonly Button _playButton;
        private readonly Button _langButton;
        private readonly Button _englishButton;
        private readonly Button _germanButton;
        private readonly Button _elvishButton;

        private readonly Box2 _fullScreenBounds = new(-1f, -1f, 1f, 1f);
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);
        private readonly Box2 _langButtonBounds = new(0.80f, 0.80f, 0.92f, 0.98f);
        private readonly Box2 _englishButtonBounds = new(0.58f, 0.70f, 0.98f, 0.78f);
        private readonly Box2 _germanButtonBounds = new(0.58f, 0.60f, 0.98f, 0.68f);
        private readonly Box2 _elvishButtonBounds = new(0.58f, 0.50f, 0.98f, 0.58f);
        // Calculated bounds using constants
        private readonly Box2 _playButtonBounds = new(
            -PlayButtonWidth / 2f,
            PlayButtonYOffset,
            PlayButtonWidth / 2f,
            PlayButtonYOffset + PlayButtonHeight
        );

        private readonly Font font = new(EmbeddedResource.LoadTexture("ascii.png"), FontColumns, FontRows);
        private bool _languageMenuOpen;
        private bool _mouseWasDown;
        private float _mouseX = -2f;
        private float _mouseY = -2f;

        public MenuScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _background = EmbeddedResource.LoadTexture("background.png");
            const float buttonTextSize = 0.045f;
            _playButton = new Button("normal_button.png", _playButtonBounds, font, "PLAY", textSize: buttonTextSize);
            _langButton = new Button("language.png", _langButtonBounds);
            _englishButton = new Button("normal_button.png", _englishButtonBounds, font, "ENGLISH", textSize: buttonTextSize);
            _germanButton = new Button("normal_button.png", _germanButtonBounds, font, "DEUTSCH", textSize: buttonTextSize);
            _elvishButton = new Button("normal_button.png", _elvishButtonBounds, font, "ELBISCH", textSize: buttonTextSize);

        }

        public void Update(float deltaTime)
        {
            if (_mouseWasDown)
            {
                _mouseWasDown = false;

                var mousePos = new Vector2(_mouseX, _mouseY);

                if (_langButton.Contains(mousePos))
                {
                    _languageMenuOpen = !_languageMenuOpen;
                    return;
                }

                if (_languageMenuOpen)
                {
                    if (_englishButton.Contains(mousePos))
                    {
                        SetLanguage(Language.English);
                    }
                    else if (_germanButton.Contains(mousePos))
                    {
                        SetLanguage(Language.German);
                    }
                    else if (_elvishButton.Contains(mousePos))
                    {
                        SetLanguage(Language.Elvish);
                    }
                }
            }
        }

        public void Render()
        {
            Draw.Sprite(_background, _fullScreenBounds, _fullTextureSource);

            _playButton.DrawButton();
            _langButton.DrawButton();
            DrawLanguageLabel();

            if (_languageMenuOpen)
            {
                _englishButton.DrawButton();
                _germanButton.DrawButton();
                _elvishButton.DrawButton();
            }

            float titleWidth = Font.MeasureWidth(title, TitleFontSize);
            float controlsWidth = Font.MeasureWidth(controls, TitleFontSize);

            font.Draw(title, -titleWidth / 2f, TitleYPos, TitleFontSize);
            font.Draw(controls, -controlsWidth / 2f, TitleYPos - 1.4f, TitleFontSize);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            _mouseX = xNormalized;
            _mouseY = yNormalized;
            _mouseWasDown = true;
        }

        private void SetLanguage(Language language)
        {
            _gameManager.SetLanguage(language);
            switch (language)
            {
                case Language.English:
                    _currentLanguageLabel = "EN";
                    title = "ORC INVADERS";
                    _playButton.SetText("PLAY");
                    controls = "CONTROLS: WASD";
                    break;
                case Language.German:
                    _currentLanguageLabel = "DE";
                    title = "ORK EINDRINGLINGE";
                    _playButton.SetText("SPIELEN");
                    controls = "STEUERUNG: WASD";
                    break;
                case Language.Elvish:
                    _currentLanguageLabel = "EL";
                    title = "GLAMHOTH";
                    _playButton.SetText("CERI");
                    controls = "TURI: WASD";
                    break;
            }

            _languageMenuOpen = false;
        }

        private void DrawLanguageLabel()
        {
            float size = 0.03f;
            float width = Font.MeasureWidth(_currentLanguageLabel, size);
            float x = _langButtonBounds.Min.X + 0.01f;
            float y = _langButtonBounds.Min.Y + 0.01f;
            font.Draw(_currentLanguageLabel, x + ((_langButtonBounds.Max.X - _langButtonBounds.Min.X - width) / 2f), y, size);
        }
    }
}