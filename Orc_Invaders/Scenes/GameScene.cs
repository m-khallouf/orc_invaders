using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Entities;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;

namespace Orc_Invaders.Scenes
{
    internal class GameScene : Scene
    {
        private readonly Player _player;
        private Wave _currentWave;
        private readonly GameManager _gameManager;
        private readonly InputManager _inputManager;

        private int _currentWaveNumber = 1;

        public GameScene(GameManager gameManager, InputManager inputManager)
        {
            _gameManager = gameManager;
            _inputManager = inputManager;
            _player = new Player(_gameManager, _inputManager);
            _currentWave = new Wave(_player, _currentWaveNumber, _gameManager, _inputManager);
        }

        public override void Update(float deltaTime, InputManager inputManager)
        {
            if (!_currentWave.IsPaused)
            {
                _player.Update(_inputManager, deltaTime);
            }
            _currentWave.Update(deltaTime);


            if (_currentWave.IsCleared)
            {
                _currentWaveNumber++;


                if (_currentWaveNumber <= 3)
                {
                    _currentWave = new Wave(_player, _currentWaveNumber, _gameManager, _inputManager);
                }
                else
                {
                    _gameManager.SwitchScene(new MenuScene(_gameManager));
                }
            }

            if (_player.IsDead)
            {
                _gameManager.SwitchScene(new GameOverScene(_gameManager, _inputManager));
            }
        }

        public override void RenderBackground()
        {
            GL.ClearColor(Color4.CornflowerBlue);
            GL.Clear(ClearBufferMask.ColorBufferBit);
        }

        public override void Render()
        {
            _currentWave.Render(FullTextureSource);
        }

        public override void OnMouseClick(float xNormalized, float yNormalized)
        {
            _currentWave.OnMouseClick(new Vector2(xNormalized, yNormalized), _gameManager, this);
        }
    }
}