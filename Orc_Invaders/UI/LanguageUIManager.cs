using Framework;
using OpenTK.Mathematics;
using Orc_Invaders.Game;
using Orc_Invaders.UI;

namespace Orc_Invaders.Scenes
{
    internal class LanguageUIManager
    {
        private readonly Font _font;
        private readonly Button _langButton;
        private readonly Button _englishButton;
        private readonly Button _germanButton;
        private readonly Button _elvishButton;
        private readonly Box2 _langButtonBounds;

        private string _currentLanguageLabel = "EN";
        private bool _languageMenuOpen;

        public bool IsLanguageMenuOpen => _languageMenuOpen;
        public string CurrentLanguageLabel => _currentLanguageLabel;

        public LanguageUIManager(Font font, Box2 langButtonBounds, Box2 englishButtonBounds, Box2 germanButtonBounds, Box2 elvishButtonBounds)
        {
            _font = font;
            _langButtonBounds = langButtonBounds;
            const float buttonTextSize = 0.045f;

            _langButton = new Button("language.png", langButtonBounds);
            _englishButton = new Button("normal_button.png", englishButtonBounds, font, "ENGLISH", textSize: buttonTextSize);
            _germanButton = new Button("normal_button.png", germanButtonBounds, font, "DEUTSCH", textSize: buttonTextSize);
            _elvishButton = new Button("normal_button.png", elvishButtonBounds, font, "ELBISCH", textSize: buttonTextSize);
        }

        public void HandleLanguageButtonClick(OpenTK.Mathematics.Vector2 mousePos)
        {
            if (_langButton.Contains(mousePos))
            {
                _languageMenuOpen = !_languageMenuOpen;
            }
        }

        public Language? TryGetLanguageSelection(OpenTK.Mathematics.Vector2 mousePos)
        {
            if (!_languageMenuOpen)
                return null;

            if (_englishButton.Contains(mousePos)) return Language.English;
            if (_germanButton.Contains(mousePos)) return Language.German;
            if (_elvishButton.Contains(mousePos)) return Language.Elvish;

            return null;
        }

        public void SetLanguage(Language language)
        {
            switch (language)
            {
                case Language.English:
                    _currentLanguageLabel = "EN";
                    break;
                case Language.German:
                    _currentLanguageLabel = "DE";
                    break;
                case Language.Elvish:
                    _currentLanguageLabel = "EL";
                    break;
            }
            _languageMenuOpen = false;
        }

        public void DrawButtons()
        {
            _langButton.DrawButton();

            if (_languageMenuOpen)
            {
                _englishButton.DrawButton();
                _germanButton.DrawButton();
                _elvishButton.DrawButton();
            }
        }

        public void DrawLanguageLabel()
        {
            float size = 0.03f;
            float width = Font.MeasureWidth(_currentLanguageLabel, size);
            float x = _langButtonBounds.Min.X + 0.01f;
            float y = _langButtonBounds.Min.Y + 0.01f;
            _font.Draw(_currentLanguageLabel, x + ((_langButtonBounds.Max.X - _langButtonBounds.Min.X - width) / 2f), y, size);
        }
    }
}
