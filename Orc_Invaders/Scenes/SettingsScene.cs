using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;
using Orc_Invaders.UI;
using System;
using static Orc_Invaders.Framework.LanguageManager;

namespace Orc_Invaders.Scenes
{
    internal class SettingsScene : Scene
    {
        private readonly GameManager _gameManager;
        private readonly Font _font;

        private readonly Button _backButton;
        private readonly Button _saveButton;

        private const float RowUpY = 0.35f;
        private const float RowDownY = 0.20f;
        private const float RowLeftY = 0.05f;
        private const float RowRightY = -0.10f;
        private const float RowShootY = -0.25f;

        private const float Col1X = -0.50f;
        private const float Col2X = 0.00f;
        private const float Col3X = 0.35f;

        private readonly Box2 _changeUpBounds = new(Col3X, RowUpY, Col3X + 0.25f, RowUpY + 0.06f);
        private readonly Box2 _changeDownBounds = new(Col3X, RowDownY, Col3X + 0.25f, RowDownY + 0.06f);
        private readonly Box2 _changeLeftBounds = new(Col3X, RowLeftY, Col3X + 0.25f, RowLeftY + 0.06f);
        private readonly Box2 _changeRightBounds = new(Col3X, RowRightY, Col3X + 0.25f, RowRightY + 0.06f);
        private readonly Box2 _changeShootBounds = new(Col3X, RowShootY, Col3X + 0.25f, RowShootY + 0.06f);

        private readonly Box2 _radioEnBounds = new(-0.35f, -0.52f, -0.15f, -0.42f);
        private readonly Box2 _radioDeBounds = new(-0.10f, -0.52f, 0.10f, -0.42f);
        private readonly Box2 _radioElBounds = new(0.15f, -0.52f, 0.35f, -0.42f);

        private readonly Box2 _backBounds = new(-0.85f, -0.85f, -0.55f, -0.73f);
        private readonly Box2 _saveBounds = new(0.55f, -0.85f, 0.85f, -0.73f);

        private string _bindingTarget = "";
        private Keys _tempUp, _tempDown, _tempLeft, _tempRight, _tempShoot;
        private Language _tempLanguage;

        private static readonly Keys[] AllKeys = (Keys[])Enum.GetValues(typeof(Keys));

        public SettingsScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"));
            var text = LanguageManager.Get(_gameManager.Settings.Language);

            _backButton = new Button("button.png", _backBounds, _font, text.Settings.Back, textSize: 0.04f);
            _saveButton = new Button("button.png", _saveBounds, _font, text.Settings.Save, textSize: 0.04f);

            _tempUp = _gameManager.Settings.MoveUp;
            _tempDown = _gameManager.Settings.MoveDown;
            _tempLeft = _gameManager.Settings.MoveLeft;
            _tempRight = _gameManager.Settings.MoveRight;
            _tempShoot = _gameManager.Settings.Shoot;
            _tempLanguage = _gameManager.Settings.Language;
        }

        public override void Update(float deltaTime, InputManager inputManager)
        {
            if (!string.IsNullOrEmpty(_bindingTarget))
            {
                foreach (Keys key in AllKeys)
                {
                    if (key != Keys.Unknown && inputManager.IsKeyPressed(key))
                    {
                        if (_bindingTarget == "UP") _tempUp = key;
                        if (_bindingTarget == "DOWN") _tempDown = key;
                        if (_bindingTarget == "LEFT") _tempLeft = key;
                        if (_bindingTarget == "RIGHT") _tempRight = key;
                        if (_bindingTarget == "SHOOT") _tempShoot = key;

                        _bindingTarget = "";
                        break;
                    }
                }
            }
        }

        public override void RenderBackground()
        {
            GL.ClearColor(0f, 0f, 0f, 1f);
            GL.Clear(ClearBufferMask.ColorBufferBit);
        }

