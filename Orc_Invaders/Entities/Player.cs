using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;
using Zenseless.OpenTK;

namespace Orc_Invaders.Entities
{
    internal class Player
    {
        public Box2 bounds;
        public BoxCollider CollisionShape { get; private set; }

        
        public bool IsDead => HealthSystem.IsDead;
        public IReadOnlyList<Projectile> Bullets => _bullets;

        private readonly Texture2D _playerTexture;
        private readonly SpriteAtlas _atlas;
        private readonly AnimationController _animationController;
        private readonly List<Projectile> _bullets = new();

        private float _shootCooldown = 0f;
        private const float ShootCooldownTime = 0.5f;
        private const float BulletSize = 0.03f;
        private const float SpriteHeight = 0.2f;
        private const float TexW = 1443f;
        private const float TexH = 676f;

        // spawn cofiguration
        private const float SpawnBottomY = -0.8f;      // The vertical floor level for the player
        private const float DefaultSpriteWidth = 70f;  // Fallback if JSON fails
        private const float DefaultSpriteHeight = 56f; // Fallback if JSON fails

        public int Health = 3;
        private readonly GameManager _gameManager;
        private readonly InputManager _inputManager;
        public Health HealthSystem { get; private set; }

        public enum PlayerState { Idle, Walk, Shoot }
        public enum Direction { Down, Up, Left, Right }

        private PlayerState _currentState = PlayerState.Idle;
        private Direction _currentDirection = Direction.Down;
        private bool _isShooting = false;

        // Projectile Velocity Scalars
        private const float BulletSpeed = 1.0f;

        // Staff Offset Ratios (percentages of character width/height)
        private const float StaffOffsetUpX = -0.15f;
        private const float StaffOffsetUpY = 0.45f;

        private const float StaffOffsetDownX = 0.35f;
        private const float StaffOffsetDownY = -0.15f;

        private const float StaffOffsetLeftX = -0.45f;
        private const float StaffOffsetLeftY = 0.05f;

        private const float StaffOffsetRightX = 0.45f;
        private const float StaffOffsetRightY = 0.05f;

        public Player(GameManager gameManager, InputManager inputManager)
        {
            _gameManager = gameManager;
            _inputManager = inputManager;
            HealthSystem = new Health(Health, _gameManager, invincibilityDuration: 1.0f);
            _playerTexture = EmbeddedResource.LoadTexture("gandalfSpritesheet.png");

            var textureCoordinates = EmbeddedResource.LoadResource("gandalfWalkShootingCoordinates.json");
            var reader = new System.IO.StreamReader(textureCoordinates);
            _atlas = new SpriteAtlas(reader.ReadToEnd());

            _animationController = new AnimationController(frameDuration: 0.06f, totalFrames: 8);

            // Establish standard baseline sizing using sprite1
            InitializeBounds();
            CollisionShape = new BoxCollider();
            UpdateCollisionShape();
        }

        public void Update(InputManager inputManager, float deltaTime)
        {
            HandlePlayerMovement(inputManager, deltaTime);
            _animationController.Update(deltaTime);
            UpdateCollisionShape();

            if (inputManager.IsKeyPressed(Keys.Space))
            {
                Shoot();
            }

            _shootCooldown -= deltaTime;

            // Handle switching back to walking state once the shooting loop hits its final frame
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
                // Determine dynamic velocity based on facing direction (using BulletSpeed scalar)
                Vector2 bulletVelocity = _currentDirection switch
                {
                    Direction.Up => new Vector2(0f, BulletSpeed),
                    Direction.Down => new Vector2(0f, -BulletSpeed),
                    Direction.Left => new Vector2(-BulletSpeed, 0f),
                    Direction.Right => new Vector2(BulletSpeed, 0f),
                    _ => new Vector2(0f, BulletSpeed)
                };

                // Determine local offset vector relative to player center to locate the staff tip
                float width = bounds.Max.X - bounds.Min.X;
                float height = bounds.Max.Y - bounds.Min.Y;

                Vector2 staffOffset = _currentDirection switch
                {
                    Direction.Up => new Vector2(width * StaffOffsetUpX, height * StaffOffsetUpY),
                    Direction.Down => new Vector2(width * StaffOffsetDownX, height * StaffOffsetDownY),
                    Direction.Left => new Vector2(width * StaffOffsetLeftX, height * StaffOffsetLeftY),
                    Direction.Right => new Vector2(width * StaffOffsetRightX, height * StaffOffsetRightY),
                    _ => Vector2.Zero
                };

                Vector2 spawnPosition = bounds.Center + staffOffset;

                // Add the projectile at the calculated location
                _bullets.Add(new Projectile(spawnPosition, BulletSize, bulletVelocity, "orbitGandalf.png"));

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
            Draw.Sprite(_playerTexture, bounds, uv);

            foreach (var bullet in _bullets)
                bullet.Render(textureSource);
        }

