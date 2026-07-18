using OpenTK.Mathematics;
using Orc_Invaders.Entities;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;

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
        private readonly GameManager _gameManager;

        public bool IsCleared => State == WaveState.Playing && Enemies.Count == 0;

        // Track which enemies already collided with player this frame to prevent cascading damage
        private HashSet<Enemy> _enemiesCollidedThisFrame = new();

        public const float WaveIntroTextDuration = 3.0f;
        public const float WavePlayerEntranceDuration = 1.5f;
        public const float ProjectileOutOfBoundsPadding = 2f;

        public Wave(Player player, int waveNumber, GameManager gameManager)
        {
            PlayerInstance = player;
            WaveNumber = waveNumber;
            _gameManager = gameManager;
            InitializeWaveLayout();
        }

        private void InitializeWaveLayout()
        {
            switch (WaveNumber)
            {
                case 1:
                    SpawnOrcRow(count:5, startX:-1f, endX:0.3f, y:0.8f, size:0.12f);
                    break;

                case 2:
                    // Saruman spawns off the top of the screen (Y=1.4) and walks
                    // down to center. Size 0.35 makes him dominate the arena —
                    // the zoom-out exists specifically to let the player see him
                    // while still having room to dodge.
                    Enemies.Add(new Saruman(startPos:new Vector2(0f, 1.4f), size:0.35f));
                    break;

                case 3:
                    Enemies.Add(new Sauron(startPos:new Vector2(0f, 0.8f), size:0.35f));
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
                if (State == WaveState.IntroText && _stateTimer >= WaveIntroTextDuration)
                {
                    State = WaveState.PlayerEntrance;
                    _stateTimer = 0f;
                }
                else if (State == WaveState.PlayerEntrance && _stateTimer >= WavePlayerEntranceDuration)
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

            // Remove weapons that are out of bounds, accounting for zoom level
            RemoveOutOfBoundsWeapons();
            foreach (var weapon in Weapons) weapon.Update(deltaTime);

            HandleCollisions();
            Enemies.RemoveAll(e => e.IsDead);
        }

        private void RemoveOutOfBoundsWeapons()
        {
            // Calculate visible bounds based on current zoom and aspect ratio
            float zoomScale = _gameManager.Scale;
            float invAspectRatio = _gameManager.InvAspectRatio;

            // Visible world bounds when zoomed (same calculation as Player movement)
            float visibleHalfWidth = (1f / invAspectRatio) / zoomScale;
            float visibleHalfHeight = 1f / zoomScale;

            // Add some padding so projectiles are removed a bit outside the visible area
            float padding = ProjectileOutOfBoundsPadding / zoomScale;

            Weapons.RemoveAll(w => 
                w.Bounds.Min.Y < -visibleHalfHeight - padding || 
                w.Bounds.Max.Y > visibleHalfHeight + padding ||
                w.Bounds.Min.X < -visibleHalfWidth - padding || 
                w.Bounds.Max.X > visibleHalfWidth + padding ||
                !w.IsActive);
        }

        private void HandleCollisions()
        {
            // Clear the collision tracking set for this frame
            _enemiesCollidedThisFrame.Clear();

            // Check enemy-player collisions (each enemy damages player only once per frame)
            foreach (var enemy in Enemies)
            {
                if (enemy.CollisionShape.Intersects(PlayerInstance.CollisionShape))
                {
                    if (!_enemiesCollidedThisFrame.Contains(enemy))
                    {
                        PlayerInstance.TakeDamage();
                        _enemiesCollidedThisFrame.Add(enemy);
                    }
                }
            }

            // Check weapon-player collisions (each weapon damages player only once)
            HashSet<Projectile> weaponsAlreadyHit = new();
            foreach (var weapon in Weapons)
            {
                if (weapon.CollisionShape.Intersects(PlayerInstance.CollisionShape))
                {
                    if (!weaponsAlreadyHit.Contains(weapon))
                    {
                        PlayerInstance.TakeDamage();
                        weaponsAlreadyHit.Add(weapon);
                        weapon.Deactivate(); // Remove the weapon after collision
                    }
                }
            }

            // Check bullet-enemy collisions (each bullet damages each enemy only once)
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
            Weapons.RemoveAll(w => !w.IsActive);
        }
    }
}