using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;

namespace Orc_Invaders.Entities
{
    internal class Player
    {
        public Box2 Bounds { get; private set; }
        public BoxCollider CollisionShape { get; private set; }

        public bool IsDead => HealthSystem.IsDead;
        public IReadOnlyList<Projectile> Bullets => _bullets;

        private readonly SpriteSheet _spriteSheet;
        private readonly AnimationController _animationController;
        private readonly List<Projectile> _bullets = new();

        private float _shootCooldown = 0f;

        private const float ShootCooldownTime = 0.45f;
        private const float BulletSize = 0.03f;
        private const float SpriteHeight = 0.2f;
        private const float SpawnBottomY = -0.8f;
        private float _freezeTimer = 0f;

        private readonly GameManager _gameManager;
        public Health HealthSystem { get; private set; }

        public enum PlayerState { WalkUp, WalkDown, WalkLeft, WalkRight, ShootUp, ShootDown, ShootLeft, ShootRight, Idle }
        private PlayerState _state = PlayerState.WalkUp;

        public enum Direction { Down, Up, Left, Right }
        private Direction _currentDirection = Direction.Down;
        private bool _isShooting = false;

        private const float PlayerSpeed = 0.8f;
        private const float BulletSpeed = 1.0f;

        private const float StaffOffsetUpX = -0.15f;
        private const float StaffOffsetUpY = 0.45f;
        private const float StaffOffsetDownX = 0.35f;
        private const float StaffOffsetDownY = -0.15f;
        private const float StaffOffsetLeftX = -0.45f;
        private const float StaffOffsetLeftY = 0.05f;
        private const float StaffOffsetRightX = 0.45f;
        private const float StaffOffsetRightY = 0.05f;
        private const float ProjectileOutOfBoundsPadding = 2f;

        private int _startSpriteIndex = 1;
        private int _stateFrameCount = 8;

        // Gandalf baseline sizing metrics taken from gandalfCoordinates.json
        private const float BaseSpriteWidth = 30f;
        private const float BaseSpriteHeight = 56f;

        public Player(GameManager gameManager)
        {
            _gameManager = gameManager;
            HealthSystem = new Health(maxHealth: 3, invincibilityDuration: 1.0f);

            _spriteSheet = new SpriteSheet("gandalfTheGrey.png", "gandalfCoordinates.json");

            _animationController = new AnimationController(frameDuration: 0.06f, totalFrames: 8);
            _animationController.Play();

            InitializeBounds();
            CollisionShape = new BoxCollider();
            UpdateCollisionShape();
        }

        private void SetState(PlayerState newState)
        {
            _state = newState;

            switch (newState)
            {
                case PlayerState.WalkUp:
                    _startSpriteIndex = 61;
                    _stateFrameCount = 8;
                    _animationController.Play();
                    break;
                case PlayerState.WalkDown:
                    _startSpriteIndex = 79;
                    _stateFrameCount = 8;
                    _animationController.Play();
                    break;
                case PlayerState.WalkLeft:
                    _startSpriteIndex = 70;
                    _stateFrameCount = 8;
                    _animationController.Play();
                    break;
                case PlayerState.WalkRight:
                    _startSpriteIndex = 88;
                    _stateFrameCount = 8;
                    _animationController.Play();
                    break;
                case PlayerState.ShootUp:
                    _startSpriteIndex = 179;
                    _stateFrameCount = 8;
                    _animationController.Play();
                    break;
                case PlayerState.ShootDown:
                    _startSpriteIndex = 195;
                    _stateFrameCount = 8;
                    _animationController.Play();
                    break;
                case PlayerState.ShootLeft:
                    _startSpriteIndex = 187;
                    _stateFrameCount = 8;
                    _animationController.Play();
                    break;
                case PlayerState.ShootRight:
                    _startSpriteIndex = 203;
                    _stateFrameCount = 8;
                    _animationController.Play();
                    break;
                case PlayerState.Idle:
                    break;
            }
        }

        public void Update(InputManager inputManager, float deltaTime)
        {

            if (_freezeTimer > 0f)
            {
                _freezeTimer -= deltaTime;
                UpdateProjectiles(deltaTime);
                HealthSystem.Update(deltaTime);
                return;
            }

            HandlePlayerMovement(inputManager, deltaTime);

            if (_state != PlayerState.Idle)
            {
                _animationController.Update(deltaTime);

                if (!_animationController.IsPlaying)
                {
                    if (_state == PlayerState.WalkUp || _state == PlayerState.WalkDown ||
                        _state == PlayerState.WalkLeft || _state == PlayerState.WalkRight)
                    {
                        _animationController.Play();
                    }
                }
            }

            UpdateCollisionShape();

            if (inputManager.IsKeyPressed(Keys.Space)) Shoot();

            _shootCooldown -= deltaTime;

            // Reset weapon/shooting state when the frame sequence hits its final frame
            if (_isShooting && (_animationController.CurrentFrame >= (_stateFrameCount - 1) || !_animationController.IsPlaying))
            {
                _isShooting = false;
                EvaluateMovementState(inputManager.GetMovementVector());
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

                PlayerState targetShootState = _currentDirection switch
                {
                    Direction.Up => PlayerState.ShootUp,
                    Direction.Down => PlayerState.ShootDown,
                    Direction.Left => PlayerState.ShootLeft,
                    Direction.Right => PlayerState.ShootRight,
                    _ => PlayerState.ShootUp
                };
                SetState(targetShootState);
            }
        }

