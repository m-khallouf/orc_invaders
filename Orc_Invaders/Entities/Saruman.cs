using OpenTK.Mathematics;
using Orc_Invaders.Framework;

namespace Orc_Invaders.Entities
{
    internal class Saruman : Enemy
    {
        // Entrance
        // Saruman walks from his spawn position down to the center of the screen
        // before he starts shooting. Once he reaches the target he stops moving.
        private readonly Vector2 _entranceTarget = new(0f, 0.15f);
        private bool _hasReachedCenter = false;
        private const float EntranceSpeed = 0.4f;

        // Patrol (after entrance)
        // Once in position he slowly drifts left/right so he isn't a static target.
        private Vector2 _patrolMin;
        private Vector2 _patrolMax;
        private bool _patrolRight = true;
        private const float PatrolSpeed = 0.15f;

        // Spinning 8-direction volley 
        // Each volley fires 8 projectiles at once in a ring. The ring rotates
        // clockwise by SpinPerVolley degrees between volleys. After NumVolleys
        // volleys (one full 360° cycle) there is a CooldownDuration pause so the
        // player has a clear window to shoot back.
        private const int NumVolleys = 8;
        private const float SpinPerVolley = 360f / NumVolleys; // 45 per volley
        private const float VolleyInterval = 0.4f;
        private const float CooldownDuration = 0.5f;
        private const float WeaponSpeed = 0.6f;
        private const float WeaponSize = 0.05f;

        private float _shootTimer = 0f;
        private int _volleyCount = 0;
        private float _spinAngle = 0f;  // degrees, increases clockwise each volley
        private bool _inCooldown = false;

        public override bool DisplaysHealthBar => true;

        public Saruman(Vector2 startPos, float size) : base(startPos, size, maxHealth: 5, "Saruman.png")
        {
            // Patrol range is set once he reaches the center
            float halfPatrol = 0.3f;
            _patrolMin = new Vector2(_entranceTarget.X - halfPatrol, _entranceTarget.Y);
            _patrolMax = new Vector2(_entranceTarget.X + halfPatrol, _entranceTarget.Y);
        }

        public override void Update(float deltaTime, Vector2 playerCenter)
        {
            if (!_hasReachedCenter)
            {
                // Walk straight down to the entrance target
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
                    // Snap exactly to target and switch to patrol
                    Vector2 size = Bounds.Max - Bounds.Min;
                    Vector2 center = _entranceTarget;
                    Bounds = new Box2(center - size / 2f, center + size / 2f);
                    _hasReachedCenter = true;
                }
            }
            else
            {
                // Slow left-right patrol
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
            // Don't shoot during the entrance walk
            if (!_hasReachedCenter) return;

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
            // 8 directions, evenly spaced at 45°, rotated by current spin offset.
            // We use standard math angles (0° = right, CCW positive) but negate Y
            // to convert to screen space (Y-up world, clockwise spin).
            //
            // The 8 base directions in degrees:
            //   0   → right
            //   45  → down-right
            //   90  → down
            //   135 → down-left
            //   180 → left
            //   225 → up-left
            //   270 → up
            //   315 → up-right
            //
            // Adding _spinAngle rotates the whole ring clockwise each volley.

            for (int i = 0; i < 8; i++)
            {
                float angleDeg = _spinAngle + i * 45f;
                float angleRad = angleDeg * MathF.PI / 180f;

                var velocity = new Vector2(
                     MathF.Cos(angleRad) * WeaponSpeed,
                    -MathF.Sin(angleRad) * WeaponSpeed); // negate Y: math→screen space

                weaponList.Add(new Projectile(
                    Bounds.Center, WeaponSize, velocity, "orbitSaruman.png"));
            }
        }

        public override void Render(Box2 textureSource)
        {
            Draw.Sprite(EnemyTexture, Bounds, textureSource);
        }
    }
}