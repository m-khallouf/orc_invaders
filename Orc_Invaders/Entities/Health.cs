using Framework;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Framework;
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

        public Health(int maxHealth, float invincibilityDuration = 1.0f)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            _invincibilityDuration = invincibilityDuration;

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
            float leafSize = 0.12f;
            float spacing = 0.02f;
            float totalWidth = (MaxHealth * leafSize) + ((MaxHealth - 1) * spacing);
            float startX = 0.95f - totalWidth;
            float bottomY = -0.92f;

            Box2 cleanUiTexCoords = new Box2(0f, 0f, 1f, 1f);

            for (int i = 0; i < MaxHealth; i++)
            {
                float currentLeftX = startX + i * (leafSize + spacing);
                Box2 bounds = new(currentLeftX, bottomY, currentLeftX + leafSize, bottomY + leafSize);

                Texture2D textureToDraw = (i < CurrentHealth) ? _leafFull : _leafEmpty;
                Draw.Sprite(textureToDraw, bounds, cleanUiTexCoords);
            }
        }
    }
}