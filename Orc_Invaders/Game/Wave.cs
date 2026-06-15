using Framework;
using OpenTK.Graphics.OpenGL; // Added for drawing the pause overlay color
using OpenTK.Mathematics;
using Orc_Invaders.Game;
using Orc_Invaders.Scenes;
using Orc_Invaders.UI;

namespace Orc_Invaders.Entities
{
    internal class Wave
    {
        public enum WaveState
        {
            IntroText,
            PlayerEntrance,
            Playing,
            Paused
        }

        private WaveState _state = WaveState.IntroText;
        private WaveState _previousState;
        private float _introTimer = 0f;

        private const float IntroTextDuration = 3.0f;
        private const float PlayerPreparationDuration = 1.5f;

        private readonly List<Enemy> _enemies = new();
        private readonly List<Weapon> _weapons = new();
        private readonly Player _player;
        private readonly int _waveNumber;

        private float _timer = 0f;
        private float _sauronTimer = 0f;
        private const float WeaponSpawnDelay = 2f;
        private const float SauronWeaponSpawnDelay = 0.5f;
        private const float WeaponSize = 0.05f;
        private readonly Font _font;
        private const uint FontColumns = 8;
        private const uint FontRows = 12;
        private const float FontY = 0.3f;
        private const float FontX = 0.3f;
        private const float FontScale = 0.1f;

        private readonly Button _gearButton;
        private readonly Box2 _gearButtonBounds = new(1f, 1f, 0.85f, 0.75f);

        private readonly Button _retryButton;
        private readonly Button _quitButton;
        private readonly Box2 _retryButtonBounds = new(-0.20f, -0.25f, 0.20f, -0.05f);
        private readonly Box2 _quitButtonBounds = new(-0.20f, -0.48f, 0.20f, -0.28f);

        private readonly Box2 _fullScreenBounds = new(-2f, -1f, 2f, 1f);

        public bool IsCleared => _state == WaveState.Playing && _enemies.Count == 0;
        public bool IsPaused => _state == WaveState.Paused; // Expose pause state to your GameScene if needed

        // Keep player visible if paused or in action phases
        public bool ShowPlayer => _state >= WaveState.PlayerEntrance || _waveNumber > 1 || _state == WaveState.Paused;

        public Wave(Player player, int waveNumber)
        {
            _player = player;
            _waveNumber = waveNumber;
            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"), FontColumns, FontRows);

            _gearButton = new Button("gear.png", _gearButtonBounds, null, null);
            _retryButton = new Button("restart.png", _retryButtonBounds, null, null);
            _quitButton = new Button("quit.png", _quitButtonBounds, null, null);

            if (waveNumber == 1)
            {
                Enemy.CreateWave(_enemies, 5, -1f, 0.3f, 0.8f, 0.08f, Enemy.EnemyType.Orc);
            }
            else if (waveNumber == 2)
            {
                Enemy.CreateWave(_enemies, 1, -1f, 0.3f, 0.8f, 0.13f, Enemy.EnemyType.Saruman);
                Enemy.CreateWave(_enemies, 5, -1f, 0.3f, 0.5f, 0.08f, Enemy.EnemyType.Orc);
                Enemy.CreateWave(_enemies, 5, -1f, 0.3f, 0.3f, 0.08f, Enemy.EnemyType.Orc);
            }
            else if (waveNumber == 3)
            {
                Enemy.CreateWave(_enemies, 1, -1f, 0.3f, 0.8f, 0.15f, Enemy.EnemyType.Sauron);
            }

        }

        // Call this from your GameScene's OnMouseClick event!
        public void OnMouseClick(Vector2 mousePos, GameManager gameManager, GameScene currentScene)
        {
            if (_gearButton.Contains(mousePos))
            {
                TogglePause();
            }

            if (_state == WaveState.Paused)
            {
                if (_retryButton.Contains(mousePos))
                {
                    // Restart the current wave by reinitializing it
                    gameManager.SwitchScene(new GameScene(gameManager));
                    return;
                }
                if (_quitButton.Contains(mousePos))
                {
                    // Quit to main menu or exit game
                    gameManager.SwitchScene(new MenuScene(gameManager));
                    return;
                }
            }
        }

        private void TogglePause()
        {
            if (_state == WaveState.Paused)
            {
                // Resume the game back to whatever it was doing
                _state = _previousState;
            }
            else
            {
                // Pause the game and remember current action state
                _previousState = _state;
                _state = WaveState.Paused;
            }
        }

