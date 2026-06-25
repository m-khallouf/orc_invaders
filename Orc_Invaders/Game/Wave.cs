using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Entities;
using Orc_Invaders.Framework;
using Orc_Invaders.Scenes;
using Orc_Invaders.UI;
using Zenseless.OpenTK;

namespace Orc_Invaders.Game
{
    internal class Wave
    {
        private readonly GameManager _gameManager;
        private readonly InputManager _inputManager;
        public enum WaveState { IntroText, PlayerEntrance, Playing, Paused }

        private WaveState _state = WaveState.IntroText;
        private WaveState _previousState;

        // timers & settings
        private float _introTimer = 0f;
        private float _timer = 0f;
        private float _sauronTimer = 0f;

        private const float IntroTextDuration = 3.0f;
        private const float PlayerPreparationDuration = 1.5f;
        private const float WeaponSpawnDelay = 2f;
        private const float SauronWeaponSpawnDelay = 0.75f;
        private const float SauronMoveSpeed = 0.3f;
        private const float SauronWeaponSpeed = 0.6f;

        private readonly List<Enemy> _enemies = [];
        private readonly List<Projectile> _weapons = [];
        private readonly Player _player;
        private readonly int _waveNumber;

        private const float WeaponSize = 0.05f;
        private readonly Font _font;
        private readonly Texture2D _enemyHealthBarTexture;

        private readonly Button _gearButton;
        private Box2 _gearButtonBounds = new(0.82f, 0.82f, 0.95f, 0.95f);

        private readonly Button _retryButton;
        private readonly Button _quitButton;
        private readonly Box2 _retryButtonBounds = new(-0.20f, -0.25f, 0.20f, -0.05f);
        private readonly Box2 _quitButtonBounds = new(-0.20f, -0.48f, 0.20f, -0.28f);

        private readonly Box2 _fullScreenBounds = new(-1f, -1f, 1f, 1f);

        public bool IsCleared => _state == WaveState.Playing && _enemies.Count == 0;
        public bool IsPaused => _state == WaveState.Paused; // Expose pause state to your GameScene if needed

        // Keep player visible if paused or in action phases
        public bool ShowPlayer => _state >= WaveState.PlayerEntrance || _waveNumber > 1 || _state == WaveState.Paused;

        public Wave(Player player, int waveNumber, GameManager gameManager, InputManager inputManager)
        {
            _player = player;
            _waveNumber = waveNumber;
            _gameManager = gameManager;
            _inputManager = inputManager;
            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"));
            _enemyHealthBarTexture = EmbeddedResource.LoadTexture("healthBar.png");

            _gearButton = new Button("gear.png", _gearButtonBounds, null, null);
            _retryButton = new Button("restart.png", _retryButtonBounds, null, null);
            _quitButton = new Button("quit.png", _quitButtonBounds, null, null);

            InitializeEnemies();

        }

        private void InitializeEnemies()
        {
            switch (_waveNumber)
            {
                case 1:
                    Enemy.CreateWave(_enemies, 5, -1f, 0.3f, 0.8f, 0.08f, Enemy.EnemyType.Orc);
                    break;
                case 2:
                    Enemy.CreateWave(_enemies, 1, -1f, 0.3f, 0.8f, 0.13f, Enemy.EnemyType.Saruman);
                    Enemy.CreateWave(_enemies, 5, -1f, 0.3f, 0.5f, 0.08f, Enemy.EnemyType.Orc);
                    Enemy.CreateWave(_enemies, 5, -1f, 0.3f, 0.3f, 0.08f, Enemy.EnemyType.Orc);
                    break;
                case 3:
                    Enemy.CreateWave(_enemies, 1, -1f, 0.3f, 0.8f, 0.15f, Enemy.EnemyType.Sauron);
                    break;
            }
        }

        public void OnMouseClick(Vector2 mousePos, GameManager gameManager, GameScene currentScene)
        {
            // Adapt the mouse input to matching UI matrix space ---
            // The matrix scales rendering down, so we divide our mouse coordinates 
            // to map them to the expanded spatial boundaries.
            Vector2 uiMousePos = new Vector2(mousePos.X / gameManager.InvAspectRatio, mousePos.Y);

            if (_gearButton.Contains(uiMousePos)) TogglePause();

            if (_state == WaveState.Paused)
            {
                // Keep using uiMousePos here if your retry/quit buttons 
                // end up dynamically scaled via the dynamic rightEdge values later.
                if (_retryButton.Contains(uiMousePos)) gameManager.SwitchScene(new GameScene(gameManager, _inputManager));
                if (_quitButton.Contains(uiMousePos)) gameManager.SwitchScene(new MenuScene(gameManager));
            }
        }

