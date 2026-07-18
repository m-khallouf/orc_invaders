using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;

namespace Orc_Invaders.Entities
{
    internal class Sauron : Enemy
    {
        private enum Direction { Down, Up, Left, Right }
        private Direction _facingDirection = Direction.Down;

        private readonly SpriteAtlas _atlas;
        private readonly AnimationController _animationController;
        private float _shootTimer;

        private const float Speed = 0.3f;
        private const float WeaponSpeed = 0.6f;
        private const float SpawnDelay = 0.75f;
        private const float TexW = 816f;
        private const float TexH = 314f;

        public override bool DisplaysHealthBar => true;

        public Sauron(Vector2 startPos, float size) : base(startPos, size, maxHealth: 10, "sauronSpritesheet.png")
        {
            using (var coords = EmbeddedResource.LoadResource("sauronWalkShootingCoordinates.json"))
            using (var reader = new System.IO.StreamReader(coords))
            {
                _atlas = new SpriteAtlas(reader.ReadToEnd());
            }

            _animationController = new AnimationController(frameDuration: 0.06f, totalFrames: 13);
            _animationController.Play();

            // Make Sauron invulnerable during entrance to prevent one-shot kills
            SetInvulnerable(EnemyEntranceInvulnerabilityDuration);
        }

        public override void Update(float deltaTime, Vector2 playerCenter)
        {
            UpdateInvulnerability(deltaTime);
            _animationController.Update(deltaTime);

            if (!_animationController.IsPlaying)
                _animationController.Loop();

            UpdateDirection(playerCenter);

            Vector2 direction = playerCenter - Bounds.Center;
            if (direction.Length > 0.01f)
            {
                direction.Normalize();
                Vector2 moveStep = direction * Speed * deltaTime;
                Bounds = new Box2(Bounds.Min + moveStep, Bounds.Max + moveStep);
            }
            UpdateCollisionShape();
        }

        public override void TrySpawnProjectiles(float deltaTime, List<Projectile> weaponList, Vector2 playerCenter)
        {
            _shootTimer += deltaTime;
            if (_shootTimer >= SpawnDelay)
            {
                Vector2 velocity = _facingDirection switch
                {
                    Direction.Up => new Vector2(0f, WeaponSpeed),
                    Direction.Down => new Vector2(0f, -WeaponSpeed),
                    Direction.Left => new Vector2(-WeaponSpeed, 0f),
                    Direction.Right => new Vector2(WeaponSpeed, 0f),
                    _ => new Vector2(0f, -WeaponSpeed)
                };

                weaponList.Add(new Projectile(Bounds.Center, 0.05f, velocity, "eyeSauron.png"));
                _shootTimer = 0f;
            }
        }

        private void UpdateDirection(Vector2 target)
        {
            Vector2 delta = target - Bounds.Center;
            _facingDirection = MathF.Abs(delta.X) > MathF.Abs(delta.Y)
                ? (delta.X < 0f ? Direction.Left : Direction.Right)
                : (delta.Y < 0f ? Direction.Down : Direction.Up);
        }

        public override void Render(Box2 textureSource)
        {
            string spriteName = $"shoot_{_facingDirection.ToString().ToLower()}_{_animationController.CurrentFrame}";
            var uv = _atlas.GetUV(spriteName, TexW, TexH);
            Draw.Sprite(EnemyTexture, Bounds, uv);
        }
    }
}