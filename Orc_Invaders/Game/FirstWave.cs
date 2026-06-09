using Framework;
using OpenTK.Mathematics;
using Zenseless.OpenTK;

namespace Orc_Invaders.Entities
{
    internal class FirstWave
    {

        private readonly List<Enemy> _enemies = new();
        private readonly List<Weapon> _weapons = new();
        private Player _player;

        private float _timer = 0f;
        private bool _weaponsSpawned = false;

        private const float WeaponSpawnDelay = 2f;
        private const float WeaponSize = 0.05f;

        private readonly Texture2D _enemyTexture;
        private readonly Texture2D _enemyWeapon;

        private readonly Texture2D _playerTexture;



        private Box2 _playerBounds;


        public FirstWave(Player player)
        {
            _enemyTexture = EmbeddedResource.LoadTexture("orc.png");
            _enemyWeapon = EmbeddedResource.LoadTexture("sword.png");
            _playerTexture = EmbeddedResource.LoadTexture("gandalf.png");

            _player = player;

            Enemy.CreateWave(_enemies, 5, -1.9f, 0.3f, 0.8f, 0.1f);
            Enemy.CreateWave(_enemies, 5, -1.9f, 0.3f, 0.6f, 0.1f);
        }

        public void Update(float deltaTime)
        {
            _timer += deltaTime;

            // Update Enemies
            foreach (var enemy in _enemies)
            {
                enemy.UpdateAnimation(deltaTime, speed: 0.3f);
            }

            // Check collision between enemies and player
            foreach (var enemy in _enemies)
            {
                if (enemy.CollisionShape.Intersects(_player.CollisionShape))
                {
                    _player.TakeDamage();
                }
            }

            // Spawn Weapons
            if (_timer >= WeaponSpawnDelay)
            {
                foreach (var enemy in _enemies)
                {
                    _weapons.Add(new Weapon(enemy.bounds.Center, WeaponSize));
                }
                _timer = 0f;
            }

            // Update Weapons
            foreach (var weapon in _weapons)
            {
                weapon.Fall(deltaTime);
            }

            // Check collision between weapons and player
            foreach (var weapon in _weapons)
            {
                if (weapon.CollisionShape.Intersects(_player.CollisionShape))
                {
                    _player.TakeDamage();
                }
            }
            // Check collision between player bullets and enemies
            foreach (var bullet in _player.Bullets)
            {
                if (!bullet.IsActive) continue;
                if (_enemies.RemoveAll(e => e.CollisionShape.Intersects(bullet.CollisionShape)) > 0)
                    bullet.Deactivate();
            }
        }

        public void Render(Box2 texSource)
        {
            _player.Render(texSource);

            foreach (var enemy in _enemies)
            {
                Draw.Sprite(_enemyTexture, enemy.bounds, texSource);
            }

            foreach (var weapon in _weapons)
            {
                Draw.Sprite(_enemyWeapon, weapon.bounds, texSource);
            }
        }
    }
}