        public override void Render()
        {
            GL.PushMatrix();
            var uiMat = _gameManager.UiMatrix;
            GL.LoadMatrix(ref uiMat);

            float textSize = 0.035f;
            float titleSize = 0.05f;
            var text = LanguageManager.Get(_gameManager.Settings.Language);

            float titleWidth = Font.MeasureWidth(text.Settings.Title, titleSize);
            _font.Render(text.Settings.Title, -titleWidth / 2f, 0.65f, titleSize);

            _font.Render(text.Settings.MoveUp, Col1X, RowUpY, textSize);
            _font.Render(_tempUp.ToString(), Col2X, RowUpY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowUpY, textSize);

            _font.Render(text.Settings.MoveDown, Col1X, RowDownY, textSize);
            _font.Render(_tempDown.ToString(), Col2X, RowDownY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowDownY, textSize);

            _font.Render(text.Settings.MoveLeft, Col1X, RowLeftY, textSize);
            _font.Render(_tempLeft.ToString(), Col2X, RowLeftY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowLeftY, textSize);

            _font.Render(text.Settings.MoveRight, Col1X, RowRightY, textSize);
            _font.Render(_tempRight.ToString(), Col2X, RowRightY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowRightY, textSize);

            _font.Render(text.Settings.Shoot, Col1X, RowShootY, textSize);
            _font.Render(_tempShoot.ToString(), Col2X, RowShootY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowShootY, textSize);

            float langLabelWidth = Font.MeasureWidth(text.Settings.Language, 0.03f);
            _font.Render(text.Settings.Language, -langLabelWidth / 2f, -0.40f, 0.03f);

            _font.Render(_tempLanguage == Language.English ? "[X] EN" : "[ ] EN", _radioEnBounds.Min.X, _radioEnBounds.Min.Y, textSize);
            _font.Render(_tempLanguage == Language.German ? "[X] DE" : "[ ] DE", _radioDeBounds.Min.X, _radioDeBounds.Min.Y, textSize);
            _font.Render(_tempLanguage == Language.Elvish ? "[X] EL" : "[ ] EL", _radioElBounds.Min.X, _radioElBounds.Min.Y, textSize);

            // Framework specific UI items mapped onto your raw viewport placement constraints
            _font.Render(text.Settings.Back, _backBounds.Min.X, _backBounds.Min.Y, 0.04f);
            _font.Render(text.Settings.Save, _saveBounds.Min.X, _saveBounds.Min.Y, 0.04f);

            if (!string.IsNullOrEmpty(_bindingTarget))
            {
                string notice = $"PRESS ANY KEY TO REBIND: {_bindingTarget}...";
                float noticeWidth = Font.MeasureWidth(notice, 0.03f);
                _font.Render(notice, -noticeWidth / 2f, -0.62f, 0.03f);
            }

            GL.PopMatrix();
        }

        public override void OnMouseClick(float xNormalized, float yNormalized)
        {
            // Since UiMatrix = Scale(_invAspectRatio, 1f, 1f), your X coordinates are multiplied by _invAspectRatio.
            // To bring the incoming mouse coordinates into alignment, we must DIVIDE the incoming X by _invAspectRatio!
            float correctedMouseX = xNormalized;
            if (_gameManager.InvAspectRatio != 0)
            {
                correctedMouseX = xNormalized / _gameManager.InvAspectRatio;
            }

            Vector2 mousePos = new(correctedMouseX, yNormalized);
            Vector2 rawMousePos = new(xNormalized, yNormalized);

            // Handle your layout buttons based on bounds verification tracking paths
            if (_backButton.Contains(rawMousePos) || _backButton.Contains(mousePos))
            {
                _gameManager.SwitchScene(new MenuScene(_gameManager));
                return;
            }

            if (_saveButton.Contains(rawMousePos) || _saveButton.Contains(mousePos))
            {
                _gameManager.Settings.MoveUp = _tempUp;
                _gameManager.Settings.MoveDown = _tempDown;
                _gameManager.Settings.MoveLeft = _tempLeft;
                _gameManager.Settings.MoveRight = _tempRight;
                _gameManager.Settings.Shoot = _tempShoot;
                _gameManager.Settings.Language = _tempLanguage;

                _gameManager.SwitchScene(new MenuScene(_gameManager));
                return;
            }

            if (HitTest(_changeUpBounds, mousePos)) _bindingTarget = "UP";
            if (HitTest(_changeDownBounds, mousePos)) _bindingTarget = "DOWN";
            if (HitTest(_changeLeftBounds, mousePos)) _bindingTarget = "LEFT";
            if (HitTest(_changeRightBounds, mousePos)) _bindingTarget = "RIGHT";
            if (HitTest(_changeShootBounds, mousePos)) _bindingTarget = "SHOOT";

            if (HitTest(_radioEnBounds, mousePos)) _tempLanguage = Language.English;
            if (HitTest(_radioDeBounds, mousePos)) _tempLanguage = Language.German;
            if (HitTest(_radioElBounds, mousePos)) _tempLanguage = Language.Elvish;
        }

        public Language GetCurrentLanguage() => _tempLanguage;

        private static bool HitTest(Box2 bounds, Vector2 point) =>
            point.X >= bounds.Min.X && point.X <= bounds.Max.X &&
            point.Y >= bounds.Min.Y && point.Y <= bounds.Max.Y;
    }
}