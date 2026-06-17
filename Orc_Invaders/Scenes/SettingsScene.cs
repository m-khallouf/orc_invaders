using Orc_Invaders.Framework;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Orc_Invaders.Game;
using Orc_Invaders.UI;

namespace Orc_Invaders.Scenes
{
    internal class SettingsScene : Scene
    {
        private readonly GameManager _gameManager;
        private readonly Font _font;

        // Interactive "CHANGE" Target Buttons (No textures needed)
        private readonly Button _changeUpButton;
        private readonly Button _changeDownButton;
        private readonly Button _changeLeftButton;
        private readonly Button _changeRightButton;
        private readonly Button _changeShootButton;

        // Interactive Navigation Control Buttons
        private readonly Button _backButton;
        private readonly Button _saveButton;

        // Uniform Vertical Spacing Rules (Y coordinates for rows)
        private const float RowUpY = 0.35f;
        private const float RowDownY = 0.20f;
        private const float RowLeftY = 0.05f;
        private const float RowRightY = -0.10f;
        private const float RowShootY = -0.25f;

        // Fixed X alignment positions for left-aligned columns
        private const float Col1X = -0.50f; // Action Labels
        private const float Col2X = 0.00f; // Key Labels
        private const float Col3X = 0.35f; // "CHANGE" Interactive Bounds

        // Explicit hit boxes for clicking "CHANGE" based on Column 3 positioning
        private readonly Box2 _changeUpBounds = new(Col3X, RowUpY, Col3X + 0.25f, RowUpY + 0.06f);
        private readonly Box2 _changeDownBounds = new(Col3X, RowDownY, Col3X + 0.25f, RowDownY + 0.06f);
        private readonly Box2 _changeLeftBounds = new(Col3X, RowLeftY, Col3X + 0.25f, RowLeftY + 0.06f);
        private readonly Box2 _changeRightBounds = new(Col3X, RowRightY, Col3X + 0.25f, RowRightY + 0.06f);
        private readonly Box2 _changeShootBounds = new(Col3X, RowShootY, Col3X + 0.25f, RowShootY + 0.06f);

        // Language Select Radio Interaction Hitboxes
        private readonly Box2 _radioEnBounds = new(-0.35f, -0.52f, -0.15f, -0.42f);
        private readonly Box2 _radioDeBounds = new(-0.10f, -0.52f, 0.10f, -0.42f);
        private readonly Box2 _radioElBounds = new(0.15f, -0.52f, 0.35f, -0.42f);

        private readonly Box2 _backBounds = new(-0.85f, -0.85f, -0.55f, -0.73f);
        private readonly Box2 _saveBounds = new(0.55f, -0.85f, 0.85f, -0.73f);

        // Configuration State Tracking variables
        private string _bindingTarget = "";
        private Keys _tempUp = Keys.W, _tempDown = Keys.S, _tempLeft = Keys.A, _tempRight = Keys.D, _tempShoot = Keys.Space;
        private Language _tempLanguage;

        public SettingsScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"));
            var text = LanguageManager.Get(_gameManager.Settings.Language);

            string dummyTex = "ascii.png";

            // Create buttons using the corrected, distinct column alignment positions
            _changeUpButton = new Button(dummyTex, _changeUpBounds, _font, text.Settings.Change, textSize: 0.035f);
            _changeDownButton = new Button(dummyTex, _changeDownBounds, _font, text.Settings.Change, textSize: 0.035f);
            _changeLeftButton = new Button(dummyTex, _changeLeftBounds, _font, text.Settings.Change, textSize: 0.035f);
            _changeRightButton = new Button(dummyTex, _changeRightBounds, _font, text.Settings.Change, textSize: 0.035f);
            _changeShootButton = new Button(dummyTex, _changeShootBounds, _font, text.Settings.Change, textSize: 0.035f);

            _backButton = new Button(dummyTex, _backBounds, _font, text.Settings.Back, textSize: 0.04f);
            _saveButton = new Button(dummyTex, _saveBounds, _font, text.Settings.Save, textSize: 0.04f);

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
                foreach (Keys key in Enum.GetValues(typeof(Keys)))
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
            GL.LoadIdentity(); // Flat screen space

            float textSize = 0.035f;
            var text = LanguageManager.Get(_gameManager.Settings.Language);

