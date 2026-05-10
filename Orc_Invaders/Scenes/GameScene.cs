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
        private readonly Texture2D _orcStart;
        private readonly Box2 _fullScreenBounds = new(-1f, -1f, 1f, 1f);
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);
        private Box2 _gandalfBounds;
        private readonly Box2 _orcBounds;

        public GameScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _gandalfStart = EmbeddedResource.LoadTexture("gandalfStart.png");
            _orcStart = EmbeddedResource.LoadTexture("orcStart.png");
            const float gandalfSize = 0.2f;
            const float gandalfX = 0f;
            const float gandalfY = -0.8f;
            _gandalfBounds = new Box2(
                gandalfX - gandalfSize,
                gandalfY - gandalfSize,
                gandalfX + gandalfSize,
                gandalfY + gandalfSize
            );
            const float orcSize = 0.1f;
            const float orcX = 0f;
            const float orcY = 0.8f;
            _orcBounds = new Box2(
                orcX - orcSize,
                orcY - orcSize,
                orcX + orcSize,
                orcY + orcSize
            );
        }

        public void Update(float deltaTime, Framework.InputManager inputManager)
        {
            var movement = inputManager.GetMovementVector();
            if (movement.LengthSquared <= 0f) return;

            const float speed = 1f;
            var delta = movement * speed * deltaTime;
            _gandalfBounds = new Box2(
                _gandalfBounds.Min + delta,
                _gandalfBounds.Max + delta
            );
        }

        public void Render()
        {
            // Draw.Sprite(_background, _fullScreenBounds, _fullTextureSource);
            // TODO: Render game objects here
            GL.ClearColor(Color4.CornflowerBlue);
            GL.Clear(ClearBufferMask.ColorBufferBit);
            Draw.Sprite(_gandalfStart, _gandalfBounds, _fullTextureSource);
            Draw.Sprite(_orcStart, _orcBounds, _fullTextureSource);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            // TODO: Handle mouse clicks in game
        }
    }
}
