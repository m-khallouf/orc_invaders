using Framework;
using OpenTK.Mathematics;
using Zenseless.OpenTK;

namespace Orc_Invaders.UI
{
    internal class Button
    {
        private readonly Texture2D _button;
        private readonly Box2 _bounds;
        private readonly Font? _font;
        private readonly string? _text;
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);

        private const float _textHeightRatio = 0.17f;

        public Button(string buttonPath, Box2 bounds, Font? font = null, string? text = null)
        {
            _button = EmbeddedResource.LoadTexture(buttonPath);
            _bounds = bounds;
            _font = font;
            _text = text;
        }

        public void DrawButton()
        {
            Draw.Sprite(_button, _bounds, _fullTextureSource);

            if (_font.HasValue && !string.IsNullOrEmpty(_text)) DrawTextCentered();
        }

        private void DrawTextCentered()
        {
            // The height of the text should be a fraction of the button height
            float buttonHeight = _bounds.Max.Y - _bounds.Min.Y;
            float textSize = buttonHeight * _textHeightRatio;

            // Use the new MeasureWidth to get the exact total width
            float totalWidth = Font.MeasureWidth(_text!, textSize);

            float centerX = (_bounds.Min.X + _bounds.Max.X) / 2f;
            float centerY = (_bounds.Min.Y + _bounds.Max.Y) / 2f;

            // Calculate the STARTING (bottom-left) corner of the text block
            float textX = centerX - (totalWidth / 2f);
            float textY = centerY - (textSize / 2f);

            _font.Value.Draw(_text!, textX, textY, textSize);
        }
    }
}
