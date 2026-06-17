using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;
using Zenseless.OpenTK;

namespace Orc_Invaders.Entities
{
    internal class Health
    {
        public int CurrentHealth { get; private set; }
        public int MaxHealth { get; private set; }
        public bool IsDead => CurrentHealth < 0;
        public bool IsInvincible => _invincibilityTimer > 0f;

        private float _invincibilityTimer = 0f;
        private readonly float _invincibilityDuration;

        private readonly Texture2D _leafFull;
        private readonly Texture2D _leafEmpty;

        private readonly GameManager _gameManager;

        public Health(int maxHealth, GameManager gameManager, float invincibilityDuration = 1.0f)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            _invincibilityDuration = invincibilityDuration;
            _gameManager = gameManager;

            _leafFull = EmbeddedResource.LoadTexture("healthLeafFull.png");
            _leafEmpty = EmbeddedResource.LoadTexture("healthLeafEmpty.png");
        }

        public void Update(float deltaTime)
        {
            if (_invincibilityTimer > 0f)
                _invincibilityTimer -= deltaTime;
        }

        public void TakeDamage(int amount = 1)
        {
            if (IsInvincible || IsDead) return;

            CurrentHealth -= amount;
            _invincibilityTimer = _invincibilityDuration;
        }

        public bool ShouldBlink()
        {
            // Utility for the rendering engine to decide if the sprite should flash
            return IsInvincible && MathF.Sin(_invincibilityTimer * 30f) < 0f;
        }

        public void Render()
        {
            // Clean uniform dimensions. The matrix handles rendering stretch.
            float leafHeight = 0.12f;
            float leafSizeX = leafHeight; // Uniform 1:1 ratio
            float spacingX = 0.02f;       // Uniform spacing

            // Calculate overall layout footprint 
            float totalWidth = (MaxHealth * leafSizeX) + ((MaxHealth - 1) * spacingX);

            // Find the true visible right edge under the current aspect scale
            float rightEdge = 1.0f / _gameManager.InvAspectRatio;
            float startX = (rightEdge - 0.05f) - totalWidth; // Anchor relative to true edge
            float bottomY = -0.92f;

            Box2 cleanUiTexCoords = new(0f, 0f, 1f, 1f);

            for (int i = 0; i < MaxHealth; i++)
            {
                float currentLeftX = startX + i * (leafSizeX + spacingX);

                // Construct standard bounds
                Box2 bounds = new(currentLeftX, bottomY, currentLeftX + leafSizeX, bottomY + leafHeight);

                Texture2D textureToDraw = (i < CurrentHealth) ? _leafFull : _leafEmpty;
                Draw.Sprite(textureToDraw, bounds, cleanUiTexCoords);
            }
        }
    }
}