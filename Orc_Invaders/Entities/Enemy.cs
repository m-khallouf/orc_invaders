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

        protected Enemy(Vector2 startPos, float size, int maxHealth, string texturePath)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Bounds = new Box2(startPos.X - size, startPos.Y - size,
                              startPos.X + size, startPos.Y + size);

            CollisionShape = new BoxCollider
            {
                Center = Bounds.Center,
                HalfSize = new Vector2(size * 2f, size) * 0.3f,
            };

            EnemyTexture = TextureCache.Get(texturePath);
        }

        public virtual void TakeDamage(int damageAmount)
        {
            if (IsDead) return;
            CurrentHealth = Math.Max(0, CurrentHealth - damageAmount);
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