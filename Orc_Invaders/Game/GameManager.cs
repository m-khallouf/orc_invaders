using Orc_Invaders.Scenes;

namespace Orc_Invaders.Game
{
    internal class GameManager
    {
        private IScene _currentScene;
        private Framework.InputManager? _inputManager;
        private float _windowAspect = 1f;

        public void SetAspect(float aspect) => _windowAspect = aspect;
        public float GetAspect() => _windowAspect;
        public Language CurrentLanguage { get; private set; } = Language.English;

        public GameManager()
        {
            _currentScene = new MenuScene(this);
        }

        public void SetInputManager(Framework.InputManager inputManager)
        {
            _inputManager = inputManager;
        }

        public void SwitchScene(IScene newScene)
        {
            _currentScene = newScene;
        }

        public void SetLanguage(Language language)
        {
            CurrentLanguage = language;
        }

        public void Update(float deltaTime)
        {
            if (_inputManager is null) return;
            _currentScene.Update(deltaTime, _inputManager);
        }

        public void OnMouseClick(float xNormalized, float yNormalized)
        {
            _currentScene.OnMouseClick(xNormalized, yNormalized);
        }

        public void Render()
        {
            _currentScene.Render();
        }
    }

    internal enum Language
    {
        English,
        German,
        Elvish
    }
}
