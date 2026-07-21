using OpenTK.Mathematics;
using Orc_Invaders.Framework;

namespace Orc_Invaders.Entities
{
    internal class Orc : Enemy
    {
        private Vector2 _startPos;
        private Vector2 _endPos;
        private bool _movingToEnd = true;
        private float _speed = 0.3f;
        private float Wave1OrcPatrolOffset = 0.4f;

        private readonly SpriteAtlas _atlas;
        private readonly AnimationController _animationController;
        private bool _shouldSpawnWeapon = false;

        public override bool DisplaysHealthBar => false;

        public Orc(Vector2 startPos, float size) : base(startPos, size, maxHealth: 1, "LightOrc.png")
        {
            _startPos = startPos;
            _endPos = new Vector2(startPos.X + Wave1OrcPatrolOffset, startPos.Y);

            using (var coords = EmbeddedResource.LoadResource("orcWalkShootingCoordinates.json"))
            using (var reader = new System.IO.StreamReader(coords))
            {
                _atlas = new SpriteAtlas(reader.ReadToEnd());
            }

            _animationController = new AnimationController(frameDuration: 0.3f, totalFrames: 6);
            _animationController.Play();
            SetInvulnerable(EnemyEntranceInvulnerabilityDuration);
        }

        public override void Update(float deltaTime, Vector2 playerCenter)
        {
            UpdateInvulnerability(deltaTime);
            _animationController.Update(deltaTime);


            if (!_animationController.IsPlaying)
            {
                _shouldSpawnWeapon = true;
                _animationController.Play();
            }

            Vector2 target = _movingToEnd ? _endPos : _startPos;
            Vector2 direction = target - Bounds.Center;

            if (direction.Length > 0.01f)
            {
                direction.Normalize();
                Vector2 moveStep = direction * _speed * deltaTime;
                Bounds = new Box2(Bounds.Min + moveStep, Bounds.Max + moveStep);
            }
            else
            {
                _movingToEnd = !_movingToEnd;
            }

            UpdateCollisionShape();
        }

        public override void TrySpawnProjectiles(float deltaTime, List<Projectile> weaponList, Vector2 playerCenter)
        {
            if (_shouldSpawnWeapon)
            {
                weaponList.Add(new Projectile(Bounds.Center, size: 0.05f, velocity: new Vector2(0f, -0.5f), "sword.png", spinSpeed: 360f));
                _shouldSpawnWeapon = false;
            }
        }

        public override void Render(Box2 textureSource)
        {
            string spriteName = $"shoot_{_animationController.CurrentFrame}";
            var uv = _atlas.GetUV(spriteName, EnemyTexture.Width, EnemyTexture.Height);
            Draw.Sprite(EnemyTexture, Bounds, uv);
        }
    }
}