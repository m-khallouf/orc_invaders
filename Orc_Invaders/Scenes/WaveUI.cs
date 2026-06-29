using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using Orc_Invaders.Entities;
using Orc_Invaders.Framework;
using Orc_Invaders.Game;
using Orc_Invaders.UI;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal class WaveUI
    {
        private readonly Wave _wave;
        private readonly GameManager _gameManager;
        private readonly Font _font;
        private readonly Texture2D _healthBarTex;

        private readonly Button _gearButton;
        private readonly Button _retryButton;
        private readonly Button _quitButton;
        private Box2 _gearBounds;

        public event Action? RetryRequested;
        public event Action? QuitRequested;
        private float _invAspectRatio;

        public WaveUI(Wave wave, GameManager gameManager)
        {
            _wave = wave;
            _gameManager = gameManager;
            _invAspectRatio = gameManager.InvAspectRatio;

            _font = new Font(EmbeddedResource.LoadTexture("ascii.png"));
            _healthBarTex = EmbeddedResource.LoadTexture("healthBar.png");

            _gearButton = new Button("gear.png", new Box2(0f, 0f, 1f, 1f), null, null);
            _retryButton = new Button("restart.png", new Box2(-0.20f, -0.25f, 0.20f, -0.05f), null, null);
            _quitButton = new Button("quit.png", new Box2(-0.20f, -0.48f, 0.20f, -0.28f), null, null);
        }

        public void UpdateAspectRatio(float invAspectRatio)
            => _invAspectRatio = invAspectRatio;

        public void HandleMouseClick(Vector2 mousePos)
        {
            var uiMouse = new Vector2(mousePos.X / _invAspectRatio, mousePos.Y);
            if (_gearButton.Contains(uiMouse)) _wave.TogglePause();
            if (_wave.State == Wave.WaveState.Paused)
            {
                if (_retryButton.Contains(uiMouse)) RetryRequested?.Invoke();
                if (_quitButton.Contains(uiMouse)) QuitRequested?.Invoke();
            }
        }

        public void RenderUIElements()
        {
            GL.PushMatrix();
            var uiMat = _gameManager.UiMatrix;
            GL.LoadMatrix(ref uiMat);

            UpdateGearButtonBounds();
            _gearButton.DrawButton();
            _wave.PlayerInstance.HealthSystem.Render(_gameManager.InvAspectRatio);

            if (_wave.State == Wave.WaveState.IntroText) RenderIntro();
            if (_wave.State == Wave.WaveState.Paused) RenderMenu();

            var boss = _wave.Enemies.FirstOrDefault(e => e.DisplaysHealthBar && !e.IsDead);
            if (boss != null) RenderBossHealthBar(boss);

            GL.PopMatrix();
        }

        private void UpdateGearButtonBounds()
        {
            float rightEdge = 1.0f / _gameManager.InvAspectRatio;
            _gearBounds = new Box2(rightEdge - 0.18f, 0.82f, rightEdge - 0.05f, 0.95f);
            _gearButton.UpdateBounds(_gearBounds);
        }

        private void RenderBossHealthBar(Enemy enemy)
        {
            float pct = (float)enemy.CurrentHealth / enemy.MaxHealth;
            float barMaxX = _gearBounds.Min.X - 0.05f;
            float barMinX = barMaxX - 0.6f;
            float barMaxY = _gearBounds.Max.Y - 0.015f;
            float barMinY = barMaxY - 0.10f;

            GL.Color4(0.3f, 0.3f, 0.3f, 1f);
            Draw.Sprite(_healthBarTex, new Box2(barMinX, barMinY, barMaxX, barMaxY), new Box2(0f, 0f, 1f, 1f));
            GL.Color4(1f, 1f, 1f, 1f);
            Draw.Sprite(_healthBarTex, new Box2(barMinX, barMinY, barMinX + (barMaxX - barMinX) * pct, barMaxY), new Box2(0f, 0f, pct, 1f));
        }

        private void RenderIntro()
        {
            string txt = $"WAVE {_wave.WaveNumber}";
            float w = Font.MeasureWidth(txt, 0.1f);
            _font.Render(txt, (1.0f / _gameManager.InvAspectRatio - 0.05f) - w, 0.3f, 0.1f);
        }

        private void RenderMenu()
        {
            GL.Color4(0f, 0f, 0f, 0.6f);
            GL.BindTexture(TextureTarget.Texture2D, 0);
            Draw.Rectangle(new Box2(-1f, -1f, 1f, 1f), new Box2(0f, 0f, 1f, 1f));
            GL.Color4(1f, 1f, 1f, 1f);

            var strings = LanguageManager.Get(_gameManager.Settings.Language);
            _font.Render(strings.Pause.Title, -Font.MeasureWidth(strings.Pause.Title, 0.08f) / 2f, 0.2f, 0.08f);
            _font.Render(strings.Pause.Subtitle, -Font.MeasureWidth(strings.Pause.Subtitle, 0.04f) / 2f, 0f, 0.04f);

            _retryButton.DrawButton();
            _quitButton.DrawButton();
        }
    }
}