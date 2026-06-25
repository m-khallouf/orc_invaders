using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Zenseless.OpenTK;

namespace Orc_Invaders.Entities
{
    internal class Enemy
    {
        public Texture2D enemyTexture;
        public Box2 bounds;
        public Vector2 StartPos;
        public Vector2 EndPos;
        public float Size;
        public BoxCollider CollisionShape { get; private set; }

        private bool _movingToEnd = true;
        private SpriteAtlas? _atlas;
        private AnimationController? _animationController;

        private const float SauronTexW = 816f;
        private const float SauronTexH = 314f;
        private const int SauronFrameCount = 13;

        public enum EnemyType
        {
            Orc,
            Saruman,
            Sauron
        }

        public EnemyType Type { get; private set; }
        public int MaxHealth { get; private set; }
        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;

        public Enemy(Vector2 start, Vector2 end, float size, EnemyType type = EnemyType.Orc)
        {
            StartPos = start;
            EndPos = end;
            Size = size;

            bounds = new Box2(start.X - size, start.Y - size, start.X + size, start.Y + size);

            // Initialize collision shape
            Vector2 center = bounds.Center;
            Vector2 halfSize = new Vector2(size, size);
            CollisionShape = new BoxCollider { Center = center, HalfSize = halfSize, Rotation = 0f };

            InitializeType(type);
        }

        private void InitializeType(EnemyType type)
        {
            Type = type;
            switch (type)
            {
                case EnemyType.Orc:
                    MaxHealth = 1;
                    enemyTexture = EmbeddedResource.LoadTexture("Orc.png");
                    break;
                case EnemyType.Saruman:
                    MaxHealth = 5;
                    enemyTexture = EmbeddedResource.LoadTexture("Saruman.png");
                    break;
                case EnemyType.Sauron:
                    MaxHealth = 10;
                    enemyTexture = EmbeddedResource.LoadTexture("sauronSpritesheet.png.png");

                    using (var textureCoordinates = EmbeddedResource.LoadResource("sauronWalkShootingCoordinates.json"))
                    using (var reader = new System.IO.StreamReader(textureCoordinates))
                    {
                        _atlas = new SpriteAtlas(reader.ReadToEnd());
                    }

                    _animationController = new AnimationController(frameDuration: 0.06f, totalFrames: SauronFrameCount);
                    _animationController.Play();
                    break;
                default:
                    MaxHealth = 1;
                    break;
            }
            CurrentHealth = MaxHealth;
        }

        public void TakeDamage(int damageAmout)
        {
            if (IsDead) return;

            CurrentHealth -= damageAmout;
            if (CurrentHealth < 0) CurrentHealth = 0;
        }

        public static void CreateWave(List<Enemy> list, int count, float startX, float endX, float y, float size, EnemyType type = EnemyType.Orc)
        {
            if (count == 1)
            {
                float centerX = (startX + endX) / 2f;
                list.Add(new Enemy(new Vector2(centerX, y), new Vector2(centerX + 0.5f, y), size, type));
                return;
            }

            float spacing = (endX - startX) / (count - 1);

            for (int i = 0; i < count; i++)
            {
                float currentX = startX + (i * spacing);

                Vector2 start = new(currentX, y);

                // Define how far right they should march from their initial spot (e.g., +0.4f)
                float patrolDistance = 0.4f;
                Vector2 end = new(currentX + patrolDistance, y);

                list.Add(new Enemy(start, end, size, type));
            }
        }

        public void UpdateAnimation(float deltaTime, float speed)
        {
            _animationController?.Update(deltaTime);

            Vector2 target = _movingToEnd ? EndPos : StartPos;
            Vector2 currentPos = bounds.Center;

            // Calculate direction toward target
            Vector2 direction = target - currentPos;

            if (direction.Length > 0.01f)
            {
                direction.Normalize();
                Vector2 moveStep = direction * speed * deltaTime;
                bounds = new Box2(bounds.Min + moveStep, bounds.Max + moveStep);
            }
            else
            {
                // Toggle direction when point is reached
                _movingToEnd = !_movingToEnd;
            }

            // Update collision shape to match position
            UpdateCollisionShape();
        }

        public void Render(Box2 textureSource)
        {
            if (Type != EnemyType.Sauron || _atlas is null || _animationController is null)
            {
                Draw.Sprite(enemyTexture, bounds, textureSource);
                return;
            }

            var uv = _atlas.GetUV(GetCurrentSauronSpriteName(), SauronTexW, SauronTexH);
            Draw.Sprite(enemyTexture, bounds, uv);
        }

        // Enemy Hitbox
        private void UpdateCollisionShape()
        {
            CollisionShape.Center = bounds.Center;
            var halfSize = new Vector2(Size * 2f, Size) * 0.3f;
            CollisionShape.HalfSize = halfSize;
        }

        private string GetCurrentSauronSpriteName()
        {
            string direction = _movingToEnd ? "right" : "left";
            return $"shoot_{direction}_{_animationController!.CurrentFrame}";
        }
    }
}
