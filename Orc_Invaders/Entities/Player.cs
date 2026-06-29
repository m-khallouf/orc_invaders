using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;
using Zenseless.OpenTK;

namespace Orc_Invaders.Entities
{
    internal class Player
    {
        public Box2 Bounds { get; private set; }
        public BoxCollider CollisionShape { get; private set; }

        public bool IsDead => HealthSystem.IsDead;
        public IReadOnlyList<Projectile> Bullets => _bullets;

        // FIX: was EmbeddedResource.LoadTexture() — now TextureCache.Get() so the
        // spritesheet is not reloaded if Player is ever reconstructed mid-session.
        private readonly Texture2D _playerTexture;
        private readonly SpriteAtlas _atlas;
        private readonly AnimationController _animationController;
        private readonly List<Projectile> _bullets = new();

        private float _shootCooldown = 0f;
        private const float ShootCooldownTime = 0.3f;
        private const float BulletSize = 0.03f;
        private const float SpriteHeight = 0.2f;
        private const float TexW = 1443f;
        private const float TexH = 676f;
        private const float SpawnBottomY = -0.8f;
        private const float DefaultSpriteWidth = 70f;
        private const float DefaultSpriteHeight = 56f;

        private (float width, float height) _baseDims;

        private readonly GameManager _gameManager;
        public Health HealthSystem { get; private set; }

        public enum PlayerState { Idle, Walk, Shoot }
        public enum Direction { Down, Up, Left, Right }

        private PlayerState _currentState = PlayerState.Idle;
        private Direction _currentDirection = Direction.Down;
        private bool _isShooting = false;

        private const float BulletSpeed = 1.0f;
        private const float StaffOffsetUpX = -0.15f;
        private const float StaffOffsetUpY = 0.45f;
        private const float StaffOffsetDownX = 0.35f;
        private const float StaffOffsetDownY = -0.15f;
        private const float StaffOffsetLeftX = -0.45f;
        private const float StaffOffsetLeftY = 0.05f;
        private const float StaffOffsetRightX = 0.45f;
        private const float StaffOffsetRightY = 0.05f;

        public Player(GameManager gameManager)
        {
            _gameManager = gameManager;
            HealthSystem = new Health(maxHealth: 3, invincibilityDuration: 1.0f);
            _playerTexture = TextureCache.Get("gandalfSpritesheet.png");

            var textureCoordinates = EmbeddedResource.LoadResource("gandalfWalkShootingCoordinates.json");
            var reader = new System.IO.StreamReader(textureCoordinates);
            _atlas = new SpriteAtlas(reader.ReadToEnd());

            _animationController = new AnimationController(frameDuration: 0.06f, totalFrames: 8);
            _baseDims = _atlas.GetSpriteDimensions("shoot_up_0") ?? (DefaultSpriteWidth, DefaultSpriteHeight);

            InitializeBounds();
            CollisionShape = new BoxCollider();
            UpdateCollisionShape();
        }

        public void Update(InputManager inputManager, float deltaTime)
        {
            HandlePlayerMovement(inputManager, deltaTime);
            _animationController.Update(deltaTime);
            UpdateCollisionShape();

            if (inputManager.IsKeyPressed(Keys.Space)) Shoot();

            _shootCooldown -= deltaTime;

            if (_isShooting && _animationController.CurrentFrame == 7)
            {
                _isShooting = false;
                _currentState = PlayerState.Walk;
            }

            UpdateProjectiles(deltaTime);
            HealthSystem.Update(deltaTime);
        }

        public void Shoot()
        {
            if (_shootCooldown <= 0f)
            {
                Vector2 bulletVelocity = _currentDirection switch
                {
                    Direction.Up => new Vector2(0f, BulletSpeed),
                    Direction.Down => new Vector2(0f, -BulletSpeed),
                    Direction.Left => new Vector2(-BulletSpeed, 0f),
                    Direction.Right => new Vector2(BulletSpeed, 0f),
                    _ => new Vector2(0f, BulletSpeed)
                };

                float width = Bounds.Max.X - Bounds.Min.X;
                float height = Bounds.Max.Y - Bounds.Min.Y;

                Vector2 staffOffset = _currentDirection switch
                {
                    Direction.Up => new Vector2(width * StaffOffsetUpX, height * StaffOffsetUpY),
                    Direction.Down => new Vector2(width * StaffOffsetDownX, height * StaffOffsetDownY),
                    Direction.Left => new Vector2(width * StaffOffsetLeftX, height * StaffOffsetLeftY),
                    Direction.Right => new Vector2(width * StaffOffsetRightX, height * StaffOffsetRightY),
                    _ => Vector2.Zero
                };

                _bullets.Add(new Projectile(Bounds.Center + staffOffset, BulletSize, bulletVelocity, "orbitGandalf.png"));

                _shootCooldown = ShootCooldownTime;
                _isShooting = true;
                _currentState = PlayerState.Shoot;
                _animationController.Play();
            }
        }

