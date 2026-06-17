using Orc_Invaders.Framework;
using OpenTK.Mathematics;
using Zenseless.OpenTK;

namespace Orc_Invaders.UI
{
    internal class Button
    {
        private readonly Texture2D _button;
        private Box2 _bounds;
        private readonly Font? _font;
        private string? _text;
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);

        private const float _textHeightRatio = 0.22f;
        private readonly float _textScale;
        private readonly float? _fixedTextSize;

        public Button(string buttonPath, Box2 bounds, Font? font = null, string? text = null, float textScale = 1f, float? textSize = null)
        {
            _button = EmbeddedResource.LoadTexture(buttonPath);
            _bounds = bounds;
            _font = font;
            _text = text;
            _textScale = textScale;
            _fixedTextSize = textSize;
        }

        public void DrawButton()
        {
            Draw.Sprite(_button, _bounds, _fullTextureSource);

            if (_font.HasValue && !string.IsNullOrEmpty(_text)) DrawTextCentered();
        }

        public void SetText(string? text)
        {
            _text = text;
        }

        public bool Contains(Vector2 point)
        {
            return point.X >= _bounds.Min.X && point.X <= _bounds.Max.X
                && point.Y >= _bounds.Min.Y && point.Y <= _bounds.Max.Y;
        }

        private void DrawTextCentered()
        {
            // The height of the text should be a fraction of the button height
            float buttonHeight = _bounds.Max.Y - _bounds.Min.Y;
            float buttonWidth = _bounds.Max.X - _bounds.Min.X;
            float textSizeFromHeight = buttonHeight * _textHeightRatio * _textScale;
            float textSizeFromWidth = buttonWidth / _text!.Length;
            float textSize = MathF.Min(textSizeFromHeight, textSizeFromWidth * 0.85f);

            // Use the new MeasureWidth to get the exact total width
            float totalWidth = Font.MeasureWidth(_text!, textSize);

            float centerX = (_bounds.Min.X + _bounds.Max.X) / 2f;
            float centerY = (_bounds.Min.Y + _bounds.Max.Y) / 2f;

            // Calculate the STARTING (bottom-left) corner of the text block
            float textX = centerX - (totalWidth / 2f);
            float textY = centerY - (textSize / 2f);

            _font.Value.Render(_text!, textX, textY, textSize);
        }

        public void UpdateBounds(Box2 newBounds)
        {
            this._bounds = newBounds;
        }

        public void DrawButtonTextOnly()
        {
            // Bypasses Draw.Sprite entirely so no raw button textures are rendered!
            if (_font.HasValue && !string.IsNullOrEmpty(_text))
            {
                DrawTextCentered();
            }
        }
    }
}
