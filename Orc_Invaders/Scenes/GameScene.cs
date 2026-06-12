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
        private Wave _currentWave;
        private readonly GameManager _gameManager;

        private int _currentWaveNumber = 1;
        private readonly Box2 _fullTextureSource = new(0f, 0f, 1f, 1f);

        public GameScene(GameManager gameManager)
        {
            _gameManager = gameManager;
            _player = new Player();

            _currentWave = new Wave(_player, _currentWaveNumber);
        }

        public void Update(float deltaTime, InputManager inputManager)
        {
            if (!_currentWave.IsPaused)
            {
                _player.Update(inputManager, deltaTime);
            }
            _currentWave.Update(deltaTime);


            if (_currentWave.IsCleared)
            {
                _currentWaveNumber++;


                if (_currentWaveNumber <= 2)
                {
                    _currentWave = new Wave(_player, _currentWaveNumber);
                }
                else
                {
                    _gameManager.SwitchScene(new MenuScene(_gameManager));
                }
            }

            if (_player.IsDead)
            {
                _gameManager.SwitchScene(new GameOverScene(_gameManager));
            }
        }

        public void Render()
        {
            GL.ClearColor(Color4.CornflowerBlue);
            _currentWave.Render(_fullTextureSource);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            _player.Shoot();
            _currentWave.OnMouseClick(new Vector2(xNormalized, yNormalized), _gameManager, this);
        }
    }
}