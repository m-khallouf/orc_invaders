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

        private readonly Box2 _fullScreenBounds = new(-1f, -1f, 1f, 1f);
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);

        // Calculated bounds using constants
        private readonly Box2 _playButtonBounds = new(
            -PlayButtonWidth / 2f,
            PlayButtonYOffset,
            PlayButtonWidth / 2f,
            PlayButtonYOffset + PlayButtonHeight
        );

        private readonly Font font = new(EmbeddedResource.LoadTexture("ascii.png"), FontColumns, FontRows);

        public MenuScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _background = EmbeddedResource.LoadTexture("background.png");
            _playButton = new Button("normal_button.png", _playButtonBounds, font, "PLAY");
        }

        public void Update(float deltaTime) { }

        public void Render()
        {
            Draw.Sprite(_background, _fullScreenBounds, _fullTextureSource);

            _playButton.DrawButton();

            font.Draw("Orc Invaders", TitleXPos, TitleYPos, TitleFontSize);
        }
    }
}