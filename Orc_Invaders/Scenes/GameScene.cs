using Framework;
using OpenTK.Mathematics;
using Orc_Invaders.Game;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal class GameScene : IScene
    {
        private readonly GameManager _gameManager;
        private readonly Texture2D _background;
        private readonly Box2 _fullScreenBounds = new(-1f, -1f, 1f, 1f);
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);

        public GameScene(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        public void Update(float deltaTime)
        {
            // TODO: Implement game logic here
        }

        public void Render()
        {
            // Draw.Sprite(_background, _fullScreenBounds, _fullTextureSource);
            // TODO: Render game objects here
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            // TODO: Handle mouse clicks in game
        }
    }
}