        public void TakeDamage() => HealthSystem.TakeDamage(1);

        private void InitializeBounds()
        {
            var dims = _atlas.GetSpriteDimensions("shoot_up_0") ?? (width: DefaultSpriteWidth, height: DefaultSpriteHeight);

            float aspect = dims.width / dims.height;
            float spriteWidth = SpriteHeight * aspect;

            // Center horizontally on screen (X = 0)
            float leftX = -spriteWidth / 2f;
            float rightX = spriteWidth / 2f;

            // Position vertically based on our designated floor level
            float topY = SpawnBottomY + SpriteHeight;

            // Construct the clean bounding box
            bounds = new Box2(leftX, SpawnBottomY, rightX, topY);
        }

        private void AdjustBoundsForAspect(string spriteName)
        {
            var currentDims = _atlas.GetSpriteDimensions(spriteName);
            var baseDims = _atlas.GetSpriteDimensions("shoot_up_0");

            if (currentDims.HasValue && baseDims.HasValue)
            {
                float unitsPerPixel = SpriteHeight / baseDims.Value.height;
                float currentWidth = currentDims.Value.width * unitsPerPixel;
                float currentHeight = currentDims.Value.height * unitsPerPixel;

                float bottomY = bounds.Min.Y;
                float centerX = bounds.Center.X;

                bounds = new Box2(centerX - (currentWidth / 2f), bottomY, centerX + (currentWidth / 2f), bottomY + currentHeight);
            }
        }

        private void HandlePlayerMovement(InputManager inputManager, float deltaTime)
        {
            var movement = inputManager.GetMovementVector();
            if (!_isShooting)
            {
                if (movement.LengthSquared > 0f)
                {
                    _currentState = PlayerState.Walk;
                    // Evaluate directions based on priority input vectors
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
                var newBounds = new Box2(bounds.Min + delta, bounds.Max + delta);

                if (newBounds.Min.X >= -2f && newBounds.Max.X <= 2f)
                    bounds = new Box2(new Vector2(newBounds.Min.X, bounds.Min.Y), new Vector2(newBounds.Max.X, bounds.Max.Y));

                if (newBounds.Min.Y >= -1f && newBounds.Max.Y <= 1f)
                    bounds = new Box2(new Vector2(bounds.Min.X, newBounds.Min.Y), new Vector2(bounds.Max.X, newBounds.Max.Y));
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
            CollisionShape.Center = bounds.Center;
            CollisionShape.HalfSize = (bounds.Max - bounds.Min) * 0.1f;
        }

        private string GetCurrentSpriteName()
        {
            // Force the action string to use "shoot" for movement/idling states 
            // since those are the keys available in your JSON file.
            string actionStr = "shoot";

            string directionStr = _currentDirection.ToString().ToLower();

            int frame = 0;

            if (_currentState == PlayerState.Shoot)
            {
                frame = _animationController.CurrentFrame;
            }
            else if (_currentState == PlayerState.Walk)
            {
                // Loop through the first 4 frames (0 to 3) of the casting animation 
                // to simulate a moving/shuffling walk cycle
                frame = _animationController.CurrentFrame % 4;
            }
            else // PlayerState.Idle
            {
                // Stiff frame 0 for standing completely still
                frame = 0;
            }

            return $"{actionStr}_{directionStr}_{frame}";
        }
    }
}