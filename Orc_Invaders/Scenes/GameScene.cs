using OpenTK.Mathematics;
using Orc_Invaders.Entities;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal class GameScene : Scene
    {
        private readonly Player _player;
        private Wave _currentWave;
        private WaveUI _waveUi;

        private readonly GameManager _gameManager;
        private readonly InputManager _inputManager;
        private readonly Texture2D[] _backgrounds;

        private int _currentWaveNumber = 1;

        // Zoom levels
        private const float ZoomedOutScale = 0.8f; // wave 2 zooms out to show the arena
        private const float NormalScale = 1.0f;

        // Track whether Saruman is still alive so we know when to zoom back in.
        private bool _sarumanDefeated = false;

        public GameScene(GameManager gameManager, InputManager inputManager)
        {
            _gameManager = gameManager;
            _inputManager = inputManager;

            MusicPlayer.SetVolume(0.01f);

            _backgrounds = [
                EmbeddedResource.LoadTexture("background1.jpg"),
                EmbeddedResource.LoadTexture("background2.jpg"),
                EmbeddedResource.LoadTexture("background3.jpg"),
            ];

            _player = new Player(_gameManager);
            _player.LockShootingForWaveStart();
            _currentWave = new Wave(_player, _currentWaveNumber, _gameManager);
            _waveUi = new WaveUI(_currentWave, _gameManager);
            WireWaveUIEvents(inputManager);

        }

        public override void Update(float deltaTime, InputManager inputManager)
        {
            if (_currentWave.State != Wave.WaveState.Paused)
                _player.Update(_inputManager, deltaTime);

            _currentWave.Update(deltaTime);

            // Wave 2: zoom management
            // Zoom out when wave 2 gameplay begins, zoom back in once Saruman is gone.
            if (_currentWaveNumber == 2)
            {
                // Check if there's still a boss enemy alive (using DisplaysHealthBar property)
                bool bossAlive = _currentWave.Enemies.Any(e => e.DisplaysHealthBar && !e.IsDead);

                if (_currentWave.State == Wave.WaveState.Playing && bossAlive)
                {
                    // Zoom out while boss is alive and the wave is active
                    _gameManager.ZoomTo(ZoomedOutScale);
                }
                else if (!bossAlive && !_sarumanDefeated)
                {
                    // Boss just died — zoom back in and record it so we don't
                    // keep resetting the target every frame.
                    _sarumanDefeated = true;
                    _gameManager.ZoomTo(NormalScale);
                }
            }

            if (_currentWave.IsCleared)
            {
                _gameManager.ZoomTo(NormalScale);

                _currentWaveNumber++;

                if (_currentWaveNumber <= 3)
                {
                    _player.LockShootingForWaveStart();

                    _player.ClearProjectiles();

                    _currentWave = new Wave(
                        _player,
                        _currentWaveNumber,
                        _gameManager
                    );

                    _waveUi = new WaveUI(_currentWave, _gameManager);
                    WireWaveUIEvents(inputManager);
                }
                else
                {
                    _gameManager.SwitchScene(new MenuScene(_gameManager));
                }
            }


            if (_player.IsDead)
            {
                _gameManager.ZoomTo(NormalScale);
                _gameManager.SwitchScene(new GameOverScene(_gameManager, _inputManager));
            }
        }

        public override void RenderBackground()
        {
            int idx = Math.Clamp(_currentWaveNumber - 1, 0, _backgrounds.Length - 1);
            Draw.Sprite(_backgrounds[idx], FullScreenBounds, FullTextureSource);
        }

        public override void Render()
        {
            bool isGameplayActive = _currentWave.State == Wave.WaveState.Playing ||
                                   (_currentWave.State == Wave.WaveState.Paused && !_currentWave.IsCleared);

            _player.Render(FullTextureSource);

            if (isGameplayActive)
            {
                foreach (var enemy in _currentWave.Enemies)
                    enemy.Render(FullTextureSource);

                foreach (var weapon in _currentWave.Weapons)
                    weapon.Render(FullTextureSource);
            }

            _waveUi.RenderUIElements();
        }

        public override void OnMouseClick(float xNormalized, float yNormalized)
        {
            _waveUi.HandleMouseClick(new Vector2(xNormalized, yNormalized));
        }

        private void WireWaveUIEvents(InputManager inputManager)
        {
            _waveUi.RetryRequested += () =>
            {
                _gameManager.ZoomTo(NormalScale);
                _gameManager.SwitchScene(new GameScene(_gameManager, inputManager));
            };
            _waveUi.QuitRequested += () =>
            {
                _gameManager.ZoomTo(NormalScale);
                _gameManager.SwitchScene(new MenuScene(_gameManager));
            };
        }
    }
}