        private void TogglePause()
        {
            if (_state == WaveState.Paused)
            {
                _state = _previousState;
            }
            else
            {
                _previousState = _state;
                _state = WaveState.Paused;
            }
        }

        public void Update(float deltaTime)
        {
            switch (_state)
            {
                case WaveState.Paused:
                    return;

                case WaveState.IntroText:
                case WaveState.PlayerEntrance:
                    HandleIntroPhases(deltaTime);
                    break;

                case WaveState.Playing:
                    ExecuteStandardGameplay(deltaTime);
                    break;
            }
        }

        private void HandleIntroPhases(float deltaTime)
        {
            _introTimer += deltaTime;
            if (_state == WaveState.IntroText && _introTimer >= IntroTextDuration)
            {
                _state = WaveState.PlayerEntrance;
                _introTimer = 0f;
            }
            else if (_state == WaveState.PlayerEntrance && _introTimer >= PlayerPreparationDuration)
            {
                _state = WaveState.Playing;
            }
        }

        private void ExecuteStandardGameplay(float deltaTime)
        {
            _timer += deltaTime;
            _sauronTimer += deltaTime;

            UpdateEntities(deltaTime);
            HandleSpawning();
            HandleCollisions();

            _enemies.RemoveAll(e => e.IsDead);
        }

        private void UpdateEntities(float deltaTime)
        {
            Vector2 playerCenter = _player.bounds.Center;

            foreach (var enemy in _enemies)
            {
                if (enemy.Type == Enemy.EnemyType.Sauron)
                    enemy.UpdateSauron(deltaTime, SauronMoveSpeed, playerCenter);
                else
                    enemy.UpdateAnimation(deltaTime, 0.3f);
            }

            _weapons.RemoveAll(w => w.IsOutOfBounds);
            foreach (var weapon in _weapons)
                weapon.Update(deltaTime);
        }

        private void HandleSpawning()
        {
            if (_timer >= WeaponSpawnDelay)
            {
                foreach (var enemy in _enemies)
                {
                    if (enemy.Type == Enemy.EnemyType.Sauron) continue;
                    string tex = enemy.Type == Enemy.EnemyType.Saruman ? "orbitSaruman.png" : "sword.png";
                    Vector2 fallVelocity = new Vector2(0f, -0.5f);
                    _weapons.Add(new Projectile(enemy.bounds.Center, WeaponSize, fallVelocity, tex));
                }
                _timer = 0f;
            }

            if (_sauronTimer >= SauronWeaponSpawnDelay)
            {
                foreach (var enemy in _enemies)
                {
                    if (enemy.Type != Enemy.EnemyType.Sauron) continue;
                    Vector2 eyeVelocity = enemy.GetSauronProjectileVelocity(_player.bounds.Center, SauronWeaponSpeed);
                    _weapons.Add(new Projectile(enemy.bounds.Center, WeaponSize, eyeVelocity, "eyeSauron.png"));
                }
                _sauronTimer = 0f;
            }
        }

        private void HandleCollisions()
        {
            // Enemy vs Player
            foreach (var enemy in _enemies)
            {
                if (enemy.CollisionShape.Intersects(_player.CollisionShape)) _player.TakeDamage();
            }

            // Weapon vs Player
            foreach (var weapon in _weapons)
            {
                if (weapon.CollisionShape.Intersects(_player.CollisionShape)) _player.TakeDamage();
            }

            // Player Bullets vs Enemies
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
        }

