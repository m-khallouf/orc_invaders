using Orc_Invaders.Scenes;

namespace Orc_Invaders.Game
{
    internal class GameManager
    {
        private IScene _currentScene;
        public Language CurrentLanguage { get; private set; } = Language.English;

        public GameManager()
        {
            _currentScene = new MenuScene(this);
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
            _currentScene.Update(deltaTime);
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
