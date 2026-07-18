using OpenTK.Mathematics;
using Orc_Invaders.Framework;

namespace Orc_Invaders.Entities
{
    internal class Saruman : Enemy
    {
        private enum SarumanState { Walking, Shooting, Defeated }

        private SarumanState _state = SarumanState.Walking;
        public bool IsActive { get; private set; } = true;

        // Entrance target (Walks straight down from spawn)
        private readonly Vector2 _entranceTarget = new(0f, 0.15f);
        private bool _hasReachedCenter = false;
        private const float EntranceSpeed = 0.4f;

        // Patrol ranges
        private Vector2 _patrolMin;
        private Vector2 _patrolMax;
        private bool _patrolRight = true;
        private const float PatrolSpeed = 0.15f;

        // Weapon properties & shooting intervals
        private const int NumVolleys = 8;
        private const float SpinPerVolley = 360f / NumVolleys;
        private const float VolleyInterval = 0.4f;
        private const float CooldownDuration = 0.5f;
        private const float WeaponSpeed = 0.6f;
        private const float WeaponSize = 0.05f;

        private float _shootTimer = 0f;
        private int _volleyCount = 0;
        private float _spinAngle = 0f;
        private bool _inCooldown = false;

        private readonly SpriteSheet _spriteSheet;
        private readonly AnimationController _animationController;

        private int _startSpriteIndex = 79;
        private int _stateFrameCount = 7;

        private float _deathTimer = 0f;
        private const int DeathTotalFrames = 5;
        private const float DeathFrameDuration = 0.25f;
        private const float PostDeathDelay = 1.2f;

        private const float BaseSpriteWidth = 30f;
        private const float BaseSpriteHeight = 48f;

        public override bool DisplaysHealthBar => _state != SarumanState.Defeated;

        public Saruman(Vector2 startPos, float size) : base(startPos, size, maxHealth: 5, "Sarumaun.png")
        {
            _spriteSheet = new SpriteSheet("Sarumaun.png", "sarumanCoordinates.json");

            _animationController = new AnimationController(frameDuration: 0.08f, totalFrames: 7);
            _animationController.Play();

            float halfPatrol = 0.3f;
            _patrolMin = new Vector2(_entranceTarget.X - halfPatrol, _entranceTarget.Y);
            _patrolMax = new Vector2(_entranceTarget.X + halfPatrol, _entranceTarget.Y);

            SetInvulnerable(EnemyEntranceInvulnerabilityDuration);
        }

        private void SetState(SarumanState newState)
        {
            _state = newState;

            switch (newState)
            {
                case SarumanState.Walking:
                    _startSpriteIndex = 79;
                    _stateFrameCount = 7;
                    _animationController.Play();
                    break;

                case SarumanState.Shooting:
                    _startSpriteIndex = 15;
                    _stateFrameCount = 7;
                    _animationController.Play();
                    break;

                case SarumanState.Defeated:
                    _startSpriteIndex = 173;
                    _stateFrameCount = 5;
                    _deathTimer = 0f;
                    _animationController.Play();
                    break;
            }
        }

