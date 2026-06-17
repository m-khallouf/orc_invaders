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
        public IReadOnlyList<Weapon> Bullets => _bullets;

        private readonly Texture2D _playerTexture;
        private readonly SpriteAtlas _atlas;
        private readonly AnimationController _shootAnimation;
        private readonly List<Weapon> _bullets = new();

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
        public Health HealthSystem { get; private set; }

        public Player(GameManager gameManager)
        {
            _gameManager = gameManager;
            HealthSystem = new Health(Health, _gameManager, invincibilityDuration: 1.0f);
            _playerTexture = EmbeddedResource.LoadTexture("gandalfSpritesheet.png");

            var textureCoordinates = EmbeddedResource.LoadResource("sprites.json");
            var reader = new System.IO.StreamReader(textureCoordinates);
            _atlas = new SpriteAtlas(reader.ReadToEnd());

            _shootAnimation = new AnimationController(frameDuration: 0.06f, totalFrames: 8);

            // Establish standard baseline sizing using sprite1
            InitializeBounds();
            CollisionShape = new BoxCollider();
            UpdateCollisionShape();
        }

        public void Update(InputManager inputManager, float deltaTime)
        {
            HandlePlayerMovement(inputManager, deltaTime);
            _shootAnimation.Update(deltaTime);
            UpdateCollisionShape();

            if (inputManager.IsKeyPressed(Keys.Space))
            {
                Shoot();
            }

            _shootCooldown -= deltaTime;

            UpdateProjectiles(deltaTime);
            HealthSystem.Update(deltaTime);
        }

        public void Shoot()
        {
            if (_shootCooldown <= 0f)
            {
                _bullets.Add(new Weapon(bounds.Center, BulletSize, "orbitGandalf.png"));
                _shootCooldown = ShootCooldownTime;
                _shootAnimation.Play();
            }
        }

        public void Render(Box2 textureSource)
        {
            if (HealthSystem.ShouldBlink()) return;

            string currentSpriteName = $"sprite{_shootAnimation.CurrentFrame + 1}";

            AdjustBoundsForAspect(currentSpriteName);

            var uv = _atlas.GetUV(currentSpriteName, TexW, TexH);
            Draw.Sprite(_playerTexture, bounds, uv);

            foreach (var bullet in _bullets)
                bullet.Render(textureSource);
        }

        public void TakeDamage() => HealthSystem.TakeDamage(1);

        private void InitializeBounds()
        {
            var dims = _atlas.GetSpriteDimensions("sprite1") ?? (width: DefaultSpriteWidth, height: DefaultSpriteHeight);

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
            var baseDims = _atlas.GetSpriteDimensions("sprite1");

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
                bullet.MoveUp(deltaTime);
        }

        private void UpdateCollisionShape()
        {
            CollisionShape.Center = bounds.Center;
            CollisionShape.HalfSize = (bounds.Max - bounds.Min) * 0.1f;
        }
    }
}