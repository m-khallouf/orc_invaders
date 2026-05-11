using Framework;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Entities;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal class GameScene : IScene
    {
        private readonly Player _player;
        private readonly FirstWave _firstWave;
        private readonly GameManager _gameManager;

        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);

        public GameScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _player = new Player();
            _firstWave = new FirstWave(_player);

        }

        public void Update(float deltaTime, InputManager inputManager)
        {
            _player.Update(inputManager, deltaTime);

            _firstWave.Update(deltaTime);

            if (_player.IsDead)
            {
                _gameManager.SwitchScene(new GameOverScene(_gameManager));
            }
        }

        public void Render()
        {
            GL.ClearColor(Color4.CornflowerBlue);

            _firstWave.Render(_fullTextureSource);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            // TODO: Handle mouse clicks in game
        }
    }
}