        public void Render(Box2 textureSource)
        {
            if (HealthSystem.ShouldBlink()) return;

            string currentSpriteName = GetCurrentSpriteName();
            AdjustBoundsForAspect(currentSpriteName);

            var uv = _atlas.GetUV(currentSpriteName, TexW, TexH);
            Draw.Sprite(_playerTexture, Bounds, uv);

            foreach (var bullet in _bullets)
                bullet.Render(textureSource);
        }

        public void TakeDamage() => HealthSystem.TakeDamage(1);

        private void InitializeBounds()
        {
            var dims = _atlas.GetSpriteDimensions("shoot_up_0") ?? (width: DefaultSpriteWidth, height: DefaultSpriteHeight);

            float aspect = dims.width / dims.height;
            float spriteWidth = SpriteHeight * aspect;

            Bounds = new Box2(-spriteWidth / 2f, SpawnBottomY, spriteWidth / 2f, SpawnBottomY + SpriteHeight);
        }

        private void AdjustBoundsForAspect(string spriteName)
        {
            var currentDims = _atlas.GetSpriteDimensions(spriteName);
            if (!currentDims.HasValue) return;

            float unitsPerPixel = SpriteHeight / _baseDims.height;
            float currentWidth = currentDims.Value.width * unitsPerPixel;
            float currentHeight = currentDims.Value.height * unitsPerPixel;
            float centerX = Bounds.Center.X;
            float bottomY = Bounds.Min.Y;

            Bounds = new Box2(centerX - currentWidth / 2f, bottomY, centerX + currentWidth / 2f, bottomY + currentHeight);
        }

        private void HandlePlayerMovement(InputManager inputManager, float deltaTime)
        {
            var movement = inputManager.GetMovementVector();

            if (!_isShooting)
            {
                if (movement.LengthSquared > 0f)
                {
                    _currentState = PlayerState.Walk;
                    if (movement.X < 0f) _currentDirection = Direction.Left;
                    else if (movement.X > 0f) _currentDirection = Direction.Right;
                    else if (movement.Y < 0f) _currentDirection = Direction.Down;
                    else if (movement.Y > 0f) _currentDirection = Direction.Up;
                }
                else
                {
                    _currentState = PlayerState.Idle;
                }
            }

            if (movement.LengthSquared > 0f)
            {
                const float playerSpeed = 1f;
                var delta = movement * playerSpeed * deltaTime;
                var newBounds = new Box2(Bounds.Min + delta, Bounds.Max + delta);

                if (newBounds.Min.X >= -2f && newBounds.Max.X <= 2f)
                    Bounds = new Box2(new Vector2(newBounds.Min.X, Bounds.Min.Y), new Vector2(newBounds.Max.X, Bounds.Max.Y));

                if (newBounds.Min.Y >= -1f && newBounds.Max.Y <= 1f)
                    Bounds = new Box2(new Vector2(Bounds.Min.X, newBounds.Min.Y), new Vector2(Bounds.Max.X, newBounds.Max.Y));
            }
        }

        private void UpdateProjectiles(float deltaTime)
        {
            _bullets.RemoveAll(b => b.IsOutOfBounds);
            foreach (var bullet in _bullets)
                bullet.Update(deltaTime);
        }

        private void UpdateCollisionShape()
        {
            CollisionShape.Center = Bounds.Center;
            CollisionShape.HalfSize = (Bounds.Max - Bounds.Min) * 0.1f;
        }

        private string GetCurrentSpriteName()
        {
            string actionStr = "shoot";
            string directionStr = _currentDirection.ToString().ToLower();
            int frame = 0;

            if (_currentState == PlayerState.Shoot) frame = _animationController.CurrentFrame;
            else if (_currentState == PlayerState.Walk) frame = _animationController.CurrentFrame % 4;
            // Idle: frame stays 0

            return $"{actionStr}_{directionStr}_{frame}";
        }
    }
}