        public void Render(Box2 textureSource)
        {
            if (HealthSystem.ShouldBlink() || _spriteSheet.Texture == null) return;

            int frameOffset = _state == PlayerState.Idle
                ? 0
                : Math.Min(_animationController.CurrentFrame, _stateFrameCount - 1);

            int currentSpriteId = _startSpriteIndex + frameOffset;
            string spriteName = $"sprite{currentSpriteId}";

            // Request the dynamic UV and aspect scaling components safely from our asset utility
            var (uv, currentFrameSize) = _spriteSheet.GetFrameData(spriteName, BaseSpriteWidth, BaseSpriteHeight);

            float scaleX = currentFrameSize.X / BaseSpriteWidth;
            float scaleY = currentFrameSize.Y / BaseSpriteHeight;

            Vector2 originalDisplaySize = Bounds.Max - Bounds.Min;
            Vector2 adjustedHalfSize = new Vector2(
                (originalDisplaySize.X / 2f) * scaleX,
                (originalDisplaySize.Y / 2f) * scaleY
            );

            Box2 renderingBounds = new Box2(
                Bounds.Center - adjustedHalfSize,
                Bounds.Center + adjustedHalfSize
            );

            Draw.Sprite(_spriteSheet.Texture, renderingBounds, uv);

            foreach (var bullet in _bullets)
                bullet.Render(textureSource);
        }

        public void TakeDamage() => HealthSystem.TakeDamage(1);

        private void InitializeBounds()
        {
            float aspect = BaseSpriteWidth / BaseSpriteHeight;
            float spriteWidth = SpriteHeight * aspect;
            Bounds = new Box2(-spriteWidth / 2f, SpawnBottomY, spriteWidth / 2f, SpawnBottomY + SpriteHeight);
        }

        private void HandlePlayerMovement(InputManager inputManager, float deltaTime)
        {
            var movement = inputManager.GetMovementVector();

            if (!_isShooting)
            {
                EvaluateMovementState(movement);
            }

            if (movement.LengthSquared > 0f)
            {
                var delta = movement * PlayerSpeed * deltaTime;
                var newBounds = new Box2(Bounds.Min + delta, Bounds.Max + delta);

                float zoomScale = _gameManager.Scale;
                float invAspectRatio = _gameManager.InvAspectRatio;

                float visibleHalfWidth = (1f / invAspectRatio) / zoomScale;
                float visibleHalfHeight = 1f / zoomScale;

                if (newBounds.Min.X >= -visibleHalfWidth && newBounds.Max.X <= visibleHalfWidth)
                    Bounds = new Box2(new Vector2(newBounds.Min.X, Bounds.Min.Y), new Vector2(newBounds.Max.X, Bounds.Max.Y));

                if (newBounds.Min.Y >= -visibleHalfHeight && newBounds.Max.Y <= visibleHalfHeight)
                    Bounds = new Box2(new Vector2(Bounds.Min.X, newBounds.Min.Y), new Vector2(Bounds.Max.X, newBounds.Max.Y));
            }
        }

        private void EvaluateMovementState(Vector2 movement)
        {
            if (movement.LengthSquared > 0f)
            {
                Direction oldDirection = _currentDirection;
                if (movement.X < 0f) _currentDirection = Direction.Left;
                else if (movement.X > 0f) _currentDirection = Direction.Right;
                else if (movement.Y < 0f) _currentDirection = Direction.Down;
                else if (movement.Y > 0f) _currentDirection = Direction.Up;

                PlayerState targetWalkState = _currentDirection switch
                {
                    Direction.Up => PlayerState.WalkUp,
                    Direction.Down => PlayerState.WalkDown,
                    Direction.Left => PlayerState.WalkLeft,
                    Direction.Right => PlayerState.WalkRight,
                    _ => PlayerState.WalkUp
                };

                if (_state != targetWalkState || _currentDirection != oldDirection)
                {
                    SetState(targetWalkState);
                }
            }
            else
            {
                if (_state != PlayerState.Idle)
                {
                    SetState(PlayerState.Idle);
                }
            }
        }

        private void UpdateProjectiles(float deltaTime)
        {
            float zoomScale = _gameManager.Scale;
            float invAspectRatio = _gameManager.InvAspectRatio;
            float visibleHalfWidth = (1f / invAspectRatio) / zoomScale;
            float visibleHalfHeight = 1f / zoomScale;
            float padding = ProjectileOutOfBoundsPadding / zoomScale;

            _bullets.RemoveAll(b =>
                !b.IsActive ||
                b.Bounds.Min.Y < -visibleHalfHeight - padding ||
                b.Bounds.Max.Y > visibleHalfHeight + padding ||
                b.Bounds.Min.X < -visibleHalfWidth - padding ||
                b.Bounds.Max.X > visibleHalfWidth + padding);

            foreach (var bullet in _bullets)
                bullet.Update(deltaTime);
        }

        private void UpdateCollisionShape()
        {
            CollisionShape.Center = Bounds.Center;
            CollisionShape.HalfSize = (Bounds.Max - Bounds.Min) * 0.5f;
        }
        public void FreezeForWaveStart()
        {
            _freezeTimer = 5f;

            float width = Bounds.Max.X - Bounds.Min.X;
            float height = Bounds.Max.Y - Bounds.Min.Y;

            // gleiche Startposition wie Wave 1
            Bounds = new Box2(
                -width / 2f,
                -0.8f,
                width / 2f,
                -0.8f + height
            );

            // immer nach oben schauen
            _currentDirection = Direction.Up;
            SetState(PlayerState.WalkUp);

            UpdateCollisionShape();
        }
        public void ClearProjectiles()
        {
            _bullets.Clear();
        }


    }
}