        public void Render(Box2 texSource)
        {
            // Render gameplay objects (subject to world cameras and zoom scales)
            if (ShowPlayer) _player.Render(texSource);
            RenderGameplayEntities(texSource);

            // switch to ui space (Aspect-corrected screen bounds)
            GL.PushMatrix();     // Save game world matrix state (AspectMatrix)

            // Load the UI matrix which applies aspect ratio correction, 
            // but ignores game camera center and zoom!
            var uiMat = _gameManager.UiMatrix;
            GL.LoadMatrix(ref uiMat);

            if (_state == WaveState.Paused) RenderPauseMenu();
            if (_state == WaveState.IntroText) RenderIntroText();

            // Since the Matrix handles aspect ratio globally now, 
            // your button widths can match their heights perfectly!
            float buttonHeight = 0.13f;
            float buttonWidth = buttonHeight; // No manual aspect multiplication needed!

            // Note: Since the X axis is now scaled down, the "visible screen edges" 
            // extend past -1.0f and 1.0f. We divide our screen margin by InvAspectRatio 
            // to find the true dynamic edge.
            float rightEdge = 1.0f / _gameManager.InvAspectRatio;
            float gearMaxX = rightEdge - 0.05f; // 0.05f padding from the real edge
            float gearMinX = gearMaxX - buttonWidth;
            float gearMaxY = 0.95f;
            float gearMinY = gearMaxY - buttonHeight;

            _gearButtonBounds = new Box2(gearMinX, gearMinY, gearMaxX, gearMaxY);
            _gearButton.UpdateBounds(_gearButtonBounds);

            _gearButton.DrawButton();
            _player.HealthSystem.Render();

            GL.PopMatrix();      // Restore game world matrix state
        }

        private void RenderGameplayEntities(Box2 texSource)
        {
            if (_state == WaveState.Playing || (_state == WaveState.Paused && _previousState == WaveState.Playing))
            {
                foreach (var enemy in _enemies)
                {
                    enemy.Render(texSource);
                    RenderEnemyHealthBar(enemy);
                }

                foreach (var weapon in _weapons)
                    weapon.Render(texSource);
            }
        }

        private void RenderEnemyHealthBar(Enemy enemy)
        {
            if (enemy.MaxHealth <= 1 || enemy.IsDead) return;

            float healthPercent = (float)enemy.CurrentHealth / enemy.MaxHealth;

            // Links neben dem GearButton, waagrecht
            float barHeight = 0.10f;
            float barMaxX = _gearButtonBounds.Min.X - 0.05f;
            float barMinX = barMaxX - 0.6f; // Gesamtbreite der Bar

            float barMaxY = _gearButtonBounds.Max.Y - (_gearButtonBounds.Max.Y - _gearButtonBounds.Min.Y) / 2f + barHeight / 2f;
            float barMinY = barMaxY - barHeight;

            // Hintergrund (leere Bar)
            GL.Color4(0.3f, 0.3f, 0.3f, 1f);
            Draw.Sprite(_enemyHealthBarTexture, new Box2(barMinX, barMinY, barMaxX, barMaxY), new Box2(0f, 0f, 1f, 1f));
            GL.Color4(1f, 1f, 1f, 1f);

            // Gefüllter Teil (von links nach rechts)
            float filledMaxX = barMinX + (barMaxX - barMinX) * healthPercent;
            Box2 barBounds = new(barMinX, barMinY, filledMaxX, barMaxY);
            Box2 barTexSource = new(0f, 0f, healthPercent, 1f);
            Draw.Sprite(_enemyHealthBarTexture, barBounds, barTexSource);
        }

        private void RenderIntroText()
        {
            string text = $"WAVE {_waveNumber}";
            float textSize = 0.1f;

            // The UiMatrix automatically prevents characters from looking wide.
            float textWidth = Font.MeasureWidth(text, textSize);

            // Calculate the true visible right edge under the current aspect matrix
            float rightEdge = 1.0f / _gameManager.InvAspectRatio;

            // Position it relative to that dynamic edge (e.g., 0.05f padding from the edge)
            float xPosition = (rightEdge - 0.05f) - textWidth;

            _font.Render(text, x: xPosition, y: 0.3f, size: textSize);
        }

        private void RenderPauseMenu()
        {
            // Dim background
            GL.Color4(0f, 0f, 0f, 0.6f);
            GL.BindTexture(TextureTarget.Texture2D, 0);
            Draw.Rectangle(_fullScreenBounds, new Box2(0, 0, 1, 1));
            GL.Color4(1f, 1f, 1f, 1f); // Reset color mask

            var text = LanguageManager.Get(_gameManager.Settings.Language);
            string title = text.Pause.Title;
            string subTitle = text.Pause.Subtitle;

            float pWidth = Font.MeasureWidth(title, size: 0.08f);
            float rWidth = Font.MeasureWidth(subTitle, size: 0.04f);

            _font.Render(title, -pWidth / 2f, 0.2f, 0.08f);
            _font.Render(subTitle, -rWidth / 2f, 0f, 0.04f);

            _retryButton.DrawButton();
            _quitButton.DrawButton();
        }
    }
}