        public override void Update(float deltaTime, Vector2 playerCenter)
        {
            UpdateInvulnerability(deltaTime);

            if (_state == SarumanState.Defeated)
            {
                _deathTimer += deltaTime;
                float totalDefeatDuration = (DeathTotalFrames * DeathFrameDuration) + PostDeathDelay;
                if (_deathTimer >= totalDefeatDuration)
                {
                    IsActive = false;
                }
                return;
            }

            if (IsDead)
            {
                SetState(SarumanState.Defeated);
                SetInvulnerable(99f);
                return;
            }

            _animationController.Update(deltaTime);
            if (!_animationController.IsPlaying)
            {
                _animationController.Loop();
            }

            if (!_hasReachedCenter)
            {
                Vector2 dir = _entranceTarget - Bounds.Center;
                if (dir.Length > 0.02f)
                {
                    dir.Normalize();
                    Bounds = new Box2(
                        Bounds.Min + dir * EntranceSpeed * deltaTime,
                        Bounds.Max + dir * EntranceSpeed * deltaTime);
                }
                else
                {
                    Vector2 size = Bounds.Max - Bounds.Min;
                    Vector2 center = _entranceTarget;
                    Bounds = new Box2(center - size / 2f, center + size / 2f);
                    _hasReachedCenter = true;

                    SetState(SarumanState.Shooting);
                }
            }
            else
            {
                float dir = _patrolRight ? 1f : -1f;
                Vector2 move = new(dir * PatrolSpeed * deltaTime, 0f);
                Bounds = new Box2(Bounds.Min + move, Bounds.Max + move);

                if (_patrolRight && Bounds.Center.X >= _patrolMax.X) _patrolRight = false;
                if (!_patrolRight && Bounds.Center.X <= _patrolMin.X) _patrolRight = true;
            }

            UpdateCollisionShape();
        }

        public override void TrySpawnProjectiles(float deltaTime, List<Projectile> weaponList, Vector2 playerCenter)
        {
            if (!_hasReachedCenter || _state == SarumanState.Defeated) return;

            _shootTimer += deltaTime;

            if (_inCooldown)
            {
                if (_shootTimer >= CooldownDuration)
                {
                    _inCooldown = false;
                    _shootTimer = 0f;
                }
                return;
            }

            if (_shootTimer >= VolleyInterval)
            {
                FireVolley(weaponList);
                _shootTimer = 0f;
                _volleyCount++;
                _spinAngle = (_spinAngle + SpinPerVolley) % 360f;

                if (_volleyCount >= NumVolleys)
                {
                    _volleyCount = 0;
                    _inCooldown = true;
                }
            }
        }

        private void FireVolley(List<Projectile> weaponList)
        {
            for (int i = 0; i < 8; i++)
            {
                float angleDeg = _spinAngle + i * 45f;
                float angleRad = angleDeg * MathF.PI / 180f;

                var velocity = new Vector2(
                     MathF.Cos(angleRad) * WeaponSpeed,
                    -MathF.Sin(angleRad) * WeaponSpeed);

                weaponList.Add(new Projectile(
                    Bounds.Center, WeaponSize, velocity, "orbitSaruman.png"));
            }
        }

        public override void Render(Box2 textureSource)
        {
            if (_spriteSheet.Texture == null) return;

            int frameOffset = (_state == SarumanState.Defeated)
                ? Math.Min((int)(_deathTimer / DeathFrameDuration), DeathTotalFrames - 1)
                : _animationController.CurrentFrame % _stateFrameCount;

            int currentSpriteId = _startSpriteIndex + frameOffset;
            string spriteName = $"sprite{currentSpriteId}";

            // Request the dynamic UV slice and physical frame layout configuration safely
            var (uv, currentFrameSize) = _spriteSheet.GetFrameData(spriteName, BaseSpriteWidth, BaseSpriteHeight);

            float scaleX = currentFrameSize.X / BaseSpriteWidth;
            float scaleY = currentFrameSize.Y / BaseSpriteHeight;

            Vector2 originalDisplaySize = Bounds.Max - Bounds.Min;
            Vector2 adjustedHalfSize = new Vector2(
                (originalDisplaySize.X / 2f) * scaleX,
                (originalDisplaySize.Y / 2f) * scaleY
            );

            Vector2 entityCenter = Bounds.Center;
            if (_state == SarumanState.Defeated)
            {
                entityCenter.Y -= (originalDisplaySize.Y / 2f) * (1f - scaleY);
            }

            Box2 renderingBounds = new Box2(
                entityCenter - adjustedHalfSize,
                entityCenter + adjustedHalfSize
            );

            Draw.Sprite(_spriteSheet.Texture, renderingBounds, uv);
        }
    }
}