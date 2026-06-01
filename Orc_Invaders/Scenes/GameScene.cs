using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Entities;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;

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
            float aspect = _gameManager.GetAspect();
            var aspectScale = Zenseless.OpenTK.Transformation2d.Scale(1f / aspect, 1f);
            GL.LoadMatrix(ref aspectScale);
            _firstWave.Render(_fullTextureSource);
            var identity = Matrix4.Identity;
            GL.LoadMatrix(ref identity);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            // TODO: Handle mouse clicks in game
            _player.Shoot();
        }
    }
}