        public void Update(float deltaTime)
        {
            // --- STATE MACHINE ROUTING ---
            switch (_state)
            {
                case WaveState.Paused:
                    return; // Completely freezes updates, animations, physics, and gameplay timers

                case WaveState.IntroText:
                    _introTimer += deltaTime;
                    if (_introTimer >= IntroTextDuration)
                    {
                        _state = WaveState.PlayerEntrance;
                        _introTimer = 0f;
                    }
                    return;

                case WaveState.PlayerEntrance:
                    _introTimer += deltaTime;
                    if (_introTimer >= PlayerPreparationDuration)
                    {
                        _state = WaveState.Playing;
                    }
                    return;

                case WaveState.Playing:
                    ExecuteStandardGameplay(deltaTime);
                    break;
            }
        }

        private void ExecuteStandardGameplay(float deltaTime)
        {
            _timer += deltaTime;
            _sauronTimer += deltaTime;

            foreach (var enemy in _enemies)
                enemy.UpdateAnimation(deltaTime, speed: enemy.Type == Enemy.EnemyType.Sauron ? 0.7f : 0.3f);

            foreach (var enemy in _enemies)
            {
                if (enemy.CollisionShape.Intersects(_player.CollisionShape))
                    _player.TakeDamage();
            }

            if (_timer >= WeaponSpawnDelay)
            {
                foreach (var enemy in _enemies)
                {
                    if (enemy.Type == Enemy.EnemyType.Sauron) continue;
                    string weaponTexture = enemy.Type switch
                    {
                        Enemy.EnemyType.Saruman => "orbitSaruman.png",
                        Enemy.EnemyType.Sauron => "eyeSauron.png",
                        Enemy.EnemyType.Orc => "sword.png",

                    };
                    _weapons.Add(new Weapon(enemy.bounds.Center, WeaponSize, weaponTexture));
                }
                _timer = 0f;
            }

            if (_sauronTimer >= SauronWeaponSpawnDelay)
            {
                foreach (var enemy in _enemies)
                {
                    if (enemy.Type != Enemy.EnemyType.Sauron) continue;
                    _weapons.Add(new Weapon(enemy.bounds.Center, WeaponSize, "eyeSauron.png"));
                }
                _sauronTimer = 0f;
            }

            _weapons.RemoveAll(w => w.IsOutOfBounds);
            foreach (var weapon in _weapons)
                weapon.Fall(deltaTime);

            foreach (var weapon in _weapons)
            {
                if (weapon.CollisionShape.Intersects(_player.CollisionShape))
                    _player.TakeDamage();
            }

            foreach (var bullet in _player.Bullets)
            {
                if (!bullet.IsActive) continue;
                foreach (var enemy in _enemies)
                {
                    if (enemy.IsDead) continue;
                    if (enemy.CollisionShape.Intersects(bullet.CollisionShape))
                    {
                        enemy.TakeDamage(1);
                        bullet.Deactivate();
                        break;
                    }
                }
            }
            _enemies.RemoveAll(e => e.IsDead);
        }

        public void Render(Box2 texSource)
        {
            // 1. Render game world objects under the camera's aspect scale
            if (ShowPlayer)
            {
                _player.Render(texSource);
            }

            if (_state == WaveState.Playing || (_state == WaveState.Paused && _previousState == WaveState.Playing))
            {
                foreach (var enemy in _enemies)
                    Draw.Sprite(enemy.enemyTexture, enemy.bounds, texSource);

                foreach (var weapon in _weapons)
                    weapon.Render(texSource);
            }

            if (_state == WaveState.IntroText)
            {
                string text = $"WAVE {_waveNumber}";
                _font.Draw(text, FontX, FontY, FontScale);
            }

            if (_state == WaveState.Paused)
            {
                GL.Enable(EnableCap.Blend);
                GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
                GL.Color4(0f, 0f, 0f, 0.6f);

                GL.BindTexture(TextureTarget.Texture2D, 0);
                Draw.Rectangle(_fullScreenBounds, new Box2(0, 0, 1, 1));

                GL.Color4(1f, 1f, 1f, 1f);

                string pauseText = "GAME PAUSED";
                string resumePrompt = "CLICK GEAR AGAIN TO RESUME";

                float pWidth = Font.MeasureWidth(pauseText, 0.08f);
                float rWidth = Font.MeasureWidth(resumePrompt, 0.04f);

                _font.Draw(pauseText, -pWidth / 2f, 0.2f, 0.08f);
                _font.Draw(resumePrompt, -rWidth / 2f, 0f, 0.04f);

                _retryButton.DrawButton();
                _quitButton.DrawButton();
            }

            _gearButton.DrawButton();
            _player.HealthSystem.Render();
        }
    }
}