            // --- 1. TITLE CENTERED MANUALLY ---
            float titleSize = 0.05f;
            float titleWidth = Font.MeasureWidth(text.Settings.Title, titleSize);
            // Center title on X axis, place its bottom baseline explicitly at 0.65f
            _font.Render(text.Settings.Title, -titleWidth / 2f, 0.65f, titleSize);

            // --- 2. THE GRID ROWS (Everything shares the exact same baseline Row Y!) ---

            // ROW 1: UP
            _font.Render(text.Settings.MoveUp, Col1X, RowUpY, textSize);
            _font.Render(_tempUp.ToString(), Col2X, RowUpY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowUpY, textSize); // Render directly on the same baseline!

            // ROW 2: DOWN
            _font.Render(text.Settings.MoveDown, Col1X, RowDownY, textSize);
            _font.Render(_tempDown.ToString(), Col2X, RowDownY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowDownY, textSize);

            // ROW 3: LEFT
            _font.Render(text.Settings.MoveLeft, Col1X, RowLeftY, textSize);
            _font.Render(_tempLeft.ToString(), Col2X, RowLeftY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowLeftY, textSize);

            // ROW 4: RIGHT
            _font.Render(text.Settings.MoveRight, Col1X, RowRightY, textSize);
            _font.Render(_tempRight.ToString(), Col2X, RowRightY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowRightY, textSize);

            // ROW 5: SHOOT
            _font.Render(text.Settings.Shoot, Col1X, RowShootY, textSize);
            _font.Render(_tempShoot.ToString(), Col2X, RowShootY, textSize);
            _font.Render(text.Settings.Change, Col3X, RowShootY, textSize);


            // --- 3. LANGUAGE SECTION ---
            float langLabelWidth = Font.MeasureWidth(text.Settings.Language, 0.03f);
            _font.Render(text.Settings.Language, -langLabelWidth / 2f, -0.40f, 0.03f);

            _font.Render(_tempLanguage == Language.English ? "[X] EN" : "[ ] EN", _radioEnBounds.Min.X, _radioEnBounds.Min.Y, textSize);
            _font.Render(_tempLanguage == Language.German ? "[X] DE" : "[ ] DE", _radioDeBounds.Min.X, _radioDeBounds.Min.Y, textSize);
            _font.Render(_tempLanguage == Language.Elvish ? "[X] EL" : "[ ] EL", _radioElBounds.Min.X, _radioElBounds.Min.Y, textSize);


            // --- 4. BOTTOM CONTROLS ---
            // Render directly using raw coordinate placements matching your hit detection bounds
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
            Vector2 mousePos = new(xNormalized, yNormalized);

            if (_backButton.Contains(mousePos))
            {
                _gameManager.SwitchScene(new MenuScene(_gameManager));
                return;
            }

            if (_saveButton.Contains(mousePos))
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

            // Route "CHANGE" actions using precise bounding column rules
            if (_changeUpButton.Contains(mousePos)) _bindingTarget = "UP";
            if (_changeDownButton.Contains(mousePos)) _bindingTarget = "DOWN";
            if (_changeLeftButton.Contains(mousePos)) _bindingTarget = "LEFT";
            if (_changeRightButton.Contains(mousePos)) _bindingTarget = "RIGHT";
            if (_changeShootButton.Contains(mousePos)) _bindingTarget = "SHOOT";

            // Process Language Radio Toggles
            if (mousePos.X >= _radioEnBounds.Min.X && mousePos.X <= _radioEnBounds.Max.X && mousePos.Y >= _radioEnBounds.Min.Y && mousePos.Y <= _radioEnBounds.Max.Y)
                _tempLanguage = Language.English;
            if (mousePos.X >= _radioDeBounds.Min.X && mousePos.X <= _radioDeBounds.Max.X && mousePos.Y >= _radioDeBounds.Min.Y && mousePos.Y <= _radioDeBounds.Max.Y)
                _tempLanguage = Language.German;
            if (mousePos.X >= _radioElBounds.Min.X && mousePos.X <= _radioElBounds.Max.X && mousePos.Y >= _radioElBounds.Min.Y && mousePos.Y <= _radioElBounds.Max.Y)
                _tempLanguage = Language.Elvish;
        }

        public Language GetCurrentLanguage()
        {
            return _tempLanguage;
        }
    }
}