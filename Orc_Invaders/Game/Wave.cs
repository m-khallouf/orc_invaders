using OpenTK.Mathematics;
using Orc_Invaders.Entities;
using Orc_Invaders.Framework;

namespace Orc_Invaders.Game
{
    internal class Wave
    {
        public enum WaveState { IntroText, PlayerEntrance, Playing, Paused }

        public WaveState State { get; private set; } = WaveState.IntroText;
        private WaveState _previousState;
        private float _stateTimer;

        public List<Enemy> Enemies { get; } = [];
        public List<Projectile> Weapons { get; } = [];
        public Player PlayerInstance { get; }
        public int WaveNumber { get; }

        public bool IsCleared => State == WaveState.Playing && Enemies.Count == 0;

        public Wave(Player player, int waveNumber)
        {
            PlayerInstance = player;
            WaveNumber = waveNumber;
            InitializeWaveLayout();
        }

        private void InitializeWaveLayout()
        {
            switch (WaveNumber)
            {
                case 1:
                    SpawnOrcRow(5, -1f, 0.3f, 0.8f, 0.12f);
                    break;

                case 2:
                    // Saruman spawns off the top of the screen (Y=1.4) and walks
                    // down to center. Size 0.35 makes him dominate the arena —
                    // the zoom-out exists specifically to let the player see him
                    // while still having room to dodge.
                    Enemies.Add(new Saruman(new Vector2(0f, 1.4f), 0.35f));
                    break;

                case 3:
                    Enemies.Add(new Sauron(new Vector2(0f, 0.8f), 0.35f));
                    break;
            }
        }

        private void SpawnOrcRow(int count, float startX, float endX, float y, float size)
        {
            float spacing = count > 1 ? (endX - startX) / (count - 1) : 0f;
            for (int i = 0; i < count; i++)
                Enemies.Add(new Orc(new Vector2(startX + i * spacing, y), size));
        }

        public void TogglePause()
        {
            if (State == WaveState.Paused) State = _previousState;
            else { _previousState = State; State = WaveState.Paused; }
        }

        public void Update(float deltaTime)
        {
            if (State == WaveState.Paused) return;

            if (State == WaveState.IntroText || State == WaveState.PlayerEntrance)
            {
                _stateTimer += deltaTime;
                if (State == WaveState.IntroText && _stateTimer >= 3.0f)
                {
                    State = WaveState.PlayerEntrance;
                    _stateTimer = 0f;
                }
                else if (State == WaveState.PlayerEntrance && _stateTimer >= 1.5f)
                {
                    State = WaveState.Playing;
                }
                return;
            }

            Vector2 playerCenter = PlayerInstance.Bounds.Center;

            foreach (var enemy in Enemies)
            {
                enemy.Update(deltaTime, playerCenter);
                enemy.TrySpawnProjectiles(deltaTime, Weapons, playerCenter);
            }

            Weapons.RemoveAll(w => w.IsOutOfBounds);
            foreach (var weapon in Weapons) weapon.Update(deltaTime);

            HandleCollisions();
            Enemies.RemoveAll(e => e.IsDead);
        }

        private void HandleCollisions()
        {
            foreach (var enemy in Enemies)
            {
                if (enemy.CollisionShape.Intersects(PlayerInstance.CollisionShape))
                    PlayerInstance.TakeDamage();
            }

            foreach (var weapon in Weapons)
            {
                if (weapon.CollisionShape.Intersects(PlayerInstance.CollisionShape))
                    PlayerInstance.TakeDamage();
            }

            foreach (var bullet in PlayerInstance.Bullets)
            {
                if (!bullet.IsActive) continue;
                foreach (var enemy in Enemies)
                {
                    if (enemy.CollisionShape.Intersects(bullet.CollisionShape))
                    {
                        enemy.TakeDamage(1);
                        bullet.Deactivate();
                        break;
                    }
                }
            }
        }
    }
}