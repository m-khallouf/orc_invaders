using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Zenseless.OpenTK;

namespace Orc_Invaders.Entities
{
    internal abstract class Enemy
    {
        public Texture2D EnemyTexture { get; protected set; }
        public Box2 Bounds { get; protected set; }
        public BoxCollider CollisionShape { get; protected set; }
        public int MaxHealth { get; protected set; }
        public int CurrentHealth { get; protected set; }
        public abstract bool DisplaysHealthBar { get; }
        public bool IsDead => CurrentHealth <= 0;
        public bool IsInvulnerable { get; protected set; }

        protected float _invulnerabilityTimer;

        public float EnemyEntranceInvulnerabilityDuration = 2.0f;

        protected Enemy(Vector2 startPos, float size, int maxHealth, string texturePath)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Bounds = new Box2(startPos.X - size, startPos.Y - size,
                              startPos.X + size, startPos.Y + size);

            CollisionShape = new BoxCollider
            {
                Center = Bounds.Center,
                HalfSize = new Vector2(size, size),
            };

            EnemyTexture = TextureCache.Get(texturePath);
            IsInvulnerable = false;
            _invulnerabilityTimer = 0f;
        }

        public virtual void TakeDamage(int damageAmount)
        {
            if (IsDead || IsInvulnerable) return;
            CurrentHealth = Math.Max(0, CurrentHealth - damageAmount);
        }

        /// <summary>
        /// Sets the enemy invulnerable for the specified duration (in seconds).
        /// </summary>
        public void SetInvulnerable(float duration)
        {
            IsInvulnerable = true;
            _invulnerabilityTimer = duration;
        }

        /// <summary>
        /// Updates the invulnerability timer. Should be called in each enemy's Update method.
        /// </summary>
        protected void UpdateInvulnerability(float deltaTime)
        {
            if (IsInvulnerable)
            {
                _invulnerabilityTimer -= deltaTime;
                if (_invulnerabilityTimer <= 0f)
                {
                    IsInvulnerable = false;
                    _invulnerabilityTimer = 0f;
                }
            }
        }

        public abstract void Update(float deltaTime, Vector2 playerCenter);
        public abstract void Render(Box2 textureSource);
        public abstract void TrySpawnProjectiles(float deltaTime, List<Projectile> weaponList, Vector2 playerCenter);

        protected void UpdateCollisionShape()
        {
            CollisionShape.Center = Bounds.Center;
        }
    }
}