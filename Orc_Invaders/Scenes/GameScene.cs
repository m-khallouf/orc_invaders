using Framework;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Game;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal class GameScene : IScene
    {
        private readonly GameManager _gameManager;
        private readonly Texture2D _background;
        private readonly Texture2D _gandalfStart;
        private readonly Box2 _fullScreenBounds = new(-1f, -1f, 1f, 1f);
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);
        private readonly Box2 _gandalfBounds;


        public GameScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _gandalfStart = EmbeddedResource.LoadTexture("gandalfStart.png");
            const float gandalfSize = 0.2f;
            const float gandalfX = 0f;
            const float gandalfY = -0.8f;
            _gandalfBounds = new Box2(
                gandalfX - gandalfSize,
                gandalfY - gandalfSize,
                gandalfX + gandalfSize,
                gandalfY + gandalfSize
            );
        }

        public void Update(float deltaTime)
        {
            // TODO: Implement game logic here
        }

        public void Render()
        {
            // Draw.Sprite(_background, _fullScreenBounds, _fullTextureSource);
            // TODO: Render game objects here
            GL.ClearColor(Color4.CornflowerBlue);
            GL.Clear(ClearBufferMask.ColorBufferBit);
            Draw.Sprite(_gandalfStart, _gandalfBounds, _fullTextureSource);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            // TODO: Handle mouse clicks in game
        }
    }
}
